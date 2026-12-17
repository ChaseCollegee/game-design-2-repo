using UnityEngine;
using UnityEngine.InputSystem;

public class GameSettingsUI : MonoBehaviour
{
    public static GameSettingsUI Instance { get; private set; }
    public InputActionReference OpenOrCloseSettingsInputAction;
    public GameSettings gameSettings;
    public GameObject settingsPanel;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }


    void OnEnable()
    {
        OpenOrCloseSettingsInputAction.action.performed += OpenSettings;
        gameSettings.OnOpenOrCloseSettings += OpenSettings;
    }

    void OnDisable()
    {
        OpenOrCloseSettingsInputAction.action.performed -= OpenSettings;
        gameSettings.OnOpenOrCloseSettings -= OpenSettings;
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(!settingsPanel.activeSelf);
    }

    public void OpenSettings(InputAction.CallbackContext context)
    {
        OpenSettings();
    }
}
