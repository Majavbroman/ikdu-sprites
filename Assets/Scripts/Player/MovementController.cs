using Unity.VisualScripting;
using UnityEngine;

public class MovementController : MonoBehaviour
{
    private Rigidbody2D _rb;
    [SerializeField] private PlayerMovementData _movementData;
    private AnimationController _animController;

    private Vector2 _inputDirection;
    private float _maxSpeed;
    private float _acceleration;
    private float _deceleration;
    private float _runMult;
    private bool _isRunning = false;

    private bool _runKeyHeld = false;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();

        _maxSpeed = _movementData.WalkMaxSpeed;
        _acceleration = _movementData.AccelerationAmount;
        _deceleration = _movementData.DecelerationAmount;
        _runMult = _movementData.RunMultiplier;
    }

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        InputReader inputReader = ServiceLocator.ForSceneOf(this).Get<InputReader>();
        _animController = ServiceLocator.For(this).Get<AnimationController>();

        inputReader.MoveEvent += OnMove;
        inputReader.RunEvent += HandleRunInput;
    }

    private void FixedUpdate()
    {
        Move(_inputDirection.normalized);
    }

    private void Move(Vector2 direction)
    {
        //Debug.Log($"Going in direction: <color=green>{direction}</color>");

        float maxSpeed = CalcMaxSpeed();

        Vector2 targetVelocity = direction * maxSpeed;
        Vector2 accelerate = new Vector2(Mathf.Abs(targetVelocity.x) > 0.01f ? _acceleration : _deceleration,
            Mathf.Abs(targetVelocity.y) > 0.01f ? _acceleration : _deceleration);

        Vector2 speedDif = targetVelocity - _rb.linearVelocity;
        Vector2 movement = speedDif * accelerate;

        //Debug.Log($"Applying movement force: <color=green>{movement}</color>");

        _rb.AddForce(movement, ForceMode2D.Force);

        if (_rb.linearVelocity.magnitude < 1.5f && _isRunning && !_runKeyHeld)
        {
            Debug.Log("<color=red>Stopping run due to low speed</color>");
            _isRunning = false;
        }

        _animController.SetMoveAnimation(direction, _isRunning);
    }

    private float CalcMaxSpeed()
    {
        if (!_isRunning && _runKeyHeld) _isRunning = true;

        return _isRunning ? _maxSpeed * _runMult : _maxSpeed;
    }

    private void OnMove(Vector2 direction)
    {
        _inputDirection = direction;
    }

    private void HandleRunInput(bool input)
    {
        _runKeyHeld = input;
    }
}
