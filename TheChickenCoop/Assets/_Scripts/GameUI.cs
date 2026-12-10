using UnityEngine;
using TMPro;

public class GameUI : MonoBehaviour
{
    [SerializeField] private GameObject _leaderboardPanel;
    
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
}
