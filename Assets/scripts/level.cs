using UnityEngine;

public class level : MonoBehaviour
{
 
    public void LoadLevelByName(string sceneName)
    {
        LevelLoader.LoadScene(sceneName);
    }

  
    public void LoadLevelByIndex(int index)
    {
        LevelLoader.LoadIndex(index);
    }

 
    public void BackToMainMenu()
    {
        if (Application.CanStreamedLevelBeLoaded("MainMenu"))
        {
            LevelLoader.LoadScene("MainMenu");
        }
        else
        {
            Debug.LogWarning("The MainMenu scene was not found. Please confirm that it has been included in the Build Settings.");
        }
    }
}