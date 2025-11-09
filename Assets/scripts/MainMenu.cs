using UnityEngine;

public class MainMenu : MonoBehaviour
{
    private void Awake()
    {
       
        if (AudioManager.Instance == null)
        {
            var go = new GameObject("AudioManager");
            go.AddComponent<AudioManager>();
        }
        else
        {
            AudioManager.Instance.BindClicksNow();
        }
    }

    // Bind the click sound effect to the buttons on the main menu scene.
    
    public void StartGame()
    {
   
        if (Application.CanStreamedLevelBeLoaded("LevelSelect"))
        {
            LevelLoader.LoadScene("LevelSelect");
        }
        else if (Application.CanStreamedLevelBeLoaded("2-Gamescene"))
        {
            LevelLoader.LoadScene("2-Gamescene");
        }
        else
        {
            Debug.LogWarning("MainMenu: Neither LevelSelect nor 2-Gamescene found in Build Settings. Please add them.");
        }
    }


    
    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}