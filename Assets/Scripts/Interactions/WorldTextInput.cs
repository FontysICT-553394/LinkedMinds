using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class WorldTextInput : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private string currentText = "";
    [SerializeField] private TMP_Text displayText;
    
    public UnityEvent<string> OnTextChanged;
    public UnityEvent<string> OnTextSubmitted;

    private bool isFocused = false;
    private PlayerInput playerInput;

    public void OnPointerClick(PointerEventData eventData)
    {
        playerInput = FindObjectOfType<PlayerInput>();
        playerInput.enabled = false;
        
        isFocused = true;
        displayText.text = "";
        currentText = displayText.text;
    }

    private void Update()
    {
        if (!isFocused) return;

        // Check for submission
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            playerInput.enabled = true;
            isFocused = false;
            
            OnTextSubmitted?.Invoke(currentText);
            // Optional: clear the text after submitting
            // currentText = ""; 
            return;
        }

        // Process typed characters
        foreach (char c in Input.inputString)
        {
            if (c == '\b') // Backspace
            {
                if (currentText.Length > 0)
                {
                    currentText = currentText.Substring(0, currentText.Length - 1);
                    SetText(currentText);
                }
            }
            else if (c == '\n' || c == '\r')
            {
                // Ignored, handled by GetKeyDown above
            }
            else
            {
                currentText += c;
                SetText(currentText);
            }
        }
    }
    
    private void SetText(string newText)
    {
        currentText = newText;
        
        displayText.text = currentText;
        OnTextChanged?.Invoke(currentText);
    }
}