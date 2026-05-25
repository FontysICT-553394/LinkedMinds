using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;

public class MorseCodeManager : NetworkBehaviour
{
    [SerializeField] private MorseCodeInput morseCodeInput;
    [SerializeField] private MorseCodeSee morseCodeSee;
    [SerializeField] private List<string> morseCodeText;
    [SerializeField] private UnityEvent onSuccess;

    private string selectedSentence;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) 
            return;
        
        GenerateNewConfiguration();
    }

    private void GenerateNewConfiguration()
    {
        int sentenceIndex = Random.Range(0, morseCodeText.Count);
        selectedSentence = morseCodeText[sentenceIndex];

        string morseCode = translateLettersToMorseCode(selectedSentence);
        DisplayMorseCodeClientRpc(morseCode);
    }

    [ServerRpc(RequireOwnership = false)]
    public void SubmitMorseCodeServerRpc(string inputText)
    {
        if (!inputText.ToLower().Equals(selectedSentence.ToLower()))
        {
            Debug.Log("Incorrect Morse Code input. Expected: " + selectedSentence + " | Received: " + inputText);
            HandleFailureClientRpc();
            GenerateNewConfiguration();
            return;
        }

        HandleSuccessClientRpc();
    }
    
    [ClientRpc]
    private void DisplayMorseCodeClientRpc(string morseCode)
    {
        morseCodeSee.DisplayMorseCode(morseCode);
    }
    
    [ClientRpc]
    private void HandleFailureClientRpc()
    {
        morseCodeSee.StopDisplayingMorseCode(false);
    }
    
    [ClientRpc]
    private void HandleSuccessClientRpc()
    {
        onSuccess.Invoke();
        morseCodeSee.StopDisplayingMorseCode(true);
    }

    public void successPlaceholder()
    {
        Debug.Log("Successfully beat the Morse Code puzzle! This is a placeholder for the success event.");
    }

    private string translateMorseCodeToLetters(string morseCode)
    {
        if (string.IsNullOrWhiteSpace(morseCode)) return "";
        string normalized = morseCode.Trim();

        var wordParts = normalized.Split(new string[] { " / ", "/", "   " }, System.StringSplitOptions.None);
        var resultWords = new System.Text.StringBuilder();
        bool firstWord = true;

        foreach (var w in wordParts)
        {
            if (string.IsNullOrWhiteSpace(w)) continue;
            if (!firstWord) resultWords.Append(' ');
            firstWord = false;
            var letters = w.Split(new char[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
            foreach (var l in letters)
            {
                if (_morseToChar.TryGetValue(l, out var ch)) resultWords.Append(ch);
                else resultWords.Append('?');
            }
        }

        return resultWords.ToString();
    }

    private string translateLettersToMorseCode(string sentence)
    {
        if (string.IsNullOrWhiteSpace(sentence)) return "";
        var words = sentence.Trim().ToUpperInvariant().Split(new char[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
        var morseWords = new List<string>();
        foreach (var w in words)
        {
            var parts = new List<string>();
            foreach (var ch in w)
            {
                if (_charToMorse.TryGetValue(ch, out var morse)) parts.Add(morse);
                else parts.Add("?");
            }
            morseWords.Add(string.Join(" ", parts));
        }

        return string.Join(" / ", morseWords);
    }

    private static readonly Dictionary<char, string> _charToMorse = new Dictionary<char, string>
    {
        {'A', ".-"}, {'B', "-..."}, {'C', "-.-."}, {'D', "-.."}, {'E', "."},
        {'F', "..-."}, {'G', "--."}, {'H', "...."}, {'I', ".."}, {'J', ".---"},
        {'K', "-.-"}, {'L', ".-.."}, {'M', "--"}, {'N', "-."}, {'O', "---"},
        {'P', ".--."}, {'Q', "--.-"}, {'R', ".-."}, {'S', "..."}, {'T', "-"},
        {'U', "..-"}, {'V', "...-"}, {'W', ".--"}, {'X', "-..-"}, {'Y', "-.--"},
        {'Z', "--.."},
        {'0', "-----"}, {'1', ".----"}, {'2', "..---"}, {'3', "...--"}, {'4', "....-"},
        {'5', "....."}, {'6', "-...."}, {'7', "--..."}, {'8', "---.."}, {'9', "----."},
        {'.', ".-.-.-"}, {',', "--..--"}, {'?', "..--.."}, {'\'', ".----."}, {'!', "-.-.--"},
        {'/', "-..-."}, {'(', "-.--."}, {')', "-.--.-"}, {'&', ".-..."}, {':', "---..."},
        {';', "-.-.-."}, {'=', "-...-"}, {'+', ".-.-."}, {'-', "-....-"}, {'_', "..--.-"},
        {'"', ".-..-."}
    };

    private static readonly Dictionary<string, char> _morseToChar = new Dictionary<string, char>
    {
        {".-", 'A'}, {"-...", 'B'}, {"-.-.", 'C'}, {"-..", 'D'}, {".", 'E'},
        {"..-.", 'F'}, {"--.", 'G'}, {"....", 'H'}, {"..", 'I'}, {".---", 'J'},
        {"-.-", 'K'}, {".-..", 'L'}, {"--", 'M'}, {"-.", 'N'}, {"---", 'O'},
        {".--.", 'P'}, {"--.-", 'Q'}, {".-.", 'R'}, {"...", 'S'}, {"-", 'T'},
        {"..-", 'U'}, {"...-", 'V'}, {".--", 'W'}, {"-..-", 'X'}, {"-.--", 'Y'},
        {"--..", 'Z'},
        {"-----", '0'}, {".----", '1'}, {"..---", '2'}, {"...--", '3'}, {"....-", '4'},
        {".....", '5'}, {"-....", '6'}, {"--...", '7'}, {"---..", '8'}, {"----.", '9'},
        {".-.-.-", '.'}, {"--..--", ','}, {"..--..", '?'}, {".----.", '\''}, {"-.-.--", '!'},
        {"-..-.", '/'}, {"-.--.", '('}, {"-.--.-", ')'}, {".-...", '&'}, {"---...", ':'},
        {"-.-.-.", ';'}, {"-...-", '='}, {".-.-.", '+'}, {"-....-", '-'}, {"..--.-", '_'},
        {".-..-.", '"'}
    };
}
