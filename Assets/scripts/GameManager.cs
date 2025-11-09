using UnityEngine;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }


    [Header("Wave State (optional)")]
    public int totalWaves = 0;
    public int clearedWaves = 0;
    public bool allWavesCleared = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void OnAllWavesCleared()
    {
        allWavesCleared = true;
        
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowGameOver(true);
            // Unlock the next level after victory (local save)
            Progress.UnlockNext();
        }
        else
        {
            Debug.Log("[GameManager] All waves cleared. Victory UIManager not found; logging only.");
            // Even without the UIManager, the unlocking logic is still executed.
            Progress.UnlockNext();
        }
    }

   
    public void OnDefeat()
    {
        allWavesCleared = false;
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowGameOver(false);
        }
        else
        {
            Debug.LogWarning("[GameManager] Defeat triggered but UIManager not found.");
        }
    }
}