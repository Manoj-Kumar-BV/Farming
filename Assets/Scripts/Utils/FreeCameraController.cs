using UnityEngine;
using UnityEngine.EventSystems;

namespace Farm.Utils
{
    [DisallowMultipleComponent]
    public sealed class FreeCameraController : MonoBehaviour
    {
        [Header("Pan")]
        [SerializeField] private float _moveSpeed = 6f;
        [SerializeField] private float _fastMoveMultiplier = 2.5f;
        
        [Header("Mouse Drag")]
        [SerializeField] private float _dragSpeed = 0.02f;

        [Header("Rotation")]
        [SerializeField] private bool _enableRotation = true;
        [SerializeField] private bool _requireAltForLeftMouseRotate = true;
        [SerializeField] private float _rotationSpeed = 0.2f;
        [SerializeField] private float _orbitDistance = 8f;
        [SerializeField] private float _minPitch = 15f;
        [SerializeField] private float _maxPitch = 80f;

        [Header("Zoom")]
        [SerializeField] private float _zoomSpeed = 0.8f;
        [SerializeField] private float _minHeight = 1.5f;
        [SerializeField] private float _maxHeight = 12f;

        [Header("UI")]
        [SerializeField] private bool _disableWhenPointerOverUI = true;

        private Vector3 _lastMousePosition;

        private bool _isRotating;
        private Vector3 _orbitPivot;
        private float _pitch;

        private void Update()
        {
            if (_disableWhenPointerOverUI && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            HandleKeyboardPan();
            HandleMouseDragPan();
            HandleRotation();
            HandleZoom();
        }

        private void HandleKeyboardPan()
        {
            var horizontal = Input.GetAxisRaw("Horizontal");
            var vertical = Input.GetAxisRaw("Vertical");

            if (Mathf.Approximately(horizontal, 0f) && Mathf.Approximately(vertical, 0f))
            {
                return;
            }

            var right = transform.right;
            right.y = 0f;
            right.Normalize();

            var forward = transform.forward;
            forward.y = 0f;
            forward.Normalize();

            var direction = (right * horizontal + forward * vertical);
            if (direction.sqrMagnitude > 1f)
            {
                direction.Normalize();
            }

            var speed = _moveSpeed;
            if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
            {
                speed *= _fastMoveMultiplier;
            }

            transform.position += direction * speed * Time.deltaTime;
        }

        private void HandleMouseDragPan()
        {
            if (Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2))
            {
                _lastMousePosition = Input.mousePosition;
            }

            if (!Input.GetMouseButton(1) && !Input.GetMouseButton(2))
            {
                return;
            }

            var mouseDelta = Input.mousePosition - _lastMousePosition;
            _lastMousePosition = Input.mousePosition;

            var right = transform.right;
            right.y = 0f;
            right.Normalize();

            var forward = transform.forward;
            forward.y = 0f;
            forward.Normalize();

            var movement = (-right * mouseDelta.x - forward * mouseDelta.y) * _dragSpeed;
            transform.position += movement;
        }

        private void HandleRotation()
        {
            if (!_enableRotation)
            {
                return;
            }

            var altHeld = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
            var canRotateWithLeftMouse = !_requireAltForLeftMouseRotate || altHeld;

            if (Input.GetMouseButtonDown(0) && canRotateWithLeftMouse)
            {
                _isRotating = true;
                _lastMousePosition = Input.mousePosition;

                _orbitPivot = transform.position + transform.forward * Mathf.Max(0.01f, _orbitDistance);

                var euler = transform.eulerAngles;
                _pitch = NormalizeAngle(euler.x);
            }

            if (Input.GetMouseButtonUp(0))
            {
                _isRotating = false;
            }

            if (!_isRotating)
            {
                return;
            }

            var mouseDelta = Input.mousePosition - _lastMousePosition;
            _lastMousePosition = Input.mousePosition;

            var yawDelta = mouseDelta.x * _rotationSpeed;
            var pitchDelta = -mouseDelta.y * _rotationSpeed;

            var targetPitch = Mathf.Clamp(_pitch + pitchDelta, _minPitch, _maxPitch);
            var appliedPitchDelta = targetPitch - _pitch;
            _pitch = targetPitch;

            transform.RotateAround(_orbitPivot, Vector3.up, yawDelta);
            transform.RotateAround(_orbitPivot, transform.right, appliedPitchDelta);
        }

        private static float NormalizeAngle(float degrees)
        {
            degrees %= 360f;
            if (degrees > 180f) degrees -= 360f;
            return degrees;
        }

        private void HandleZoom()
        {
            var scroll = Input.mouseScrollDelta.y;
            if (Mathf.Approximately(scroll, 0f))
            {
                return;
            }

            var direction = transform.forward;
            var nextPosition = transform.position + direction * (scroll * _zoomSpeed);
            nextPosition.y = Mathf.Clamp(nextPosition.y, _minHeight, _maxHeight);

            transform.position = nextPosition;
        }
    }
}
