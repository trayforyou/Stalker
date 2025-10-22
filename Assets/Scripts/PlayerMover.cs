using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerMover : MonoBehaviour
{
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private float _speed = 3f;
    [SerializeField] private float _jumpForce = 3f;
    [SerializeField] private float _horizontalSensitivity = 10f;
    [SerializeField] private float _verticalSensitivity = 10f;
    [SerializeField] private float _verticalMinAngle = -89f;
    [SerializeField] private float _verticalMaxAngle = 90f;

    private Vector3 _verticalVelocity;
    private Transform _transform;
    private PlayerInput _playerInput;
    private CharacterController _characterController;
    private float _cameraAngle;
    private float _verticalMoveValue;
    private float _horizontalMoveValue;

    private void Awake()
    {
        _verticalMoveValue = 0;
        _horizontalMoveValue = 0;
        _transform = transform;
        _characterController = GetComponent<CharacterController>();
        _playerInput = GetComponent<PlayerInput>();
    }

    private void OnEnable()
    {
        _playerInput.Jumping += TryJump;
        _playerInput.MousePositionChanged += MoveCamera;
        _playerInput.ChangedHorizontal += SetHorizontalMove;
        _playerInput.ChangedVertical += SetVerticalMove;
    }

    private void OnDisable()
    {
        _playerInput.Jumping -= TryJump;
        _playerInput.MousePositionChanged -= MoveCamera;
        _playerInput.ChangedHorizontal -= SetHorizontalMove;
        _playerInput.ChangedVertical -= SetVerticalMove;
    }

    private void FixedUpdate() =>
        TryMove();

    private void SetVerticalMove(float value) =>
        _verticalMoveValue = value;

    private void SetHorizontalMove(float value) =>
        _horizontalMoveValue = value;

    private void TryMove()
    {
        if (_characterController == null)
            return;

        if (_characterController.isGrounded)
            TryRun();
        else
            Fall();
    }

    private void TryRun()
    {
        Vector3 forward = Vector3.ProjectOnPlane(_cameraTransform.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(_cameraTransform.right, Vector3.up).normalized;
        Vector3 playerSpeed = (forward * _verticalMoveValue + right * _horizontalMoveValue) * _speed;

        _characterController.Move((playerSpeed + _verticalVelocity) * Time.deltaTime);
    }

    private void Fall()
    {
        var horizontalVelocity = _characterController.velocity;
        horizontalVelocity.y = 0;
        _verticalVelocity += Physics.gravity * Time.deltaTime;

        _characterController.Move((horizontalVelocity + _verticalVelocity) * Time.deltaTime);
    }

    private void MoveCamera(Vector2 mousePosition)
    {
        _cameraAngle -= mousePosition.y * _verticalSensitivity;
        _cameraAngle = Mathf.Clamp(_cameraAngle, _verticalMinAngle, _verticalMaxAngle);
        _cameraTransform.localEulerAngles = Vector3.right * _cameraAngle;

        _transform.Rotate(Vector3.up, mousePosition.x * _horizontalSensitivity);
    }

    private void TryJump()
    {
        if (_characterController.isGrounded)
            _verticalVelocity = Vector3.up * _jumpForce;
    }
}