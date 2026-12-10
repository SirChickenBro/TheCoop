using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Components;

public class ResourceNodes : NetworkBehaviour, IInteractable
{
    [SerializeField] private SelectionOutline m_selectionOutline;
    [SerializeField]
    private ComponentController m_componentController;

    [SerializeField]
    private List<ObjectType> m_toolTypeRequired;

    [SerializeField]
    private ObjectType m_producedObjectType;
    [SerializeField] private int m_amountToSpawn = 1;
    [SerializeField]
    private InteractAnimation m_interactAnimation;
    [SerializeField]
    private ItemsAudio m_itemsAudio;

    [SerializeField]
    private int m_maxHealth;
    
    private NetworkVariable<int> m_health = new(1);

    private ResourceSpawner m_resourceSpawner;

    public void Awake()
    {
        m_resourceSpawner = FindAnyObjectByType<ResourceSpawner>();
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        if (IsServer)
            m_health.Value = m_maxHealth;
    }
    
    public void Harvest(ObjectType toolType)
    {
        if (!IsServer)
            return;

        if(m_toolTypeRequired.Contains(toolType))
        {
            m_health.Value--;
            PlayAudioClientRpc();
            if (m_health.Value > 0)
            {
                PlayAnimationClientRpc();
            }
            else
            {
                m_health.Value = m_maxHealth;
                for(int i = 0; i<m_amountToSpawn; i++)
                {
                    Vector3 position = transform.position;
                    position.y = 0;
                    Vector2 offset = UnityEngine.Random.insideUnitCircle;
                    position.x += offset.x * 3;
                    position.z += offset.y * 3;
                    m_resourceSpawner.SpawnResource(m_producedObjectType, position);
                }
            }
        }
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void PlayAnimationClientRpc()
    {
        if (m_interactAnimation != null)
            m_interactAnimation.Shake();
       
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void PlayAudioClientRpc()
    {
        if(m_itemsAudio != null)
        {
            if(m_health.Value > 0)
            {
                m_itemsAudio.PlaySound();
            }
            else
            {
                m_itemsAudio.PlaySoundSeparate();
            }
        }
    }

    public void ToggleSelection(bool isSelected)
    {
        if (m_selectionOutline != null)
            m_selectionOutline.ToggleOutline(isSelected);
    }
}
