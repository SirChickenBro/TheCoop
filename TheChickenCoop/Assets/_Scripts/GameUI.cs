using UnityEngine;
using Unity.Netcode;
using TMPro;

public class GameUI : NetworkBehaviour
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
        if(!IsServer)
            return;

        string w = "Wood: " + GameManager.instance.m_woodResource.Value;
        string s = "Stone: " + GameManager.instance.m_stoneResource.Value;

        RequestUpdateResourceTextRPC(w, s);
    }

    [Rpc(SendTo.Everyone)]
    public void RequestUpdateResourceTextRPC(string woodText, string stoneText)
    {
        _woodText.text = woodText;
        _stoneText.text = stoneText;
    }
    
    public void updateStatsText(PlayerController player)
    {
        if(!IsServer)
            return;

        string pnum = "Player #"+player.playerNum;
        string pwalls = "Walls: "+player.walls;
        string presources = "Resources: "+player.gathered;
        string pkills = "Kills: "+player.kills;

        RequestUpdateLeaderboardRPC(player.playerNum, pnum, pwalls, presources, pkills);
    }

    [Rpc(SendTo.Everyone)]
    private void RequestUpdateLeaderboardRPC(int n, string p, string w, string r, string k)
    {
        _playerStatsContainers[n-1].pName.text = p;
        _playerStatsContainers[n-1].pWalls.text = w;
        _playerStatsContainers[n-1].pGathered.text = r;
        _playerStatsContainers[n-1].pKills.text = k;
    }
}
