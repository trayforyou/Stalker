using UnityEngine;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
public class Bot : MonoBehaviour
{
    [SerializeField] private PlayerMover _target;
    [SerializeField] private GroundChecker _groundChecker;
    [SerializeField] private LayerMask _targetLayer;
    [SerializeField] private float _speed;
    [SerializeField] private int _enoughDistance;

    private Rigidbody _rigidbody;
    private Transform _transform;
    private Vector3 _lastPosition;
    private Vector3 _direction;
    private bool _isNear;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _transform = GetComponent<Transform>();
        _isNear = false;
    }

    private void FixedUpdate()
    {
        if (_target != null)
            TryFollow();
    }

    private void TryFollow()
    {
        if (_groundChecker.IsGrounded)
        {
            if (_isNear && _lastPosition != _target.transform.position)
                _isNear = false;

            if (_isNear == false)
            {
                Vector3 direction = GetDirection();
                _rigidbody.velocity = direction * _speed;

                StopIfNear(direction);
            }
        }
    }

    private void StopIfNear(Vector3 direction)
    {
        if (Physics.Raycast(transform.position, direction, _enoughDistance, _targetLayer.value))
        {
            _isNear = true;
            _rigidbody.velocity = Vector3.zero;
            _lastPosition = _target.transform.position;
        }
    }

    private Vector3 GetDirection()
    {
        Vector3 direction = (_target.transform.position - _transform.position);
        direction.y = 0;

        if (direction.sqrMagnitude < float.Epsilon)
            return Vector3.zero;

        direction.Normalize();

        return direction;
    }
}