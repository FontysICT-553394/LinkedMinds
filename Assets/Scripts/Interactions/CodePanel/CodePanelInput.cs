using UnityEngine;

public class CodePanelInput : MonoBehaviour
{
    [SerializeField] private CodePanelManager codePanelManager;
    private string inputtedCode = "";
    
    public void SubmitCode()
    {
        if (codePanelManager != null)
            codePanelManager.VerifyCode(inputtedCode);
        
        ClearInput();
    }
    
    public void AppendDigit(string digit) => inputtedCode += digit;
    public void ClearInput() => inputtedCode = "";
}
