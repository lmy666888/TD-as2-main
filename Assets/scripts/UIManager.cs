using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Game Over Panels")]
    public GameObject victoryPanel;   // Assign in Inspector
    public GameObject defeatPanel;    // Assign in Inspector

    [Header("Optional Panels")]
    public GameObject pausePanel;     // Optional: pause menu

    [Header("Same Canvas Runtime Groups")]
   
    public GameObject[] groupsToHideOnGameOver;
    public bool pauseOnGameOver = true;

    // Record already bound buttons to avoid multiple binding
    private System.Collections.Generic.HashSet<int> _boundButtons = new System.Collections.Generic.HashSet<int>();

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

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AutoBindPanels();
    }

    public void ShowGameOver(bool victory)
    {
        
        SetRuntimeGroupsActive(false);

        if (pauseOnGameOver) Time.timeScale = 0f;

        if (victory)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SwitchToGameOverMusic(true);
            }
            if (victoryPanel != null)
            {
                ShowPanelTop(victoryPanel);
            }
            else
            {
                Debug.Log("[UIManager] Victory panel not assigned.");
            }

            if (defeatPanel != null) defeatPanel.SetActive(false);
        }
        else
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SwitchToGameOverMusic(false);
            }
            if (defeatPanel != null)
            {
                ShowPanelTop(defeatPanel);
            }
            else
            {
                Debug.Log("[UIManager] Defeat panel not assigned.");
            }

            if (victoryPanel != null) victoryPanel.SetActive(false);
        }
    }

    public void TogglePause(bool show)
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(show);
        }
    }

    private void ShowPanelTop(GameObject panel)
    {
        panel.SetActive(true);
        panel.transform.SetAsLastSibling();

        var rootCanvas = panel.GetComponentInParent<Canvas>();
        if (rootCanvas != null)
        {

            rootCanvas.sortingOrder = Mathf.Max(rootCanvas.sortingOrder, 1000);
        }

        var cg = panel.GetComponent<CanvasGroup>();
        if (cg != null)
        {
            cg.alpha = 1f;
            cg.interactable = true;
            cg.blocksRaycasts = true;
        }
    }

    private void SetRuntimeGroupsActive(bool active)
    {
        if (groupsToHideOnGameOver == null) return;
        for (int i = 0; i < groupsToHideOnGameOver.Length; i++)
        {
            var go = groupsToHideOnGameOver[i];
            if (go == null) continue;
            go.SetActive(active);
        }
    }

    private void AutoBindPanels()
    {
 
        var canvases = FindObjectsOfType<Canvas>();
        foreach (var cv in canvases)
        {
            if (victoryPanel == null)
            {
                var vp = FindChildByNameContains(cv.transform, new string[] { "victory", });
                if (vp != null)
                {
                    victoryPanel = vp.gameObject;
                    BindGameOverButtons(victoryPanel);
                }
            }
            if (defeatPanel == null)
            {
                var dp = FindChildByNameContains(cv.transform, new string[] { "defeat" });
                if (dp != null)
                {
                    defeatPanel = dp.gameObject;
                    BindGameOverButtons(defeatPanel);
                }
            }
        }
    }

    private Transform FindChildByNameContains(Transform root, string[] keywords)
    {
        if (root == null || keywords == null || keywords.Length == 0) return null;
        var all = root.GetComponentsInChildren<Transform>(true);
        foreach (var t in all)
        {
            var name = t.name.ToLowerInvariant();
            for (int i = 0; i < keywords.Length; i++)
            {
                if (name.Contains(keywords[i].ToLowerInvariant()))
                {
                    return t;
                }
            }
        }
        return null;
    }

    private void BindGameOverButtons(GameObject panel)
    {
        if (panel == null) return;

        var buttons = panel.GetComponentsInChildren<Button>(true);
        foreach (var btn in buttons)
        {
            if (btn == null) continue;

            int id = btn.GetInstanceID();
            if (_boundButtons.Contains(id)) continue; 

            string n = btn.gameObject.name.ToLowerInvariant();
            bool bound = false;

            if (n.Contains("restart") )
            {
                btn.onClick.AddListener(OnClickRestart);
                bound = true;
                Debug.Log($"[UIManager] The button has been automatically activated. '{btn.name}' bound Restart event。");
            }
         
            else if ( n.Contains("level"))
            {
                btn.onClick.AddListener(OnClickLevelSelect);
                bound = true;
                Debug.Log($"[UIManager] The button has been automatically activated. '{btn.name}' bound LevelSelect event。");
            }
            
            else if (n.Contains("menu") ) 
            {
                btn.onClick.AddListener(OnClickMainMenu);
                bound = true;
                Debug.Log($"[UIManager] The button has been automatically activated. '{btn.name}' bound MainMenu event。");
            }

            if (bound)
            {
                _boundButtons.Add(id);
            }
        }
    }


    public void CloseGameOver()
    {
        if (victoryPanel != null) victoryPanel.SetActive(false);
        if (defeatPanel != null) defeatPanel.SetActive(false);
        SetRuntimeGroupsActive(true);
        if (pauseOnGameOver) Time.timeScale = 1f;
    }

    // -Menu button event (bound to the buttons on the win/lose panel)
    public void OnClickRestart()
    {
        if (AudioManager.Instance != null)
        {
            // When clicking the buttons on the win/lose panel, stop all playing sounds immediately
            AudioManager.Instance.StopAllAudio();
        }
        CloseGameOver();
        LevelLoader.Reload();
    }

    public void OnClickLevelSelect()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopAllAudio();
        }
        CloseGameOver();
        if (Application.CanStreamedLevelBeLoaded("LevelSelect"))
        {
            LevelLoader.LoadScene("LevelSelect");
        }
        else
        {
            Debug.LogWarning("UIManager: The LevelSelect scene was not found. Please add it to the Build Settings.");
        }
    }

    public void OnClickMainMenu()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopAllAudio();
        }
        CloseGameOver();
        if (Application.CanStreamedLevelBeLoaded("MainMenu"))
        {
            LevelLoader.LoadScene("MainMenu");
        }
        else
        {
            Debug.LogWarning("UIManager: The MainMenu scene was not found. Please add it to the Build Settings.");
        }
    }
}