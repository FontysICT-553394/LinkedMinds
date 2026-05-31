using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;

public class CodePanelManager : NetworkBehaviour
{
    [SerializeField] private CodePanelInput codePanelInput;
    [SerializeField] private UnityEvent onCodeSuccess;

    [SerializeField] private bool useRandomizedCode = false;
    [SerializeField] private string codeToUnlock;

    private NetworkVariable<FixedString32Bytes> syncedCodeToUnlock = new NetworkVariable<FixedString32Bytes>(
        "", NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            if (useRandomizedCode)
            {
                int randomCode = UnityEngine.Random.Range(0, 9999);
                syncedCodeToUnlock.Value = randomCode.ToString("D4");
            }
            else
            {
                syncedCodeToUnlock.Value = codeToUnlock;
            }
        }
    }

    public void VerifyCode(string code)
    {
        VerifyCodeServerRpc(code);
    }

    [ServerRpc(RequireOwnership = false)]
    private void VerifyCodeServerRpc(string code)
    {
        if (code.Equals(syncedCodeToUnlock.Value.ToString()))
        {
            CodeSuccessClientRpc();
        }
    }

    [ClientRpc]
    private void CodeSuccessClientRpc()
    {
        onCodeSuccess.Invoke();
    }
}