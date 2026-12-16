using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance;

    [Header("Game Settings")]
    //Mouse sensitivity
    [SerializeField] private float mouseSensitivity = 5f;
    private const string MouseSensitivityKey = "MouseSensitivity";
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private TMP_Text sensitivityText;

    //Bobbing
    [SerializeField] private Toggle bobbingToggle;
    private const string BobbingKey = "Bobbing";
    private Bobbing bobbing;

    //Hand Swaying
    [SerializeField] private Toggle handSwayToggle;
    private const string HandSwayKey = "HandSway";
    private HandSway handsway;

    [Header("Video Settings")]
    [SerializeField] private Toggle fullscreenToggle;
    private const string FullscreenKey = "Fullscreen";
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    private const string ResolutionWidthKey = "ResolutionWidth";
    private const string ResolutionHeightKey = "ResolutionHeight";
    Resolution[] allResolutions;

    [Header("Audio Settings")]
    [SerializeField] private AudioMixer audioMixer;

    //Master volume
    [SerializeField] private float masterVolume = 1f;
    private const string MasterVolumeKey = "MasterVolume";
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private TMP_Text masterVolumeText;

    //Music volume
    [SerializeField] private float musicVolume = 1f;
    private const string MusicVolumeKey = "MusicVolume";
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private TMP_Text musicVolumeText;

    //SFX volume
    [SerializeField] private float sfxVolume = 1f;
    private const string SFXVolumeKey = "SFXVolume";
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private TMP_Text sfxVolumeText;

    [Header("Settings Menu")]
    public GameObject settingsMenu;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button settingsBackButton;
    [SerializeField] private GameObject keybindingOverlay;
    [SerializeField] private GameObject duplicatePrompt;
    [SerializeField] private GameObject defaultPrompt;
    [SerializeField] private Button cancelDefaultButton;
    public bool isSecondarySelected;

    private SetsUIElementToSelectOnInteraction pauseMenuSetUI;
    

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        settingsButton.onClick.AddListener(OpenSettingsMenu);
        settingsBackButton.onClick.AddListener(CloseSettingsMenu);
        cancelDefaultButton.onClick.AddListener(CancelDefault);

        bobbing = FindAnyObjectByType<Bobbing>();
        handsway = FindAnyObjectByType<HandSway>();

        InitializeBobbingSetting();
        InitializeHandSwaySetting();
        InitializeMouseSensitivitySettings();
        InitializeVideoSettings();
        InitializeAudioSettings();
        
        isSecondarySelected = false;

        if(PauseManager.instance != null)
            pauseMenuSetUI = PauseManager.instance.pauseMenu.GetComponent<SetsUIElementToSelectOnInteraction>();

    }

    private void Update()
    {
        if (UserInput.instance == null) return;

        if (UserInput.instance.EscapeInput && !isSecondarySelected)
        {
            if (keybindingOverlay.activeInHierarchy || duplicatePrompt.activeInHierarchy) return;

            if (defaultPrompt.activeInHierarchy)
            {
                CancelDefault();
                return;
            }

            if (settingsMenu.activeInHierarchy)
            {
                CloseSettingsMenu();
            }
        }
    }

    #region Sensitivity
    private void InitializeMouseSensitivitySettings()
    {
        sensitivitySlider.minValue = 1f;
        sensitivitySlider.maxValue = 10f;

        float sensitivityPref = PlayerPrefs.GetFloat(MouseSensitivityKey, mouseSensitivity);

        sensitivitySlider.value = sensitivityPref;

        //Apply to settings
        SetMouseSensitivity(sensitivityPref);
        UpdateSensitivityText(sensitivityPref);

        sensitivitySlider.onValueChanged.AddListener(SetMouseSensitivity);
    }

    private void SetMouseSensitivity(float value)
    {
        mouseSensitivity = value;
        PlayerPrefs.SetFloat(MouseSensitivityKey, value);
        UpdateSensitivityText(value);
    }

    private void UpdateSensitivityText(float value)
    {
        sensitivityText.text = $"{value:F1}";
    }

    public float GetMouseSensitivity()
    {
        return mouseSensitivity;
    }
    #endregion

    #region Bobbing
    private void InitializeBobbingSetting()
    {
        bool isBobbing = PlayerPrefs.GetInt(BobbingKey, 1) == 1;

        bobbingToggle.SetIsOnWithoutNotify(isBobbing);
        BobbingToggle(isBobbing);

        bobbingToggle.onValueChanged.AddListener(BobbingToggle);
    }

    public void BobbingToggle(bool isBobbing)
    {
        bobbing.enabled = isBobbing;

        PlayerPrefs.SetInt(BobbingKey, isBobbing ? 1 : 0);
        PlayerPrefs.Save();
    }
    #endregion

    #region Hand Sway
    private void InitializeHandSwaySetting()
    {
        bool isHandSwaying = PlayerPrefs.GetInt(HandSwayKey, 1) == 1;

        handSwayToggle.SetIsOnWithoutNotify(isHandSwaying);
        HandSwayToggle(isHandSwaying);

        handSwayToggle.onValueChanged.AddListener(HandSwayToggle);
    }

    public void HandSwayToggle(bool isHandSwaying)
    {
        handsway.enabled = isHandSwaying;

        PlayerPrefs.SetInt(HandSwayKey, isHandSwaying ? 1 : 0);
        PlayerPrefs.Save();
    }
    #endregion

    #region Video Settings

    private List<Resolution> uniqueResolutions = new List<Resolution>();

    private void InitializeVideoSettings()
    {
        // Fullscreen
        bool isFullscreen = PlayerPrefs.GetInt(FullscreenKey, 1) == 1;

        fullscreenToggle.SetIsOnWithoutNotify(isFullscreen);
        FullscreenToggle(isFullscreen);

        fullscreenToggle.onValueChanged.AddListener(FullscreenToggle);

        //Resolution
        allResolutions = Screen.resolutions;

        uniqueResolutions.Clear();
        resolutionDropdown.ClearOptions();

        List<string> resolutionOptions = new List<string>();

        int currentResolutionIndex = 0;
        int savedResolutionIndex = -1;

        int savedWidth = PlayerPrefs.GetInt(ResolutionWidthKey, Screen.width);
        int savedHeight = PlayerPrefs.GetInt(ResolutionHeightKey, Screen.height);

        for (int i = 0; i < allResolutions.Length; i++)
        {
            Resolution resolution = allResolutions[i];

            bool alreadyExists = uniqueResolutions.Exists(r => r.width == resolution.width && r.height == resolution.height);

            if (alreadyExists)
            {
                continue;
            }

            uniqueResolutions.Add(resolution);

            resolutionOptions.Add(resolution.width + " x " + resolution.height);

            int index = uniqueResolutions.Count - 1;

            if (resolution.width == Screen.width && resolution.height == Screen.height)
            {
                currentResolutionIndex = index;
            }

            if (resolution.width == savedWidth && resolution.height == savedHeight)
            {
                savedResolutionIndex = index;
            }
        }

        resolutionDropdown.AddOptions(resolutionOptions);

        int selectedResolutionIndex;

        if (savedResolutionIndex != -1)
        {
            selectedResolutionIndex = savedResolutionIndex;
        }
        else
        {
            selectedResolutionIndex = currentResolutionIndex;
        }

        resolutionDropdown.SetValueWithoutNotify(selectedResolutionIndex);
        resolutionDropdown.RefreshShownValue();

        SetResolution(selectedResolutionIndex);

        resolutionDropdown.onValueChanged.AddListener(SetResolution);
    }

    public void FullscreenToggle(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;

        PlayerPrefs.SetInt(FullscreenKey, isFullscreen ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void SetResolution(int resolutionIndex)
    {
        if (resolutionIndex < 0 ||
            resolutionIndex >= uniqueResolutions.Count)
        {
            return;
        }

        Resolution resolution = uniqueResolutions[resolutionIndex];

        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);

        PlayerPrefs.SetInt(ResolutionWidthKey, resolution.width);
        PlayerPrefs.SetInt(ResolutionHeightKey, resolution.height);

        PlayerPrefs.Save();
    }

    #endregion

    #region Audio
    private void InitializeAudioSettings()
    {
        // Load saved values
        float masterVolumePref = PlayerPrefs.GetFloat(MasterVolumeKey, masterVolume);
        float musicVolumePref = PlayerPrefs.GetFloat(MusicVolumeKey, musicVolume);
        float sfxVolumePref = PlayerPrefs.GetFloat(SFXVolumeKey, sfxVolume);

        //Update sliders
        masterVolumeSlider.value = masterVolumePref;
        musicVolumeSlider.value = musicVolumePref;
        sfxVolumeSlider.value = sfxVolumePref;

        //Apply to settings
        SetMasterVolume(masterVolumePref);
        SetMusicVolume(musicVolumePref);
        SetSFXVolume(sfxVolumePref);

        UpdateVolumeTexts();

        // Add listeners
        masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
        musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxVolumeSlider.onValueChanged.AddListener(SetSFXVolume);
    }
    private void SetMasterVolume(float value)
    {
        masterVolume = value;
        float volumeDB = value <= 0.0001f ? -80f : Mathf.Log10(value) * 20f;
        audioMixer.SetFloat("MasterVolume", volumeDB);
        
        masterVolumeText.text = $"{Mathf.RoundToInt(value * 100)}%";
        PlayerPrefs.SetFloat(MasterVolumeKey, value);
    }

    public void SetMusicVolume(float value)
    {
        musicVolume = value;
        float volumeDB = value <= 0.0001f ? -80f : Mathf.Log10(value) * 20f;
        audioMixer.SetFloat("MusicVolume", volumeDB);
        
        musicVolumeText.text = $"{Mathf.RoundToInt(value * 100)}%";
        PlayerPrefs.SetFloat(MusicVolumeKey, value);
    }

    public void SetSFXVolume(float value)
    {
        sfxVolume = value;
        float volumeDB = value <= 0.0001f ? -80f : Mathf.Log10(value) * 20f;
        audioMixer.SetFloat("SFXVolume", volumeDB);
        
        sfxVolumeText.text = $"{Mathf.RoundToInt(value * 100)}%";
        PlayerPrefs.SetFloat(SFXVolumeKey, value);
    }

    private void UpdateVolumeTexts()
    {
        masterVolumeText.text = $"{Mathf.RoundToInt(masterVolumeSlider.value * 100)}%";
        musicVolumeText.text = $"{Mathf.RoundToInt(musicVolumeSlider.value * 100)}%";
        sfxVolumeText.text = $"{Mathf.RoundToInt(sfxVolumeSlider.value * 100)}%";
    }
    #endregion

    #region Settings Menu
    private void OpenSettingsMenu()
    {
        if (GameUIManager.instance != null)
        {
            GameUIManager.instance.isSettingsMenu = true;
            EventSystem.current.SetSelectedGameObject(null);
            GameUIManager.instance.SetAsCurrentOpenMenu(settingsMenu);

            if (pauseMenuSetUI != null)
                pauseMenuSetUI.enabled = false;
        }
        else
        {
            TitleScreenManager title = FindAnyObjectByType<TitleScreenManager>();
            if (title == null) return;

            title.mainMenuSelectUI.enabled = false;
            EventSystem.current.SetSelectedGameObject(null);

            title.TweenMenuOpen(settingsMenu);
        }
    }

    private void CloseSettingsMenu()
    {
        if (GameUIManager.instance != null && PauseManager.instance != null)
        {
            GameUIManager.instance.isSettingsMenu = true;
            GameUIManager.instance.CloseMenu(settingsMenu);

            if (pauseMenuSetUI != null)
                pauseMenuSetUI.enabled = true;

            return;
        }
        else
        {
            TitleScreenManager title = FindAnyObjectByType<TitleScreenManager>();
            if (title != null)
                title.OpenMainMenu();
        }
    }

    private void CancelDefault()
    {
        if (GameUIManager.instance != null)
        {
            GameUIManager.instance.TweenClose(defaultPrompt);
        }
        else
        {
            TitleScreenManager title = FindAnyObjectByType<TitleScreenManager>();
            if (title != null)
                title.TweenMenuClose(defaultPrompt);
        }
    }
    #endregion
}
