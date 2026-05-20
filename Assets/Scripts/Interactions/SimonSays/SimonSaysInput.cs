using System.Collections.Generic;
using UnityEngine;

public class SimonSaysInput : MonoBehaviour
{
    [SerializeField] SimonSaysManager simonSaysManager;
    
    private int currentInputIndex = 0;
    private List<string> currentInput = new();
    
    public void ReceiveInput(string color)
    {
        Debug.Log("Received input: " + color);
        currentInput.Add(color);
        currentInputIndex++;
        
        if(currentInputIndex >= simonSaysManager.colorAmount)
        {
            simonSaysManager.ValidateInput(currentInput);
            currentInput.Clear();
            currentInputIndex = 0;
        }
    }
    
    
}
