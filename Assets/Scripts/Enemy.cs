using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(Animator))]
public class Enemy : MonoBehaviour
{

    private readonly string _groundSensorName = "GroundSensor";
    private readonly string _barrierSensorName = "BarrierSensor";
    private readonly string _findTargetName = "FindTarget";
    private readonly string _animationStateName = "AnimState";
    private readonly float _directionIndex = -1f;
    private readonly float _normalSpeed = 2f;

    private float _speed;
    private bool _haveFirstContact = false;
    private Vector2 _displacement = new(2f, 0);
    private Vector2 _startPosition;
    private Vector2 _target;
    private Animator _animator;
    private GroundSensor _groundSensor;
    private GroundSensor _barrierSensor;
    private FindTarget _findTarget;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _groundSensor = transform.Find(_groundSensorName).GetComponent<GroundSensor>();
        _barrierSensor = transform.Find(_barrierSensorName).GetComponent<GroundSensor>();
        _findTarget = transform.Find(_findTargetName).GetComponent<FindTarget>();
        _startPosition = FindStartPosition();
        _target = _startPosition + _displacement;
        _speed = _normalSpeed;
    }

    private Vector2 FindStartPosition()
    {
        RaycastHit2D raycastHit = Physics2D.Raycast(transform.position, Vector2.down);

        return raycastHit.point;
    }

    private void Update()
    {
        if (_groundSensor.GetState())
        {
            _haveFirstContact = true;
        }

        if (_findTarget.HasTarget())
        {
            _target = _findTarget.ReceiveTarget();
        }
        else
        {
            _speed = _normalSpeed;
        }

        _target = new(_target.x, transform.position.y);

        if (_haveFirstContact && _groundSensor.GetState())
        {
            transform.position = Vector2.MoveTowards(transform.position, _target, _speed * Time.deltaTime);
            _animator.SetInteger(_animationStateName, 1);
        }

        if (_findTarget.HasTarget() && (_findTarget.IsTargetClose()
            || _barrierSensor.GetState() || _groundSensor.GetState() == false))
        {
            _speed = 0f;
            _animator.SetInteger(_animationStateName, 0);
        }
        else
        {
            _speed = _normalSpeed;
        }

        ChangeTarget();
        ChangeDirection(_displacement.x < 0);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(_target, .1f);
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(_startPosition, .1f);
    }

    private void ChangeDirection(bool leftDirection)
    {
        Vector2 scale = transform.localScale;
        _findTarget.SetDirection(leftDirection);

        if (leftDirection)
        {
            if (scale.x < 0)
            {
                scale.x *= _directionIndex;
                transform.localScale = scale;
            }
        }
        else
        {
            if (scale.x > 0)
            {
                scale.x *= _directionIndex;
                transform.localScale = scale;
            }
        }
    }

    private void ChangeTarget()
    {
        if (_haveFirstContact && _findTarget.HasTarget() == false 
            && (Vector2.Distance(transform.position, _target) < Mathf.Epsilon
            || _barrierSensor.GetState() || _groundSensor.GetState() == false))
        {
            _displacement *= _directionIndex;
            _target = _startPosition + _displacement;
        }
    }
}
