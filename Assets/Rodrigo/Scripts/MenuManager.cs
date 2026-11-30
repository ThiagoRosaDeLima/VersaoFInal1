using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [Header("Painéis")]
    [SerializeField] GameObject mainPanel;      // MenuPrincipal
    [SerializeField] GameObject optionsPanel;   // MenuOpcoes

    [Header("Seleção de jogadores")]
    [SerializeField] PlayerSelectScreen selectScreen;   // SelecionarJogadores

    [Header("Botões")]
    [SerializeField] Button playButton;      // JOGAR
    [SerializeField] Button optionsButton;   // OPÇÕES
    [SerializeField] Button quitButton;      // SAIR
    [SerializeField] Button backButton;      // Button_Voltar (dentro das opções)

    [Header("Sliders das opções")]
    [SerializeField] Slider volumeSlider;        // Slider_Volume
    [SerializeField] Slider sfxSlider;           // Slider_VolumeEfeitosSonoros
    [SerializeField] Slider sensitivitySlider;   // Slider_Sensibilidade

    void Start()
    {
        // O cursor pode ter ficado travado se o jogador voltou de uma partida
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Hook(playButton, OnPlay);
        Hook(optionsButton, OnOptions);
        Hook(quitButton, OnQuit);
        Hook(backButton, OnBack);

        SetupSlider(volumeSlider, 0f, 1f, GameSettings.Volume, GameSettings.SetVolume);
        SetupSlider(sfxSlider, 0f, 1f, GameSettings.SfxVolume, GameSettings.SetSfxVolume);
        SetupSlider(sensitivitySlider, GameSettings.MinSensitivity, GameSettings.MaxSensitivity,
                    GameSettings.Sensitivity, GameSettings.SetSensitivity);

        if (EventSystem.current != null && playButton != null)
            EventSystem.current.firstSelectedGameObject = playButton.gameObject;

        ShowMain();
    }

    void Update()
    {
        // ESC volta das opções para o menu principal
        if (optionsPanel != null && optionsPanel.activeSelf &&
            Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            OnBack();
    }

    // ---------- Botões ----------

    void OnPlay()
    {
        GameSettings.Save();
        if (selectScreen != null) selectScreen.Open();
        else Debug.LogError("MenuManager: arraste o objeto SelecionarJogadores no campo Select Screen.");
    }

    void OnOptions()
    {
        ShowOptions();
    }

    void OnBack()
    {
        GameSettings.Save();
        ShowMain();
    }

    void OnQuit()
    {
        GameSettings.Save();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ---------- Painéis ----------

    void ShowMain()
    {
        SetPanels(true);
        Select(playButton);
    }

    void ShowOptions()
    {
        SetPanels(false);
        Select(volumeSlider);
    }

    void SetPanels(bool main)
    {
        if (mainPanel != null) mainPanel.SetActive(main);
        if (optionsPanel != null) optionsPanel.SetActive(!main);
    }

    static void Select(Selectable selectable)
    {
        if (selectable != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(selectable.gameObject);
    }

    // ---------- Ligações ----------

    static void Hook(Button button, UnityAction action)
    {
        if (button == null) return;

        // Ignora chamadas antigas configuradas no Inspector (por exemplo, uma que carregava a cena do jogo)
        for (int i = button.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            button.onClick.SetPersistentListenerState(i, UnityEventCallState.Off);

        button.onClick.AddListener(action);
    }

    static void SetupSlider(Slider slider, float min, float max, float value, UnityAction<float> onChanged)
    {
        if (slider == null) return;
        slider.minValue = min;
        slider.maxValue = max;
        slider.wholeNumbers = false;
        slider.SetValueWithoutNotify(value);
        slider.onValueChanged.AddListener(onChanged);
    }
}