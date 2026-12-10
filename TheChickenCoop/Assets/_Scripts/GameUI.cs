using UnityEngine;
using Unity.Netcode;
using TMPro;

public class GameUI : MonoBehaviour
{
    [SerializeField] private GameObject _leaderboardPanel;
    [SerializeField] private TMP_Text _woodText;
    [SerializeField] private TMP_Text _stoneText;

    [SerializeField] private PlayerStatsContainer[] _playerStatsContainers;

    public static GameUI instance;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        _leaderboardPanel.SetActive(false);
        _woodText.text = "Wood: 0";
        _stoneText.text = "Stone: 0";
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
    
    [Rpc(SendTo.Everyone)]
    public void updateStatsText(PlayerController player)
    {
        Debug.Log(player.playerNum);
        Debug.Log(player.kills);
        Debug.Log(player.gathered);
        Debug.Log(player.walls);

        _playerStatsContainers[player.playerNum-1].pName.text = "Player "+player.playerNum;
        _playerStatsContainers[player.playerNum-1].pWalls.text = "Walls: "+player.walls;
        _playerStatsContainers[player.playerNum-1].pGathered.text = "Resources: "+player.gathered;
        _playerStatsContainers[player.playerNum-1].pKills.text = "Kills: "+player.kills;
    }
}
