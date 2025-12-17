using UnityEngine;

public class PowerUpsSpawnerManager : MonoBehaviour
{
    [SerializeField] private FactorySpawner<PowerUp> _powerUpFactory = new FactorySpawner<PowerUp>();
    [SerializeField] private PowerUp[] _powerUpPrefabs;
    [SerializeField] private GameObject[] _spawnPoints;

    #region SINGLETON

    static public PowerUpsSpawnerManager Instance;

    private void Awake()
    {
        if (Instance != null) Destroy(Instance);
        Instance = this;
    }
    #endregion


    private void Start()
    {
        // get spawn points from children
        _spawnPoints = new GameObject[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            _spawnPoints[i] = transform.GetChild(i).gameObject;
        }
        SpawnPowerUps();
    }

    private void SpawnPowerUps()
    {
        for (int i = 0; i < _spawnPoints.Length; i++)
        {   
            Transform spawnPoint = _spawnPoints[i].transform;
            _powerUpFactory.Fabricate(
                        _powerUpPrefabs[Random.Range(0, _powerUpPrefabs.Length)], 
                        spawnPoint.position,
                        spawnPoint);
        }
    }

    public void ResetPowerUp(GameObject spawnPoint)
    {
        Transform spawnTransform = spawnPoint.transform;
        _powerUpFactory.Fabricate(
                    _powerUpPrefabs[Random.Range(0, _powerUpPrefabs.Length)],
                    spawnTransform.position,
                    spawnTransform);
    }
}