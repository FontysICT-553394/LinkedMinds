using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;

public class SimonSaysManager : NetworkBehaviour
{
    [SerializeField] private SimonSaysSee simonSaysSee;
    [SerializeField] private SimonSaysInput simonSaysInput;
    [SerializeField] private List<GameObject> levelObjects;
    [SerializeField] private UnityEvent onSuccess;

    private int currentRound = 0;
    private int maxRound = 3;
    private List<string> pattern = new();

    public NetworkVariable<int> colorAmount = new NetworkVariable<int>(0);

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            GeneratePattern();
        }
        else
        {
            // If we are a joining client, request the current pattern from the server
            RequestCurrentPatternServerRpc();
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void RequestCurrentPatternServerRpc()
    {
        if (pattern.Count > 0)
        {
            ShowPatternClientRpc(string.Join(",", pattern));
        }
    }

    [ServerRpc(RequireOwnership = false)]
    public void SubmitInputServerRpc(string inputString)
    {
        string patternString = string.Join(",", pattern);
        Debug.Log("Server validation - Input: " + inputString + " | Pattern: " + patternString);

        if (inputString.Equals(patternString))
            InputCorrect();
        else
            InputIncorrect();
    }

    private void InputCorrect()
    {
        if (!IsServer) return;

        SetLevelColorClientRpc(currentRound, Color.green);
        currentRound++;

        if (currentRound >= maxRound)
        {
            StopShowingPatternClientRpc();
            SuccessConditionClientRpc();
        }
        else
        {
            GeneratePattern();
        }
    }

    private void InputIncorrect()
    {
        if (!IsServer) return;

        ResetLevelsClientRpc();
        currentRound = 0;
        GeneratePattern();
    }

    private void GeneratePattern()
    {
        pattern.Clear();
        colorAmount.Value = maxRound + currentRound;

        for (int i = 0; i < colorAmount.Value; i++)
        {
            int randomIndex = Random.Range(0, 4);
            pattern.Add(NumberToColor(randomIndex));
        }

        ShowPatternClientRpc(string.Join(",", pattern));
    }

    [ClientRpc]
    private void ShowPatternClientRpc(string patternString)
    {
        // Only run the coroutine if this client actually has the visual object enabled
        if (simonSaysSee != null && simonSaysSee.gameObject.activeInHierarchy)
        {
            List<string> patternList = new List<string>(patternString.Split(','));
            simonSaysSee.StartShowingPattern(patternList);
        }
    }

    [ClientRpc]
    private void StopShowingPatternClientRpc()
    {
        if (simonSaysSee != null && simonSaysSee.gameObject.activeInHierarchy)
        {
            simonSaysSee.StopShowingPattern();
        }
    }

    [ClientRpc]
    private void SetLevelColorClientRpc(int roundIndex, Color color)
    {
        if (levelObjects != null && levelObjects.Count > roundIndex && levelObjects[roundIndex] != null)
        {
            levelObjects[roundIndex].GetComponent<SpriteRenderer>().color = color;
        }
    }

    [ClientRpc]
    private void ResetLevelsClientRpc()
    {
        foreach (GameObject obj in levelObjects)
        {
            if (obj != null)
            {
                obj.GetComponent<SpriteRenderer>().color = Color.red;
            }
        }
    }

    [ClientRpc]
    private void SuccessConditionClientRpc()
    {
        Debug.Log("Simon Says Puzzle Completed!");
        onSuccess?.Invoke();
    }

    private string NumberToColor(int num)
    {
        switch(num)
        {
            case 0: return "R";
            case 1: return "G";
            case 2: return "B";
            case 3: return "Y";
            default: return "";
        }
    }
}