using UnityEngine;
using UnityEngine.SceneManagement;

public static class LevelLoader
{

    public static void LoadScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("LevelLoader: sceneName ");
            return;
        }

  
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopMusic();

            AudioManager.Instance.StartBGMImmediateForSceneName(sceneName);
        }

        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError($"LevelLoader: 场景 '{sceneName}' 未加入 Build Settings 或不存在。");
        }
    }

    // load Build Index 
    public static void LoadIndex(int buildIndex)
    {
        int count = SceneManager.sceneCountInBuildSettings;
        if (buildIndex >= 0 && buildIndex < count)
        {
            if (AudioManager.Instance != null)
            {
                
                AudioManager.Instance.StopMusic();
               
                string path = SceneUtility.GetScenePathByBuildIndex(buildIndex);
                AudioManager.Instance.StartBGMImmediateForPath(path);
            }
            Time.timeScale = 1f;
            SceneManager.LoadScene(buildIndex);
        }
        else
        {
            Debug.LogError($"LevelLoader: index {buildIndex} out of range, current BuildSettings has {count} scenes.");
        }
    }


    public static void Reload()
    {
        var active = SceneManager.GetActiveScene();
        if (active.IsValid())
        {
            if (AudioManager.Instance != null)
            {
                
                AudioManager.Instance.StopMusic();
            }
            Time.timeScale = 1f;
            SceneManager.LoadScene(active.name);
        }
        else
        {
            Debug.LogError("LevelLoader: The active scene is invalid, cannot reload.");
        }
    }
}