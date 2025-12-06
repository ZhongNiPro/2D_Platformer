using UnityEngine;

[RequireComponent(typeof(Collider2D), typeof(Animator))]
public class Coin : MonoBehaviour
{
    private readonly float _spawnPeriod = 10f;
    private readonly string _playerTag = "Player";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag(_playerTag))
        {
            gameObject.SetActive(false);

            Invoke(nameof(WakeUpCoin), _spawnPeriod);
        }
    }

    private void WakeUpCoin()
    {
        gameObject.SetActive(true);
    }
}
