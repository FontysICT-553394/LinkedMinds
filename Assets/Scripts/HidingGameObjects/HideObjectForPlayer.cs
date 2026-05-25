using Unity.Netcode;
using UnityEngine;

public class HideObjectForPlayer : NetworkBehaviour
{
    [SerializeField] private bool hideForHost = false;
    [SerializeField] private bool hideForClient = false;
    
    public override void OnNetworkSpawn()
    {
        if (IsServer && hideForHost)
            gameObject.SetActive(false);
        else if (!IsHost && IsClient && hideForClient)
            gameObject.SetActive(false);
    }
}
