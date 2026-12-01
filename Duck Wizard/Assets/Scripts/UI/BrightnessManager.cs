using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BrightnessManager : MonoBehaviour
{
    public static BrightnessManager instance;
    public static float savedBrightness = 1f;

    public Slider brightnessSlider;
    public Image brightnessOverlay;
    public string sliderName = "Brightness"; 

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        Canvas overlayCanvas = GetComponentInChildren<Canvas>();
        if (overlayCanvas != null)
        {
            overlayCanvas.sortingOrder = 999;
        }


        savedBrightness = PlayerPrefs.GetFloat("Brightness", 1f);
        UpdateBrightness(savedBrightness);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FindSlider();
    }

    void FindSlider()
    {
        if (brightnessSlider != null)
        {
            brightnessSlider.onValueChanged.RemoveListener(UpdateBrightness);
        }

        brightnessSlider = null;

        Slider[] sliders = FindObjectsByType<Slider>(FindObjectsInactive.Include);
        foreach (Slider s in sliders)
        {
            if (s.name == sliderName)
            {
                brightnessSlider = s;
                break;
            }
        }

        if (brightnessSlider != null)
        {
            brightnessSlider.SetValueWithoutNotify(savedBrightness); 
            brightnessSlider.onValueChanged.AddListener(UpdateBrightness);
        }
    }

    void UpdateBrightness(float value)
    {
        savedBrightness = value;
        PlayerPrefs.SetFloat("Brightness", value);

        if (brightnessOverlay != null)
        {
            Color overlayColor = brightnessOverlay.color;
            overlayColor.a = 0.8f * (1f - value);
            brightnessOverlay.color = overlayColor;
        }
    }

    void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }
}