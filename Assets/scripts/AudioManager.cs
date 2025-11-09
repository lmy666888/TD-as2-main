using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;  
    [SerializeField] private AudioSource sfxSource;    

    [Header("BGM Clips (Three maps)")]
    public AudioClip gameMusic1;
    public AudioClip gameMusic2;
    public AudioClip gameMusic3;


    [Header("SFX Clips")]
    public AudioClip clickClip;    
    public AudioClip shootClip;    
    public AudioClip victoryClip;   
    public AudioClip defeatClip;    

    [System.Serializable]
    public class SceneMusic
    {
        public string sceneName;
        public AudioClip music;
    }
    [Header("bgm")]
    public SceneMusic[] sceneMusicMappings;

    private HashSet<int> _clickBoundButtons = new HashSet<int>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
            musicSource.volume = 0.6f;
            musicSource.mute = false;
        }
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
            sfxSource.volume = 0.9f;
        }


        TryAutoLoadClips();
        EnsureAudioListener();
        BindGlobalClickToButtonsInScene();
      
        try
        {
            var active = SceneManager.GetActiveScene();
            if (active.IsValid())
            {
                PlayBGMForScene(active);
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning($"AudioManager: Awake 中尝试播放当前场景 BGM 失败: {ex.Message}");
        }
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
        TryAutoLoadClips();
        EnsureAudioListener();

        StopVictoryOrDefeatIfPlaying();
        PlayBGMForScene(scene);
        BindGlobalClickToButtonsInScene();
    }

    public void StartBGMImmediateForPath(string scenePath)
    {
        if (string.IsNullOrEmpty(scenePath)) return;
     
        if (!IsMapSceneByPath(scenePath)) return;
        AudioClip clip = GetMusicForSceneByPath(scenePath);
        if (clip == null)
        {
            
            string nameGuess = System.IO.Path.GetFileNameWithoutExtension(scenePath);
            clip = GetMusicForScene(nameGuess);
        }
        if (clip != null)
        {
            musicSource.loop = true;
            musicSource.clip = clip;
            musicSource.Play();
           
        }
    }

    public void StartBGMImmediateForSceneName(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return;
        if (!IsMapScene(sceneName)) return;
        AudioClip clip = GetMusicForScene(sceneName);
        if (clip != null)
        {
            musicSource.loop = true;
            musicSource.clip = clip;
            musicSource.Play();
           
        }
    }

    public void PlayBGMForScene(Scene scene)
    {
        string sceneName = scene.name;
        string scenePath = scene.path;

        bool isMap = IsMapSceneByPath(scenePath) || IsMapScene(sceneName);
        if (!isMap)
        {
            StopMusic();
            return;
        }

        AudioClip clip = GetMusicForSceneByPath(scenePath);
        if (clip == null)
        {
            clip = GetMusicForScene(sceneName);
        }

        if (clip != null)
        {
            musicSource.loop = true;
            if (musicSource.clip != clip || !musicSource.isPlaying)
            {
                musicSource.clip = clip;
                musicSource.Play();
               
            }
        }
        else
        {
            StopMusic();
           
        }
    }

    private AudioClip GetMusicForScene(string sceneName)
    {
        if (sceneMusicMappings != null)
        {
            for (int i = 0; i < sceneMusicMappings.Length; i++)
            {
                var m = sceneMusicMappings[i];
                if (m != null && m.sceneName == sceneName)
                {
                    return m.music;
                }
            }
        }

        if (!string.IsNullOrEmpty(sceneName))
        {
            string n = sceneName.ToLowerInvariant();

            if ( n == "2-gamescene" || n.Contains("2-gamescene"))
            {
                if (gameMusic1 != null) return gameMusic1;
            }
 
            if ( n == "3-" || n.StartsWith("3-"))
            {
                if (gameMusic2 != null) return gameMusic2;
            }

            if ( n == "4-" || n.StartsWith("4-") || n == "4-dessert" || n.Contains("4-dessert"))
            {
                if (gameMusic3 != null) return gameMusic3;
            }
 
            if (sceneName.Contains("2") && gameMusic1 != null) return gameMusic1;
            if (sceneName.Contains("3") && gameMusic2 != null) return gameMusic2;
            if ((sceneName.Contains("4") || sceneName.Contains("5")) && gameMusic3 != null) return gameMusic3;
        }
        return null;
    }

    private AudioClip GetMusicForSceneByPath(string scenePath)
    {
        if (string.IsNullOrEmpty(scenePath)) return null;
        string p = scenePath.Replace("\\", "/").ToLowerInvariant();

        if (p.Contains("/scenes/2-gamescene/"))
        {
            return gameMusic1;
        }
        if (p.Contains("/scenes/3-/") || p.Contains("/pre/3-foest/"))
        {
            return gameMusic2;
        }
        if (p.Contains("/scenes/4-/") || p.Contains("/pre/4-dessert/"))
        {
            return gameMusic3;
        }
 
        if (p.Contains("/scenes/5-/") || p.Contains("/pre/5-city/"))
        {
            return gameMusic3;
        }
        return null;
    }

    private bool IsMapScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return false;
        string n = sceneName.ToLowerInvariant();
    
        if (n.Contains("mainmenu") || n.Contains("levelselect") || n.Contains("menu")) return false;
        
        if (n == "2-gamescene" || n.StartsWith("2-") || n.StartsWith("3-") || n.StartsWith("4-") || n.StartsWith("5-") || n.Contains("map1") || n.Contains("map2") || n.Contains("map3")) return true;
        return false;
    }

    private bool IsMapSceneByPath(string scenePath)
    {
        if (string.IsNullOrEmpty(scenePath)) return false;
        string p = scenePath.Replace("\\", "/").ToLowerInvariant();
     
        if (p.Contains("/scenes/2-gamescene/") || p.Contains("/scenes/3-/") || p.Contains("/scenes/4-/") || p.Contains("/scenes/5-/") || p.Contains("/pre/2-star/") || p.Contains("/pre/3-foest/") || p.Contains("/pre/4-dessert/") || p.Contains("/pre/5-city/"))
        {
            return true;
        }
        return false;
    }

    public void StopMusic()
    {
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Stop();
        }
    }

  
    private void StopVictoryOrDefeatIfPlaying()
    {
        if (musicSource == null) return;
        if (!musicSource.isPlaying) return;
        var c = musicSource.clip;
        if (c == null) return;
        if (c == victoryClip || c == defeatClip)
        {
            musicSource.Stop();
        }
    }

    public void StopAllAudio()
    {
       
        StopMusic();
        if (sfxSource != null && sfxSource.isPlaying)
        {
            sfxSource.Stop();
        }

      
        var sources = GameObject.FindObjectsOfType<AudioSource>();
        if (sources != null)
        {
            for (int i = 0; i < sources.Length; i++)
            {
                var src = sources[i];
                if (src == null) continue;
                if (!src.isPlaying) continue;
                src.Stop();
            }
        }
    }

    public void SwitchToGameOverMusic(bool victory)
    {
       
        StopMusic();
      
        if (victory)
        {
            PlayVictory();
        }
        else
        {
            PlayDefeat();
        }
    }

    public void PlayClick()
    {
        EnsureClickClip();
        if (clickClip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clickClip);
        }
        else
        {
            Debug.LogWarning("AudioManager: clickClip error.");
        }
    }

    public void PlayShoot()
    {
        if (shootClip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(shootClip);
        }
        else
        {
            Debug.LogWarning("AudioManager: shootClip error.");
        }
    }

    public void PlayVictory()
    {
        if (victoryClip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(victoryClip);
        }
        else
        {
            Debug.LogWarning("AudioManager: victoryClip error.");
        }
    }

    public void PlayDefeat()
    {
        if (defeatClip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(defeatClip);
        }
        else
        {
            Debug.LogWarning("AudioManager: defeatClip error.");
        }
    }

    private void BindGlobalClickToButtonsInScene()
    {
        var buttons = GameObject.FindObjectsOfType<Button>(true);
        int newlyBound = 0;
        for (int i = 0; i < buttons.Length; i++)
        {
            var btn = buttons[i];
            if (btn == null) continue;
            int id = btn.GetInstanceID();
            if (_clickBoundButtons.Contains(id)) continue;
            btn.onClick.AddListener(PlayClick);
            _clickBoundButtons.Add(id);
            newlyBound++;
        }
       
    }

    public void BindClicksNow()
    {
        BindGlobalClickToButtonsInScene();
    }

    private void EnsureAudioListener()
    {
        var listeners = FindObjectsOfType<AudioListener>();
        if (listeners == null || listeners.Length == 0)
        {
            var cam = Camera.main;
            if (cam != null)
            {
                cam.gameObject.AddComponent<AudioListener>();
               
            }
            else
            {
                gameObject.AddComponent<AudioListener>();
                
            }
        }
    }

    private void TryAutoLoadClips()
    {
        bool needAny = clickClip == null || shootClip == null || victoryClip == null || defeatClip == null || gameMusic1 == null || gameMusic2 == null || gameMusic3 == null ;
        if (!needAny) return;

        var clips = Resources.FindObjectsOfTypeAll<AudioClip>();
        if (clips == null || clips.Length == 0) return;

        foreach (var c in clips)
        {
            if (c == null) continue;
            var name = c.name.ToLowerInvariant();
            if (clickClip == null && name.Contains("click")) clickClip = c;
            else if (shootClip == null && name.Contains("shoot")) shootClip = c;
            else if (victoryClip == null && name.Contains("victory")) victoryClip = c;
            else if (defeatClip == null && name.Contains("defeat")) defeatClip = c;
            else if (gameMusic1 == null && (name.Contains("gamemusic1") || name.Contains("music1") || name.Contains("bgm1"))) gameMusic1 = c;
            else if (gameMusic2 == null && (name.Contains("gamemusic2") || name.Contains("music2") || name.Contains("bgm2"))) gameMusic2 = c;
            else if (gameMusic3 == null && (name.Contains("gamemusic3") || name.Contains("music3") || name.Contains("bgm3"))) gameMusic3 = c;
            
        }
        Debug.Log("AudioManager: An attempt has been made to automatically match and bind the audio clips (based on name matching).");
    }

    private AudioClip _generatedClickFallback;
    private void EnsureClickClip()
    {
        if (clickClip != null) return;
        if (_generatedClickFallback == null)
        {
            _generatedClickFallback = GenerateBeepClip(880f, 0.08f, 0.45f);
        }
        clickClip = _generatedClickFallback;
    }

    private AudioClip GenerateBeepClip(float frequency, float duration, float volume)
    {
        int sampleRate = 44100;
        int sampleCount = Mathf.Max(1, (int)(duration * sampleRate));
        float[] data = new float[sampleCount];
        float twoPiF = 2f * Mathf.PI * frequency;
        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)sampleRate;
           
            float env = Mathf.Clamp01(1f - (i / (float)sampleCount));
            data[i] = Mathf.Sin(twoPiF * t) * volume * env;
        }
        var clip = AudioClip.Create("ui_click_beep", sampleCount, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}