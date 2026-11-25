using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Araç ve HUD başlangıç işlemlerinden sonra menü kontrolü devralır.
[DefaultExecutionOrder(100)]
public class MainMenuController : MonoBehaviour
{
    [Header("Scene References")]
    [SerializeField] private CarsMovement playerCar;
    [SerializeField] private GameObject menuRoot;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private UnityEngine.UI.Button startButton;
    [SerializeField] private UnityEngine.UI.Button settingsButton;
    [SerializeField] private UnityEngine.UI.Button quitButton;
    [SerializeField] private UnityEngine.UI.Button closeSettingsButton;
    [SerializeField] private UnityEngine.UI.Slider volumeSlider;
    [SerializeField] private TMPro.TMP_Text statusText;

    [Header("Garage")]
    [SerializeField] private CarChanger garage;
    [SerializeField] private CarChanger repairGarage;
    [SerializeField] private UnityEngine.UI.Button chooseCarButton;
    private CarChanger activeGarage;

    private const string VolumeKey = "MainMenu.MasterVolume";
    private bool gameplayStarted;

    private void Start()
    {
        if (playerCar == null || garage == null)
        {
            Debug.LogError("MainMenuController: Araç ve garaj referansları atanmalı.", this);
            enabled = false;
            return;
        }
        garage.SelectionClosed += ReturnToMenu;
        if (repairGarage != null) repairGarage.SelectionClosed += ReturnToMenu;
        activeGarage = playerCar.atGarage && repairGarage != null ? repairGarage : garage;
        activeGarage.EnterGarage(playerCar, false);
        chooseCarButton.gameObject.SetActive(activeGarage == garage);
        chooseCarButton.onClick.AddListener(OpenCarSelection);

        settingsPanel.SetActive(false);
        menuRoot.SetActive(true);
        startButton.onClick.AddListener(StartGame);
        settingsButton.onClick.AddListener(OpenSettings);
        quitButton.onClick.AddListener(QuitGame);
        closeSettingsButton.onClick.AddListener(CloseSettings);
        volumeSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(VolumeKey, AudioListener.volume));
        SetMasterVolume(volumeSlider.value);
        volumeSlider.onValueChanged.AddListener(SetMasterVolume);
        Select(startButton.gameObject);
    }

    public void OpenCarSelection()
    {
        if (activeGarage != garage) return;
        OpenGarageScreen(garage);
    }

    private void OpenGarageScreen(CarChanger destination)
    {
        if (gameplayStarted || destination == null || activeGarage.IsTransitioning) return;
        if (activeGarage != destination)
        {
            CarsMovement car = activeGarage.ReleaseForMenuTransfer();
            if (car == null) return;
            activeGarage = destination;
            activeGarage.EnterGarage(car, false);
        }
        settingsPanel.SetActive(false);
        menuRoot.SetActive(false);
        Select(null);
        activeGarage.OpenSelectionFromMenu();
    }

    private void ReturnToMenu()
    {
        if (gameplayStarted) return;
        menuRoot.SetActive(true);
        Select(startButton.gameObject);
    }

    public void StartGame()
    {
        if (gameplayStarted || activeGarage == null || activeGarage.IsTransitioning) return;
        gameplayStarted = true;
        settingsPanel.SetActive(false);
        menuRoot.SetActive(false);
        Select(null);
        activeGarage.BeginDriving();
    }

    public void OpenSettings()
    {
        if (gameplayStarted) return;
        settingsPanel.SetActive(true);
        Select(volumeSlider.gameObject);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        PlayerPrefs.Save();
        Select(settingsButton.gameObject);
    }

    public void SetMasterVolume(float volume)
    {
        AudioListener.volume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(VolumeKey, AudioListener.volume);
    }

    public void QuitGame()
    {
        PlayerPrefs.Save();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#elif UNITY_WEBGL
        statusText.text = "Çıkmak için tarayıcı sekmesini kapatabilirsin.";
#else
        Application.Quit();
#endif
    }

    private static void Select(GameObject target)
    {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(target);
    }

    private void OnDestroy()
    {
        if (garage != null) garage.SelectionClosed -= ReturnToMenu;
        if (repairGarage != null) repairGarage.SelectionClosed -= ReturnToMenu;
    }
}
