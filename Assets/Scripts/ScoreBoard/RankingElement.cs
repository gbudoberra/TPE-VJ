using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RankingElement : MonoBehaviour{
    [SerializeField] private Text _id;
    [SerializeField] private TextMeshProUGUI _name;
    [SerializeField] private TextMeshProUGUI _score;
    
    public void Init(RankingModel model){
        // _id.text = model.Id.ToString();
        _name.text = model.Name;
        _score.text = model.Score.ToString();
    }
}