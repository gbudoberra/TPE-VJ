using UnityEngine;

public class ZombieSpawnerManager : MonoBehaviour
{
    [SerializeField] private FactorySpawner<Zombie> _zombieFactory = new FactorySpawner<Zombie>();
    [SerializeField] private Zombie _zombiePrefab;
    [SerializeField] private Zombie _bigZombiePrefab;
    // get spawnPoints from children
    [SerializeField] private GameObject[] _spawnPoints;
    private int _currentWave = 1;
    private float _normalZombiesPerWave = 5f;
    private float _bigZombiesPerWave = 0.25f;
    private int _zombiesLeft;

    private void Start()
    {
        ZombieKilledSubscription();
        // get spawn points from children
        _spawnPoints = new GameObject[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            _spawnPoints[i] = transform.GetChild(i).gameObject;
        }
        SpawnZombies(1);
    }

    private void SpawnZombies(int wave)
    {
        Debug.Log("Spawning wave: " + wave);
        Transform spawnPoint = _spawnPoints[Random.Range(0, _spawnPoints.Length)].transform;
        for (int i = 0; i < _normalZombiesPerWave * wave; i++)
        {   
            Debug.Log("Spawning normal zombie at wave: " + wave);
            _zombieFactory.Fabricate(
                        _zombiePrefab, 
                        spawnPoint.position + new Vector3(Random.Range(-2f, 2f), 0, Random.Range(-2f, 2f)),
                        spawnPoint);
        }
        for (int i = 0; i < Mathf.FloorToInt(_bigZombiesPerWave * wave); i++)
        {
            Debug.Log("Spawning big zombie at wave: " + wave);
            _zombieFactory.Fabricate(
                        _bigZombiePrefab, 
                        spawnPoint.position + new Vector3(Random.Range(-2f, 2f), 0, Random.Range(-2f, 2f)),
                        spawnPoint);
        }
        _zombiesLeft = Mathf.FloorToInt(_normalZombiesPerWave * wave + _bigZombiesPerWave * wave);
        EventsManager.Instance.ZombieWaveStarted(_currentWave, _zombiesLeft);
    }

    public void ZombieKilled()
    {
        _zombiesLeft--;
        if (_zombiesLeft <= 0)
        {
            _currentWave++;
            SpawnZombies(_currentWave);
        }
    }

    private void ZombieKilledSubscription()
    {
        EventsManager.Instance.OnEnemyKilled += ZombieKilled;
    }

    /*
        1. 5 normales
        2. 10 normales
        3. 15 normales
        4. 20 normales + 1 grande
        5. 25 normales + 1 grande
    */
}