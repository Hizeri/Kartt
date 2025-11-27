using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class KartController : MonoBehaviour
{
    [Header("Wheel attachment points")]
    [SerializeField] private Transform _frontLeftWheel;
    [SerializeField] private Transform _frontRightWheel;
    [SerializeField] private Transform _rearLeftWheel;
    [SerializeField] private Transform _rearRightWheel;

    [Header("Steering")]
    [SerializeField] private float _maxSteerAngle = 30f;
    [SerializeField] private float _turnSpeed = 100f;

    [Header("Engine")]
    [SerializeField] private float _moveSpeed = 12f;
    [SerializeField] private float _reverseSpeed = 6f;

    [Header("Drift Settings")]
    [SerializeField] private float _driftPower = 2f;
    [SerializeField] private float _minDriftSpeed = 5f;

    [Header("Input")]
    [SerializeField] private InputActionReference _moveActionRef;

    private Rigidbody _rb;
    private float _throttleInput;
    private float _steerInput;
    private bool _isDrifting = false;

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.mass = 500;
        _rb.linearDamping = 0.3f;
        _rb.angularDamping = 2f;
    }

    private void OnEnable() => _moveActionRef?.action?.Enable();
    private void OnDisable() => _moveActionRef?.action?.Disable();

    private void Update()
    {
        ReadInput();
        RotateFrontWheels();
        ApplySteering();
        ApplySimpleMovement();
        ApplyDrift();
    }

    private void ReadInput()
    {
        if (_moveActionRef?.action != null)
        {
            Vector2 move = _moveActionRef.action.ReadValue<Vector2>();
            _steerInput = move.x;
            _throttleInput = move.y;
        }
    }

    private void RotateFrontWheels()
    {
        float steerAngle = _maxSteerAngle * _steerInput;

        if (_frontLeftWheel != null)
            _frontLeftWheel.localRotation = Quaternion.Euler(0f, steerAngle, 90f);

        if (_frontRightWheel != null)
            _frontRightWheel.localRotation = Quaternion.Euler(0f, steerAngle, 90f);
    }

    private void ApplySteering()
    {
        if (Mathf.Abs(_steerInput) > 0.1f)
        {
            float turnAmount = _steerInput * _turnSpeed * Time.deltaTime;

            if (_throttleInput < -0.1f)
                turnAmount = -turnAmount;

            transform.Rotate(0f, turnAmount, 0f);
        }
    }

    private void ApplySimpleMovement()
    {
        if (Mathf.Abs(_throttleInput) > 0.1f)
        {
            float currentSpeed = _throttleInput > 0 ? _moveSpeed : _reverseSpeed;
            Vector3 newVelocity = transform.forward * _throttleInput * currentSpeed;
            newVelocity.y = _rb.linearVelocity.y;
            _rb.linearVelocity = newVelocity;
        }
        else
        {
            Vector3 stopVelocity = _rb.linearVelocity * 0.9f;
            stopVelocity.y = _rb.linearVelocity.y;
            _rb.linearVelocity = stopVelocity;
        }
    }

    private void ApplyDrift()
    {
        float currentSpeed = _rb.linearVelocity.magnitude;
        bool isTurning = Mathf.Abs(_steerInput) > 0.5f;
        bool isFast = currentSpeed > _minDriftSpeed;

        bool shouldDrift = isFast && isTurning;

        if (shouldDrift && !_isDrifting)
        {
            StartDrift();
        }
        else if (!shouldDrift && _isDrifting)
        {
            StopDrift();
        }

        if (_isDrifting)
        {
            Vector3 driftForce = transform.right * _steerInput * _driftPower * currentSpeed;
            _rb.AddForce(driftForce, ForceMode.Force);

            Debug.Log(" ЗАНОС! Задняя часть скользит!");
        }
    }

    private void StartDrift()
    {
        _isDrifting = true;
        Debug.Log(" НАЧАЛО ЗАНОСА!");
    }

    private void StopDrift()
    {
        _isDrifting = false;
        Debug.Log(" КОНЕЦ ЗАНОСА");
    }
}