using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class SimonSaysManager : MonoBehaviour
{
    [SerializeField] private SimonSaysSee simonSaysSee;
    [SerializeField] private SimonSaysInput simonSaysInput;
    [SerializeField] private List<GameObject> levelObjects;
    [SerializeField] private UnityEvent onSuccess;
    
    private int currentRound = 0;
    private int maxRound = 3;
    private List<string> pattern = new();
    public int colorAmount { get; private set; }
    
    void Start()
    {
        GeneratePattern();
    }

    public void ValidateInput(List<string> input)
    {
        string inputString = string.Join(", ", input);
        string patternString = string.Join(", ", pattern);
        Debug.Log(inputString);
        Debug.Log(patternString);
        
        if (inputString.Equals(patternString))
            InputCorrect();
        else
            InputIncorrect();
    }

    private void InputCorrect()
    {
        levelObjects[currentRound].GetComponent<SpriteRenderer>().color = Color.green;
        currentRound++;

        if (currentRound >= maxRound)
        {
            StopShowingPattern();
            onSuccess.Invoke();
        }
        else
        {
            GeneratePattern();
        }
    }

    public void SuccessCondition()
    {
        Debug.Log("Simon Says Puzzle Completed!");
    }

    private void InputIncorrect()
    {
        foreach (GameObject obj in levelObjects)
            obj.GetComponent<SpriteRenderer>().color = Color.red;

        currentRound = 0;
        GeneratePattern();
    }

    private void GeneratePattern()
    {
        pattern.Clear();
        colorAmount = maxRound + currentRound;
        
        for (int i = 0; i < (colorAmount); i++)
        {
            int randomIndex = Random.Range(0, 4);
            pattern.Add(NumberToColor(randomIndex));
        }
        
        simonSaysSee.StartShowingPattern(new List<string>(pattern));
    }

    private void StopShowingPattern() => simonSaysSee.StopShowingPattern();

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
