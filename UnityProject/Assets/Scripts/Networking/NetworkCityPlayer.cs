using BlackPonchik.Input;
using BlackPonchik.Player;
using Mirror;
using UnityEngine;

namespace BlackPonchik.Networking
{
    /// <summary>
    /// Server-authoritative prototype movement.
    /// Clients send only a requested planar direction; the server applies movement
    /// and NetworkTransform replicates the resulting transform to observers.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class NetworkCityPlayer : NetworkBehaviour
    {
        [SerializeField, Min(0.1f)] private float moveSpeed = 4.2f;
        [SerializeField, Min(0.1f)] private float rotationSpeed = 12f;
        [SerializeField] private float gravity = -20f;
        [SerializeField, Min(0.05f)] private float inputSendInterval = 0.05f;
        [SerializeField, Min(0.1f)] private float inputTimeout = 0.3f;

        private CharacterController characterController;
        private VirtualJoystick movementJoystick;
        private Transform cameraTransform;
        private Vector3 serverMoveDirection;
        private float verticalVelocity;
        private float nextInputSendTime;
        private double lastServerInputTime;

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
        }

        public override void OnStartClient()
        {
            base.OnStartClient();

            // CharacterController simulation belongs to the server only.
            if (!isServer && characterController != null)
                characterController.enabled = false;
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

            Debug.Log("BLACK PONCHIK: local network player ready.");
        }

        private void Update()
        {
            if (isLocalPlayer)
                ReadAndSendLocalInput();

            if (isServer)
                SimulateServerMovement();
        }

        private void ReadAndSendLocalInput()
        {
            if (NetworkTime.localTime < nextInputSendTime)
                return;

            nextInputSendTime = (float)NetworkTime.localTime + inputSendInterval;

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
            requestedDirection.y = 0f;

            // Bound and normalize client input before using it on the server.
            serverMoveDirection = Vector3.ClampMagnitude(requestedDirection, 1f);
            lastServerInputTime = NetworkTime.time;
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
    }
}
