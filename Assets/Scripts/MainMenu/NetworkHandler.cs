using UnityEngine;
using Unity.Netcode;

public class NetworkHandler : MonoBehaviour
{
    [SerializeField] private NetworkManager networkManager;
    private const int MaxPlayers = 2;

    private void Start()
    {
        networkManager.NetworkConfig.ConnectionApproval = true;
        networkManager.ConnectionApprovalCallback = ApprovalCheck;
    }

    private void ApprovalCheck(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
    {
        if (networkManager.ConnectedClientsIds.Count >= MaxPlayers)
        {
            response.Approved = false;
            response.Reason = "Server is full.";
            return;
        }
        
        response.Approved = true;
        response.CreatePlayerObject = true;
    }
}
