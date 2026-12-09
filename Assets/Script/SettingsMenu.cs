using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

public class SettingsMenu : MonoBehaviour
{
    [Header("Mode Settings")]
    [Tooltip("ติ๊กถูกเฉพาะตอนนำไปใช้เป็น Pause Menu ในฉากด่าน (Stage)")]
    [SerializeField] private bool isPauseMenuInStage = false;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private string titleSceneName = "Title Scene";

    [Header("Audio Sliders & Texts")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private TMP_Text masterVolumeText;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private TMP_Text musicVolumeText;
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private TMP_Text sfxVolumeText;

    [Header("Display & Gameplay Texts")]
    [SerializeField] private TMP_Text resolutionText;
    [SerializeField] private TMP_Text windowModeText;
    [SerializeField] private TMP_Text languageText;

    private readonly Vector2Int[] resolutions = new Vector2Int[]
    {
        new Vector2Int(1280, 720),
        new Vector2Int(1600, 900),
        new Vector2Int(1920, 1080)
    };

    private int currentResIndex = 2; // ค่าเริ่มต้น 1920 x 1080
    private bool isFullscreen = true;
    private int currentLangIndex = 0; // 0 = ENGLISH, 1 = THAI

    private void Start()
    {
        LoadSavedSettings();

        if (isPauseMenuInStage && settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }

    private void Update()
    {
        // กดปุ่ม ESC เพื่อเปิดหน้าต่าง Settings และกดอีกครั้งเพื่อพับปิดกลับไป
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePauseMenu();
        }
    }

    private void LoadSavedSettings()
    {
        float masterVol = PlayerPrefs.GetFloat("MasterVolume", 1f);
        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float sfxVol = PlayerPrefs.GetFloat("SFXVolume", 1f);

        currentResIndex = PlayerPrefs.GetInt("ResolutionIndex", 2);
        isFullscreen = PlayerPrefs.GetInt("IsFullscreen", 1) == 1;
        currentLangIndex = PlayerPrefs.GetInt("LanguageIndex", 0);

        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.value = masterVol;
            masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
        }
        SetMasterVolume(masterVol);

        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.value = musicVol;
            musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        }
        SetMusicVolume(musicVol);

        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.value = sfxVol;
            sfxVolumeSlider.onValueChanged.AddListener(SetSFXVolume);
        }
        SetSFXVolume(sfxVol);

        UpdateAllLabels();
        Screen.SetResolution(resolutions[currentResIndex].x, resolutions[currentResIndex].y, isFullscreen);
    }

    // --- คุมระดับเสียง 3 หลอด ---
    public void SetMasterVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat("MasterVolume", volume);
        if (masterVolumeText != null) masterVolumeText.text = Mathf.RoundToInt(volume * 100f) + "%";
    }

    public void SetMusicVolume(float volume)
    {
        PlayerPrefs.SetFloat("MusicVolume", volume);
        if (musicVolumeText != null) musicVolumeText.text = Mathf.RoundToInt(volume * 100f) + "%";
    }

    public void SetSFXVolume(float volume)
    {
        PlayerPrefs.SetFloat("SFXVolume", volume);
        if (sfxVolumeText != null) sfxVolumeText.text = Mathf.RoundToInt(volume * 100f) + "%";
    }

    // --- ปุ่ม < > ของ RESOLUTION ---
    public void PreviousResolution()
    {
        currentResIndex = (currentResIndex - 1 + resolutions.Length) % resolutions.Length;
        UpdateAllLabels();
    }

    public void NextResolution()
    {
        currentResIndex = (currentResIndex + 1) % resolutions.Length;
        UpdateAllLabels();
    }

    // --- ปุ่ม < > ของ WINDOW MODE ---
    public void ToggleWindowMode()
    {
        isFullscreen = !isFullscreen;
        UpdateAllLabels();
    }

    // --- ปุ่ม < > ของ LANGUAGE ---
    public void ToggleLanguage()
    {
        currentLangIndex = (currentLangIndex == 0) ? 1 : 0;
        UpdateAllLabels();
    }

    private void UpdateAllLabels()
    {
        if (resolutionText != null)
        {
            Vector2Int res = resolutions[currentResIndex];
            resolutionText.text = res.x + " x " + res.y;
        }

        if (windowModeText != null)
        {
            windowModeText.text = isFullscreen ? "FULLSCREEN" : "WINDOWED";
        }

        if (languageText != null)
        {
            languageText.text = (currentLangIndex == 0) ? "ENGLISH" : "THAI";
        }
    }

    // --- ปุ่ม APPLY ---
    public void ApplySettings()
    {
        Vector2Int res = resolutions[currentResIndex];
        Screen.SetResolution(res.x, res.y, isFullscreen);

        PlayerPrefs.SetInt("ResolutionIndex", currentResIndex);
        PlayerPrefs.SetInt("IsFullscreen", isFullscreen ? 1 : 0);
        PlayerPrefs.SetInt("LanguageIndex", currentLangIndex);
        PlayerPrefs.Save();
    }

    // --- กด ESC หรือปุ่มเปิด/ปิดหน้าต่าง Settings ---
    public void TogglePauseMenu()
    {
        if (settingsPanel == null) return;

        bool nextState = !settingsPanel.activeSelf;
        settingsPanel.SetActive(nextState);

        if (isPauseMenuInStage)
        {
            Time.timeScale = nextState ? 0f : 1f;
        }
    }

    public void ClosePauseMenu()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
            if (isPauseMenuInStage)
            {
                Time.timeScale = 1f;
            }
        }
    }

    public void BackToTitle()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(titleSceneName);
    }
}