using System.Collections.Generic;
using UnityEngine;

public class RankingManager : MonoBehaviour
{
    [SerializeField] private GameObject _elementPrefab;
    [SerializeField] private Transform _parentLayerGroup;

    private RankingDB _rankingDB = new RankingDB();
    private List<RankingModel> _topPlayers = new List<RankingModel>();
    private List<string> _defaultNames ;

    private void Start()
    {
        _defaultNames = new List<string> { "Alice", "Bob", "Charlie", "Diana", "Ethan", "Fiona", "George", "Hannah", "Ian", "Julia" };
        
        for (int i = 0; i < 10; i++)
        {
            _topPlayers.Add(new RankingModel
            {
                Id = i + 1,
                Name = _defaultNames[Random.Range(0, _defaultNames.Count)],
                Score = Random.Range(0, 200)
            });
            _rankingDB.InsertRanking(_topPlayers[i]);
        }
        _topPlayers = _rankingDB.GetAllRecords();
        _topPlayers.Add(new RankingModel
        {
            Id = 11,
            Name = PlayerPrefs.GetString("playerName"),
            Score = PlayerPrefs.GetInt("final_score")
        });
        _topPlayers.Sort((a, b) => b.Score.CompareTo(a.Score));

        foreach (var player in _topPlayers)
        {   Debug.Log("adding player");
            var element = Instantiate(_elementPrefab, _parentLayerGroup);
            element.GetComponent<RankingElement>().Init(player);
        }
    }

}