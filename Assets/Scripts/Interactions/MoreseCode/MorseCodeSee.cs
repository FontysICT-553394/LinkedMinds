using System.Collections;
using UnityEngine;

public class MorseCodeSee : MonoBehaviour
{
    [SerializeField] private SpriteRenderer flashingMorseCode;

    [Header("Timing Settings")]
    [SerializeField] private float dot = 0.2f;
    [SerializeField] private float dash = 0.6f;
    [SerializeField] private float intraSymbolGap = 0.2f;
    [SerializeField] private float letterGap = 0.2f;
    [SerializeField] private float wordGap = 1f;

    private Coroutine showingCoroutine;

    public void DisplayMorseCode(string morseCode)
    {
        if (string.IsNullOrEmpty(morseCode) || flashingMorseCode == null || !gameObject.activeInHierarchy) 
            return;

        if (showingCoroutine != null)
            StopCoroutine(showingCoroutine);
        showingCoroutine = StartCoroutine(DisplayFlashingMorseCode(morseCode));
    }

    public void StopDisplayingMorseCode(bool success = false)
    {
        if (!gameObject.activeInHierarchy) 
            return;

        if (showingCoroutine != null)
        {
            StopCoroutine(showingCoroutine);
            showingCoroutine = null;
        }

        if (success)
        {
            flashingMorseCode.enabled = true;
            flashingMorseCode.color = Color.limeGreen;
        }
        else
        {
            flashingMorseCode.enabled = true;
            flashingMorseCode.color = Color.red;
        }
    }

    public IEnumerator DisplayFlashingMorseCode(string morseCode)
    {
        yield return new WaitForSeconds(3f);

        if (flashingMorseCode == null) yield break;
        flashingMorseCode.color = Color.white;
        flashingMorseCode.enabled = false;

        foreach (char ch in morseCode)
        {
            switch (ch)
            {
                case '.':
                    flashingMorseCode.enabled = true;
                    yield return new WaitForSeconds(dot);
                    flashingMorseCode.enabled = false;
                    yield return new WaitForSeconds(intraSymbolGap);
                    break;

                case '-':
                    flashingMorseCode.enabled = true;
                    yield return new WaitForSeconds(dash);
                    flashingMorseCode.enabled = false;
                    yield return new WaitForSeconds(intraSymbolGap);
                    break;

                case ' ':
                    yield return new WaitForSeconds(letterGap);
                    break;

                case '/':
                    yield return new WaitForSeconds(wordGap);
                    break;

                default:
                    yield return null;
                    break;
            }
        }

        flashingMorseCode.enabled = false;
        showingCoroutine = StartCoroutine(DisplayFlashingMorseCode(morseCode));
    }
}