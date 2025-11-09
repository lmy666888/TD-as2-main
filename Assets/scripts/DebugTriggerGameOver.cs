using UnityEngine;


public class DebugTriggerGameOver : MonoBehaviour
{
    public KeyCode winKey = KeyCode.F1;
    public KeyCode loseKey = KeyCode.F2;

    private void Update()
    {
        if (Input.GetKeyDown(winKey))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnAllWavesCleared();
            }
            else if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowGameOver(true);
            }
            else
            {
                Debug.Log("[DebugTriggerGameOver] Victory triggered; no UI available.");
            }
        }

        if (Input.GetKeyDown(loseKey))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnDefeat();
            }
            else if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowGameOver(false);
            }
            else
            {
                Debug.Log("[DebugTriggerGameOver] Defeat triggered; no UI available.");
            }
        }
    }
}