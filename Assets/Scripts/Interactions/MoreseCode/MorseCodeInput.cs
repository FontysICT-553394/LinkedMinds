using TMPro;
using UnityEngine;

public class MorseCodeInput : MonoBehaviour
{
    [SerializeField] private MorseCodeManager morseCodeManager;
    [SerializeField] private TMP_Text morseCodeText;
    
    public void SubmitMorseCode()
    {
        string inputMorseCode = morseCodeText.text.Trim();
        morseCodeManager.SubmitMorseCodeServerRpc(inputMorseCode);
    }
}