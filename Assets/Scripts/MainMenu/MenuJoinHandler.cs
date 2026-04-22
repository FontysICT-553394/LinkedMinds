using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public class MenuJoinHandler : NetworkBehaviour
{
    [SerializeField] private NetworkManager networkManager;
    [SerializeField] private string defaultIp = "127.0.0.1";
    [SerializeField] private ushort defaultPort = 6769;
    [SerializeField] private TMP_InputField ipInputField;
    
    
    void Start()
    {
        
    }
    
    public void JoinGame()
    { 
        (string ip, ushort port) = SeparateIPAndPort(ipInputField.text);
        
        var transport = networkManager.GetComponent<UnityTransport>();
        transport.SetConnectionData(ip, port);
        networkManager.StartClient();
    }

    public void HostGame()
    {
        (string ip, ushort port) = SeparateIPAndPort(ipInputField.text);
        
        var transport = networkManager.GetComponent<UnityTransport>();
        transport.SetConnectionData(defaultIp, port);
        
        if (networkManager.StartHost())
            networkManager.SceneManager.LoadScene("Game", UnityEngine.SceneManagement.LoadSceneMode.Single);
    }

    private (string ip, ushort port) SeparateIPAndPort(string ipString)
    {
        if (string.IsNullOrWhiteSpace(ipString))
            return (defaultIp, defaultPort);

        string[] splitIp = ipString.Split(':');
    
        //invalid IP; TODO: show error
        if (splitIp.Length > 2)
            return (defaultIp, defaultPort);

        string ip = splitIp[0];
        ushort port = defaultPort;
    
        if (splitIp.Length == 2)
        {
            if (!ushort.TryParse(splitIp[1], out port))
                port = defaultPort;
        }

        return (string.IsNullOrWhiteSpace(ip) ? defaultIp : ip, port);
    }
}
