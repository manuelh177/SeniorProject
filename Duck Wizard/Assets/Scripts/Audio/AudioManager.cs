using UnityEngine;
using UnityEngine.SceneManagement;

// Manages background music across scene transitions.
[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Background Music")]
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip worldMusic;

    private AudioSource musicSource;

    private void Awake()
    {
        // Prevent duplicate AudioManagers.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Keep the AudioManager alive between scenes.
        DontDestroyOnLoad(gameObject);

        musicSource = GetComponent<AudioSource>();
        musicSource.loop = true;
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        UpdateMusic(SceneManager.GetActiveScene().name);
    }

    // Called whenever a new scene is loaded.
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateMusic(scene.name);
    }

    // Selects the appropriate music for the current scene.
    private void UpdateMusic(string sceneName)
    {
        if (Instance != this)
            return;

        AudioClip nextTrack;

        if (sceneName == "World")
        {
            nextTrack = worldMusic;
        }
        else
        {
            nextTrack = menuMusic;
        }

        // Avoid restarting music when switching between menus.
        if (musicSource.clip == nextTrack && musicSource.isPlaying)
            return;

        musicSource.Stop();
        musicSource.clip = nextTrack;

        if (nextTrack != null)
            musicSource.Play();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}