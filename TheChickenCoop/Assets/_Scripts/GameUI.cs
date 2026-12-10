using UnityEngine;
using TMPro;

public class GameUI : MonoBehaviour
{
    [SerializeField] private GameObject _leaderboardPanel;
    [SerializeField] private TMP_Text _woodText;
    [SerializeField] private TMP_Text _stoneText;

    public static GameUI instance;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        _woodText.text += " 0";
        _stoneText.text += " 0";
    }
    
    public void OnToggleLeaderboard()
    {
        if (!_leaderboardPanel.activeSelf)
        {
            _leaderboardPanel.SetActive(true);
        }
        else
        {
            _leaderboardPanel.SetActive(false);
        }
    }

    public void updateResourceQuanitities()
    {
        _woodText.text = "Wood: " + GameManager.instance.m_woodResource.Value;
        _stoneText.text = "Stone: " + GameManager.instance.m_stoneResource.Value; 
    }
}
