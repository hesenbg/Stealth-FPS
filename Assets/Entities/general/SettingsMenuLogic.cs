using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsMenuLogic : MonoBehaviour
{
    [Header("Main Menu")]
    [SerializeField] SettingsData data;
    [SerializeField] GameObject MainMenu;
    [SerializeField] GameObject Settings;
    [SerializeField] int FirstSceneIndex;

    [Header("Settings components")]
    [SerializeField] Slider AI_sound;
    [SerializeField] Slider PlayerSound;
    [SerializeField] Slider EnvirementSound;
    [SerializeField] Toggle V_Sync;
    [SerializeField] TMP_InputField SensInput;

    [Header("Game Menu")]
    [SerializeField] GameObject PauseMenu;
    [SerializeField] GameObject SettingsMenu;
    [SerializeField] int MainMenuSceneIndex;
    [SerializeField] int NextSceneIndex;
    [SerializeField] int CurrentSceneIndex;

    public void BackToMainMenu()
    {
        MainMenu.SetActive(true);
        Settings.SetActive(false);
    }

    public void BackToSettins()
    {
        MainMenu.SetActive(false);
        Settings.SetActive(true);

        applySettings();
    }


    public void applySettings()
    {
        AI_sound.value = data.AIsound;
        PlayerSound.value = data.PlayerSounds;
        EnvirementSound.value = data.EnvirementSounds;
        V_Sync.isOn = data.IsVsyncEnabled;
        SensInput.text = data.Senitivity.ToString();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !GameManager.instance.settings.IsGamePaused && GameManager.instance.LastResult == GameResult.NotEnded)
        {
            OpenPauseMenu();
        }
        if (PlayerComponents.Instance == null || GameManager.instance == null)
            return;

        //PlayerComponents.Instance?.PlayerUI.gameObject.SetActive(!GameManager.instance.settings.IsGamePaused);
    }

    public void Play()
    {
        SceneManager.LoadSceneAsync(NextSceneIndex);
    }


    public void NextGame()
    {
        if(GameManager.instance.LastResult == GameResult.Win)
        {
            SceneManager.LoadScene(NextSceneIndex);
        }
        else if( GameManager.instance.LastResult == GameResult.Lose)
        {
            SceneManager.LoadScene(CurrentSceneIndex);
        }
    }

    public void ExitApp()
    {
        Application.Quit();
    }

    public void GetAI_Soundvalue(float Value)
    {
        data.AIsound = Value;
    }

    public void GetPlayerSoundValue(float Value)
    {
        data.PlayerSounds = Value;
    }

    public void GetEnvirementSoundValue(float Value)
    {
        data.EnvirementSounds = Value;
    }

    public void GetIsVsync(bool IsVsync)
    {
        data.IsVsyncEnabled = IsVsync;
    }

    public void GetSensitivity(string Value)
    {
        if (float.TryParse(Value, out float parsedValue))
        {
            data.Senitivity = parsedValue;
        }
    }

    public void ClosePauseMenu()
    {
        PauseMenu.SetActive(false);
        GameManager.instance.settings.IsGamePaused = false;
    }

    public void OpenSettingsMenu()
    {
        SettingsMenu.SetActive(true);
        PauseMenu.SetActive(false);
    }

    public void OpenPauseMenu()
    {
        SettingsMenu.SetActive(false);
        PauseMenu.SetActive(true);
        GameManager.instance.settings.IsGamePaused = true;
    }

    public void ExitGame()
    {
        SceneManager.LoadSceneAsync(MainMenuSceneIndex);
    }
}