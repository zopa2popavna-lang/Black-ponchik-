using BlackPonchik.Input;
using BlackPonchik.Player;
using Mirror;
using UnityEngine;

namespace BlackPonchik.Networking
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class NetworkCityPlayer : NetworkBehaviour
    {
        [SerializeField, Min(0.1f)] private float moveSpeed = 4.2f;
        [SerializeField, Min(0.1f)] private float rotationSpeed = 12f;
        [SerializeField] private float gravity = -20f;

        private CharacterController characterController;
        private VirtualJoystick movementJoystick;
        private Transform cameraTransform;
        private float verticalVelocity;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
        }

        public override void OnStartClient()
        {
            base.OnStartClient();

            if (!isLocalPlayer && characterController != null)
                characterController.enabled = false;
        }

        public override void OnStartLocalPlayer()
        {
            base.OnStartLocalPlayer();

            if (characterController != null)
                characterController.enabled = true;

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
            if (!isLocalPlayer || characterController == null || !characterController.enabled)
                return;

            Vector2 input = movementJoystick != null
                ? movementJoystick.Value
                : new Vector2(UnityEngine.Input.GetAxisRaw("Horizontal"), UnityEngine.Input.GetAxisRaw("Vertical"));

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

            if (characterController.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;

            verticalVelocity += gravity * Time.deltaTime;

            Vector3 velocity = direction * moveSpeed;
            velocity.y = verticalVelocity;
            characterController.Move(velocity * Time.deltaTime);

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }
    }
}
