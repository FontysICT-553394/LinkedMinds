using UnityEngine;
using UnityEngine.EventSystems;

public class CodePanelButton : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private CodePanelInput codePanelInput;
    
    [SerializeField] private string digit;
    [SerializeField] private bool isClearButton = false;
    [SerializeField] private bool isSubmitButton = false;

    public void OnPointerClick(PointerEventData eventData)
    {
        if(isClearButton)
            codePanelInput.ClearInput();
        else if(isSubmitButton)
            codePanelInput.SubmitCode();
        else
            codePanelInput.AppendDigit(digit);
    }
}
