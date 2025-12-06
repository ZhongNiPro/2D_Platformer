using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(Animator))]
public class Player : MonoBehaviour
{
    [SerializeField] private float _speed = 4.0f;
    [SerializeField] private float _jumpForce = 8f;

    private readonly string _groundSensorName = "GroundSensor";
    private readonly string _groundedName = "Grounded";
    private readonly string _horizontalName = "Horizontal";
    private readonly string _airSpeedName = "AirSpeedY";
    private readonly string _jumpName = "Jump";
    private readonly string _animationStateName = "AnimState";
    private readonly float _delayToMove = 0.05f;
    private readonly int _animationStateRun = 1;
    private readonly int _animationStateIdle = 0;
    private Animator _animator;
    private Rigidbody2D _body;
    private GroundSensor _groundSensor;
    private bool _isGrounded = true;
    private float _delayToIdle = 0.0f;
    private float _deathAltitude = -9f;

    public event Action<Player> IsDead;

    void Start()
    {
        _animator = GetComponent<Animator>();
        _body = GetComponent<Rigidbody2D>();
        _groundSensor = transform.Find(_groundSensorName).GetComponent<GroundSensor>();
    }

    void Update()
    {
        if (_isGrounded == false && _groundSensor.GetState())
        {
            _isGrounded = true;
            _animator.SetBool(_groundedName, _isGrounded);
        }

        if (_isGrounded && _groundSensor.GetState() == false)
        {
            _isGrounded = false;
            _animator.SetBool(_groundedName, _isGrounded);
        }

        float inputX = Input.GetAxis(_horizontalName);

        if (inputX > 0)
        {
            GetComponent<SpriteRenderer>().flipX = false;
        }
        else if (inputX < 0)
        {
            GetComponent<SpriteRenderer>().flipX = true;
        }

        _body.velocity = new Vector2(inputX * _speed, _body.velocity.y);

        _animator.SetFloat(_airSpeedName, _body.velocity.y);

        if (Input.GetKeyDown(KeyCode.Space) && _isGrounded)
        {
            _animator.SetTrigger(_jumpName);
            _body.velocity = new Vector2(_body.velocity.x, _jumpForce);
        }
        else if (Mathf.Abs(inputX) > Mathf.Epsilon)
        {
            _delayToIdle = _delayToMove;
            _animator.SetInteger(_animationStateName, _animationStateRun);
        }
        else
        {
            _delayToIdle -= Time.deltaTime;

            if (_delayToIdle < 0)
                _animator.SetInteger(_animationStateName, _animationStateIdle);
        }

        if (transform.position.y <= _deathAltitude)
        {
            IsDead.Invoke(this);
            Destroy(gameObject);
        }
    }
}
