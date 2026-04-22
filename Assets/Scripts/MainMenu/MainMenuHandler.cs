using UnityEngine;

public class MainMenuHandler : MonoBehaviour
{
    [SerializeField] private GameObject playMenu;
    [SerializeField] private GameObject joinMenu;
    [SerializeField] private GameObject settingsMenu;

    public void EnablePlayUI()
    {
        playMenu.SetActive(true);
        joinMenu.SetActive(false);
        settingsMenu.SetActive(false);
    }

    public void EnableJoinMenu()
    {
        joinMenu.SetActive(true);
        playMenu.SetActive(false);
        settingsMenu.SetActive(false);
    }

    public void EnableSettingsMenu()
    {
        settingsMenu.SetActive(true);
        playMenu.SetActive(false);
        joinMenu.SetActive(false);
    }
    
    public void QuitGame()
    {
        Application.Quit();
    }
}
