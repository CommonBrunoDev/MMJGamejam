using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    public void ResumeButtonClick()
    {
        
    }
    public void OptionButtonClick()
    {
        
    }
    public void SaveButtonClick()
    {
        GameManager.Instance.SaveGame();
    }
    public void QuitButtonClick()
    {
        Application.Quit();
    }
}
