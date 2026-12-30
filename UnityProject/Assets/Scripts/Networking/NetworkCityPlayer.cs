using BlackPonchik.Core;
using BlackPonchik.Input;
using BlackPonchik.Player;
using Mirror;
using UnityEngine;

namespace BlackPonchik.Networking
{
    /// <summary>
    /// Server-authoritative prototype movement and replicated display name.
    /// Clients send bounded input; the server validates, rate-limits and applies movement.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class NetworkCityPlayer : NetworkBehaviour
    {
        [SerializeField, Min(0.1f)] private float moveSpeed = 4.2f;
        [SerializeField, Min(0.1f)] private float rotationSpeed = 12f;
        [SerializeField] private float gravity = -20f;
        [SerializeField, Min(0.05f)] private float inputSendInterval = 0.05f;
        [SerializeField, Min(0.1f)] private float inputTimeout = 0.3f;
        [SerializeField, Min(0.01f)] private float serverInputMinInterval = 0.025f;

        [SyncVar(hook = nameof(OnDisplayNameChanged))]
        private string displayName = "Житель";

        private CharacterController characterController;
        private VirtualJoystick movementJoystick;
        private Transform cameraTransform;
        private Transform nameplateTransform;
        private TextMesh nameplateText;
        private Vector3 serverMoveDirection;
        private float verticalVelocity;
        private double nextInputSendTime;
        private double lastServerInputTime;
        private double nextServerInputAcceptTime;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
        }

        public override void OnStartServer()
        {
            base.OnStartServer();
            if (characterController != null)
                characterController.enabled = true;

            lastServerInputTime = NetworkTime.time;
            nextServerInputAcceptTime = NetworkTime.time;
        }

        public override void OnStartClient()
        {
            base.OnStartClient();

            if (!isServer && characterController != null)
                characterController.enabled = false;

            CreateNameplate();
            RefreshNameplate();
        }

        public override void OnStartLocalPlayer()
        {
            base.OnStartLocalPlayer();

            movementJoystick = FindObjectOfType<VirtualJoystick>();

            Camera mainCamera = Camera.main;
            if (mainCamera != null)
            {
                cameraTransform = mainCamera.transform;
                SimpleFollowCamera follow = mainCamera.GetComponent<SimpleFollowCamera>();
                if (follow != null)
                    follow.SetTarget(transform);
            }

            string localName = ProfileBootstrap.Current != null
                ? ProfileBootstrap.Current.displayName
                : "Житель";
            CmdSetDisplayName(localName);

            Debug.Log("BLACK PONCHIK: local network player ready.");
        }

        private void Update()
        {
            if (isLocalPlayer)
                ReadAndSendLocalInput();

            if (isServer)
                SimulateServerMovement();
        }

        private void LateUpdate()
        {
            if (nameplateTransform == null || Camera.main == null)
                return;

            nameplateTransform.rotation = Camera.main.transform.rotation;
        }

        private void ReadAndSendLocalInput()
        {
            if (NetworkTime.localTime < nextInputSendTime)
                return;

            nextInputSendTime = NetworkTime.localTime + inputSendInterval;

            Vector2 input = movementJoystick != null
                ? movementJoystick.Value
                : new Vector2(
                    UnityEngine.Input.GetAxisRaw("Horizontal"),
                    UnityEngine.Input.GetAxisRaw("Vertical"));

            Vector3 direction = new Vector3(input.x, 0f, input.y);

            if (cameraTransform != null)
            {
                Vector3 forward = cameraTransform.forward;
                Vector3 right = cameraTransform.right;
                forward.y = 0f;
                right.y = 0f;
                forward.Normalize();
                right.Normalize();
                direction = forward * input.y + right * input.x;
            }

            if (direction.sqrMagnitude > 1f)
                direction.Normalize();

            CmdSetMovementDirection(direction);
        }

        [Command(channel = Channels.Unreliable)]
        private void CmdSetMovementDirection(Vector3 requestedDirection)
        {
            double now = NetworkTime.time;
            if (now < nextServerInputAcceptTime)
                return;

            if (!IsFinite(requestedDirection.x) ||
                !IsFinite(requestedDirection.y) ||
                !IsFinite(requestedDirection.z))
                return;

            requestedDirection.y = 0f;
            serverMoveDirection = Vector3.ClampMagnitude(requestedDirection, 1f);
            lastServerInputTime = now;
            nextServerInputAcceptTime = now + serverInputMinInterval;
        }

        [Command]
        private void CmdSetDisplayName(string requestedName)
        {
            displayName = SanitizeDisplayName(requestedName);
        }

        [Server]
        private void SimulateServerMovement()
        {
            if (characterController == null || !characterController.enabled)
                return;

            if (NetworkTime.time - lastServerInputTime > inputTimeout)
                serverMoveDirection = Vector3.zero;

            if (characterController.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;

            verticalVelocity += gravity * Time.deltaTime;

            Vector3 velocity = serverMoveDirection * moveSpeed;
            velocity.y = verticalVelocity;
            characterController.Move(velocity * Time.deltaTime);

            if (serverMoveDirection.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(serverMoveDirection, Vector3.up);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }

        private void CreateNameplate()
        {
            if (nameplateTransform != null)
                return;

            GameObject label = new GameObject("Player Nameplate");
            label.transform.SetParent(transform, false);
            label.transform.localPosition = new Vector3(0f, 2.25f, 0f);

            nameplateText = label.AddComponent<TextMesh>();
            nameplateText.anchor = TextAnchor.MiddleCenter;
            nameplateText.alignment = TextAlignment.Center;
            nameplateText.fontSize = 48;
            nameplateText.characterSize = 0.08f;
            nameplateText.color = Color.white;
            nameplateText.richText = false;
            nameplateText.text = displayName;
            nameplateTransform = label.transform;
        }

        private void OnDisplayNameChanged(string oldValue, string newValue)
        {
            RefreshNameplate();
        }

        private void RefreshNameplate()
        {
            if (nameplateText != null)
                nameplateText.text = displayName;
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        private static string SanitizeDisplayName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "Житель";

            System.Text.StringBuilder builder = new System.Text.StringBuilder(20);
            foreach (char character in value.Trim())
            {
                if (char.IsControl(character))
                    continue;

                builder.Append(character);
                if (builder.Length >= 20)
                    break;
            }

            string result = builder.ToString().Trim();
            return string.IsNullOrWhiteSpace(result) ? "Житель" : result;
        }
    }
}