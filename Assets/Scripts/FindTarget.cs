using UnityEngine;

public class FindTarget : MonoBehaviour
{
    private readonly string _playerName = "Player";
    private readonly float _impactDistance = .7f;
    private readonly float _attractDistance = 3f;

    private bool _haveTarget = false;
    private bool _isTargetClose = false;
    private Vector2 _target = Vector2.zero;
    private Vector2 _direction = Vector2.left;

    public Vector2 ReceiveTarget() => _target;
    public bool HasTarget() => _haveTarget;
    public bool IsTargetClose() => _isTargetClose;

    public void SetDirection(bool leftDirection)
    {
        if (leftDirection)
        {
            _direction = Vector2.left;
        }
        else
        {
            _direction = Vector2.right;
        }
    }

    private void FixedUpdate()
    {
        RaycastHit2D raycastHit = Physics2D.Raycast(transform.position, _direction, _attractDistance);
        Debug.DrawRay(transform.position, _direction * _attractDistance, Color.green);
        Debug.Log(raycastHit.collider?.name);

        if (raycastHit.collider?.tag == _playerName)
        {
            _target = raycastHit.point;
            _haveTarget = true;

            if (raycastHit.distance <= _impactDistance)
            {
                _isTargetClose = true;
            }
            else
            {
                _isTargetClose = false;
            }
        }
        else
        {
            _haveTarget = false;
            _isTargetClose = false;
        }
    }
}

