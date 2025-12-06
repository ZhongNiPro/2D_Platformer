using UnityEngine;

public class GroundSensor : MonoBehaviour
{
    private bool _isDetected = false;

    public bool GetState() => _isDetected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ground"))
        {
            _isDetected = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ground"))
        {
            _isDetected = false;
        }
    }
}
