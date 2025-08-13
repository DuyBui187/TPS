using UnityEngine;

namespace Controller
{
    public class ThirdPersonCamera : PlayerCamera
    {
        #region === Inspector Settings ===

        [Header("Camera Positioning")]
        [SerializeField, Range(0f, 2f)]
        private float m_Offset = 1.5f;

        [SerializeField, Range(0f, 360f)]
        private float m_CameraSpeed = 90f;

        [Header("Zoom Settings")]
        [SerializeField] private float normalDistance = 5f;
        [SerializeField] private float zoomedDistance = 2.5f;
        [SerializeField] private float zoomSpeed = 5f;

        #endregion

        #region === Private Fields ===

        private float targetDistance;
        private float currentZoomDistance;

        private Vector3 m_LookPoint;
        private Vector3 m_TargetPos;

        private PlayerControl player;

        #endregion

        #region === Unity Events ===

        private void Start()
        {
            player = PlayerControl.Instance;

            m_Distance = normalDistance;
            targetDistance = normalDistance;
            currentZoomDistance = normalDistance;
        }

        private void LateUpdate()
        {
            HandleZoomInput();
            UpdateCameraPosition();
            Move(Time.deltaTime);
        }

        public override void SetInput(in Vector2 delta, float scroll)
        {
            base.SetInput(delta, scroll);
        }

        #endregion

        #region === Zoom Logic ===

        private void HandleZoomInput()
        {
            bool isRunning = player != null && player.characterMover.IsRun;
            bool isJumping = !player.GetComponent<CharacterController>().isGrounded;

            if (!isRunning && !isJumping && Input.GetMouseButton(1))
            {
                targetDistance = zoomedDistance;
            }
            else
            {
                targetDistance = normalDistance;
            }

            currentZoomDistance = Mathf.Lerp(currentZoomDistance, targetDistance, Time.deltaTime * zoomSpeed);
        }

        #endregion

        #region === Camera Update ===

        private void UpdateCameraPosition()
        {
            var dir = new Vector3(0, 0, -currentZoomDistance); // Dùng khoảng cách zoom riêng
            var rot = Quaternion.Euler(m_Angles.x, m_Angles.y, 0f);

            var playerPos = (m_Player == null) ? Vector3.zero : m_Player.position;
            m_LookPoint = playerPos + m_Offset * Vector3.up;
            m_TargetPos = m_LookPoint + rot * dir;
        }

        private void Move(float deltaTime)
        {
            camera();
            target();

            void camera()
            {
                var direction = m_TargetPos - m_Transform.position;
                var delta = m_CameraSpeed * deltaTime;

                if (delta * delta > direction.sqrMagnitude)
                    m_Transform.position = m_TargetPos;
                else
                    m_Transform.position += delta * direction.normalized;

                m_Transform.LookAt(m_LookPoint);
            }

            void target()
            {
                if (m_Target == null)
                    return;

                m_Target.position = m_Transform.position + m_Transform.forward * TargetDistance;
            }
        }

        #endregion
    }
}
