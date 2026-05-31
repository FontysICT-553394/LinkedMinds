using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class HideComponentFromPlayer : NetworkBehaviour
{
    [SerializeField] private List<Component> componentToHide;

    [SerializeField] private bool hideForHost = false;
    [SerializeField] private bool hideForClient = false;

    public override void OnNetworkSpawn()
    {
        if (componentToHide == null || componentToHide.Count == 0) return;

        if (IsServer && hideForHost)
        {
            foreach (var comp in componentToHide)
                HideComponent(comp);
        }
        else if (!IsHost && IsClient && hideForClient)
        {
            foreach (var comp in componentToHide)
                HideComponent(comp);
        }
    }

    private void HideComponent(Component comp, bool disableGameObject = false)
    {
        if (comp == null) return;

        switch (comp)
        {
            case Behaviour b:
                b.enabled = false;
                break;
            case Renderer r:
                r.enabled = false;
                break;
            case Collider col:
                col.enabled = false;
                break;
            default:
                if (disableGameObject)
                    comp.gameObject.SetActive(false);
                else
                    Debug.LogWarning($"Can't disable component of type {comp.GetType().Name} on {gameObject.name}. Use disableGameObject=true to disable the whole GameObject.");
                break;
        }
    }
}
