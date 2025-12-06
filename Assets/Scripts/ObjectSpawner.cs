using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [SerializeField] private Coin _coin;

    private readonly string _spawnPointCoins = "Coins";
    private GameObject _coinPosition;

    [SerializeField] private Player _player;

    private readonly string _spawnPointPlayer = "Player";
    private readonly float _respawnPlayerTime = 1f;
    private GameObject _playerPosition;

    [SerializeField] private Enemy _enemy;

    private readonly string _spawnPointEnemy = "Enemy";
    private GameObject _enemyPosition;

    private void Awake()
    {
        SpawnCoins();
        SpawnPlayer();
        SpawnEnemy();
    }

    private void SpawnCoins()
    {
        _coinPosition = GameObject.Find(_spawnPointCoins);

        foreach (Transform spawnPoint in _coinPosition.GetComponentInChildren<Transform>())
        {
            _coin.transform.position = spawnPoint.transform.position;
            Instantiate(_coin);
        }
    }

    private void SpawnPlayer()
    {
        Player player = Instantiate(_player);
        _playerPosition = GameObject.Find(_spawnPointPlayer);
        player.transform.position = _playerPosition.transform.position;
        player.IsDead += RespawnPlayer;
    }

    private void RespawnPlayer(Player player)
    {
        player.IsDead -= RespawnPlayer;
        Invoke(nameof(SpawnPlayer), _respawnPlayerTime);
    }

    private void SpawnEnemy()
    {
        _enemyPosition = GameObject.Find(_spawnPointEnemy);

        foreach (Transform spawnPoint in _enemyPosition.GetComponentInChildren<Transform>())
        {
            _enemy.transform.position = spawnPoint.transform.position;
            Instantiate(_enemy);
        }
    }
}
