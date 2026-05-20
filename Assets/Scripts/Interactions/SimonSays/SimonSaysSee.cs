using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimonSaysSee : MonoBehaviour
{
    [SerializeField] private SpriteRenderer red;
    [SerializeField] private SpriteRenderer green;
    [SerializeField] private SpriteRenderer blue;
    [SerializeField] private SpriteRenderer yellow;

    private Color defaultColorRedHex;
    private Color defaultColorGreenHex;
    private Color defaultColorBlueHex;
    private Color defaultColorYellowHex;

    private bool keepShowingPattern = false;
    private Coroutine showingPatternCoroutine;

    private void Start()
    {
        defaultColorRedHex = red.color;
        defaultColorGreenHex = green.color;
        defaultColorBlueHex = blue.color;
        defaultColorYellowHex = yellow.color;
    }

    public void StartShowingPattern(List<string> pattern)
    {
        if (keepShowingPattern)
            StopShowingPattern();
        
        keepShowingPattern = true;
        showingPatternCoroutine = StartCoroutine(ShowPattern(new List<string>(pattern)));
    }

    

    private IEnumerator ShowPattern(List<string> pattern)
    {
        while (keepShowingPattern)
        {
            yield return new WaitForSeconds(1f);

            foreach (string s in pattern)
            {
                GlowSquare(s);
                yield return new WaitForSeconds(1f);
                ResetSquareColor(s);
                yield return new WaitForSeconds(0.5f);
            }
        }
    }
    
    public void StopShowingPattern()
    {
        keepShowingPattern = false;
        
        if (showingPatternCoroutine != null)
            StopCoroutine(showingPatternCoroutine);
        
        ResetSquareColor("R");
        ResetSquareColor("G");
        ResetSquareColor("B");
        ResetSquareColor("Y");
    }
    
    private void GlowSquare(string square)
    {
        switch (square)
        {
            case "R":
                red.color = Color.red;
                break;
            case "G":
                green.color = Color.green;
                break;
            case "B":
                blue.color = Color.blue;
                break;
            case "Y":
                yellow.color = Color.yellow;
                break;
        }
    }

    private void ResetSquareColor(string square)
    {
        switch (square)
        {
            case "R":
                red.color = defaultColorRedHex;
                break;
            case "G":
                green.color = defaultColorGreenHex;
                break;
            case "B":
                blue.color = defaultColorBlueHex;
                break;
            case "Y":
                yellow.color = defaultColorYellowHex;
                break;
        }
    }
    
}
