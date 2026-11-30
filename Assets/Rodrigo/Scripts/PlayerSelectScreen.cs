using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerSelectScreen : MonoBehaviour
{
    [Header("Cenas")]
    [SerializeField] string gameSceneName = "TESTE_MAPA_PROPORCAO";

    [Header("Onde criar a tela")]
    [SerializeField] Canvas canvas;   // o Canvas do seu menu

    [Header("Visual (opcional)")]
    [SerializeField] TMP_FontAsset font;   // a fonte do seu menu
    [SerializeField] Sprite keyboardIcon;
    [SerializeField] Sprite gamepadIcon;

    class SlotView
    {
        public Image border;
        public Image icon;
        public TextMeshProUGUI device;
        public TextMeshProUGUI status;
    }

    static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
    static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
    static readonly Vector2 BottomCenter = new Vector2(0.5f, 0f);
    static readonly Color DarkText = new Color(0.08f, 0.08f, 0.12f, 1f);
    static readonly Color GrayButton = new Color(0.75f, 0.78f, 0.85f, 1f);

    readonly SlotView[] views = new SlotView[2];
    GameObject root;
    Button startButton;
    TextMeshProUGUI modeText;
    int openedFrame;

    void Awake()
    {
        if (canvas == null) canvas = FindFirstObjectByType<Canvas>();
        UIKit.EnsureEventSystem();
        Build(canvas.transform);

        if (font != null)
            foreach (var text in root.GetComponentsInChildren<TMP_Text>(true))
                text.font = font;

        root.SetActive(false);
    }

    // ---------- Abrir e fechar (ligue o botão JOGAR em Open) ----------

    public void Open()
    {
        GameSession.Players.Clear();
        root.SetActive(true);
        root.transform.SetAsLastSibling();   // por cima do menu
        openedFrame = Time.frameCount;
        SetNavigation(false);
        Refresh();
    }

    public void Close()
    {
        GameSession.Players.Clear();
        root.SetActive(false);
        SetNavigation(true);
    }

    // Com a tela aberta, A e ESPAÇO servem para entrar, não para apertar botões
    static void SetNavigation(bool enabled)
    {
        var es = EventSystem.current;
        if (es == null) return;
        es.sendNavigationEvents = enabled;
        if (!enabled) es.SetSelectedGameObject(null);
    }

    // ---------- Entrada dos jogadores ----------

    void Update()
    {
        if (root == null || !root.activeSelf) return;

        if (Time.frameCount > openedFrame)
        {
            HandleKeyboard();
            foreach (var pad in Gamepad.all) HandlePad(pad);
        }
        Animate();
    }

    void HandleKeyboard()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.spaceKey.wasPressedThisFrame) Join(GameSession.KeyboardSlot());
        if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame) TryStart();
        if (keyboard.escapeKey.wasPressedThisFrame) Leave(keyboard);
    }

    void HandlePad(Gamepad pad)
    {
        if (pad.buttonSouth.wasPressedThisFrame) Join(GameSession.GamepadSlot(pad));
        if (pad.startButton.wasPressedThisFrame) TryStart();
        if (pad.buttonEast.wasPressedThisFrame) Leave(pad);
    }

    void Join(GameSession.PlayerSlot slot)
    {
        if (GameSession.Count >= 2) return;

        foreach (var existing in GameSession.Players)
            if (existing.devices[0] == slot.devices[0]) return;   // esse dispositivo já entrou

        GameSession.Players.Add(slot);
        Refresh();
    }

    void Leave(InputDevice device)
    {
        for (int i = 0; i < GameSession.Count; i++)
        {
            if (GameSession.Players[i].devices[0] != device) continue;
            GameSession.Players.RemoveAt(i);
            Refresh();
            return;
        }

        if (GameSession.Count == 0) Close();   // ninguém entrou: volta ao menu
    }

    void TryStart()
    {
        if (GameSession.Count < 1) return;
        SetNavigation(true);
        SceneManager.LoadScene(gameSceneName);
    }

    // ---------- Visual ----------

    void Refresh()
    {
        for (int i = 0; i < views.Length; i++)
        {
            var view = views[i];
            bool joined = i < GameSession.Count;

            if (joined)
            {
                var slot = GameSession.Players[i];
                view.device.text = slot.label;
                view.device.color = Color.white;
                view.status.text = "PRONTO!";
                view.status.color = UIKit.Good;

                Sprite icon = slot.scheme == "Gamepad" ? gamepadIcon : keyboardIcon;
                view.icon.sprite = icon;
                view.icon.enabled = icon != null;
            }
            else
            {
                view.device.text = "Aperte ESPAÇO\nou A para entrar";
                view.device.color = new Color(1f, 1f, 1f, 0.55f);
                view.status.text = i == 0 ? "AGUARDANDO..." : "OPCIONAL";
                view.status.color = new Color(1f, 1f, 1f, 0.55f);
                view.icon.enabled = false;
            }
        }

        startButton.interactable = GameSession.Count >= 1;
        modeText.text = GameSession.Count == 0 ? "" : (GameSession.Count == 1 ? "MODO SOLO" : "MODO 2 JOGADORES");
    }

    // A borda dos slots vazios pulsa, chamando o jogador para entrar
    void Animate()
    {
        for (int i = 0; i < views.Length; i++)
        {
            Color color = i == 0 ? UIKit.Blue : UIKit.Orange;
            bool joined = i < GameSession.Count;
            color.a = joined ? 1f : 0.3f + 0.3f * Mathf.Sin(Time.unscaledTime * 3f);
            views[i].border.color = color;
        }
    }

    void Build(Transform parent)
    {
        var rect = UIKit.NewRect("SelecionarJogadores", parent);
        UIKit.Stretch(rect);
        root = rect.gameObject;

        var dim = UIKit.NewImage("Fundo", rect, new Color(0.05f, 0.02f, 0.14f, 0.9f), 0f);
        UIKit.Stretch(dim.rectTransform);
        dim.raycastTarget = true;   // bloqueia os cliques no menu que está atrás

        var title = UIKit.NewText("Titulo", rect, "SELECIONAR JOGADORES", 90, Color.white);
        UIKit.SetAnchored(title.rectTransform, TopCenter, TopCenter, new Vector2(0f, -50f), new Vector2(1500f, 120f));

        var instructions = UIKit.NewText("Instrucoes", rect,
            "ESPAÇO (teclado) ou A (controle): entrar   |   ENTER ou START: iniciar   |   ESC ou B: sair",
            30, new Color(1f, 1f, 1f, 0.8f), TextAlignmentOptions.Center, FontStyles.Normal);
        UIKit.SetAnchored(instructions.rectTransform, TopCenter, TopCenter, new Vector2(0f, -180f), new Vector2(1800f, 50f));

        views[0] = BuildSlot(rect, 0, "JOGADOR 1", "PROTAGONISTA", UIKit.Blue, new Vector2(-380f, -30f));
        views[1] = BuildSlot(rect, 1, "JOGADOR 2", "MELHOR AMIGO (VILÃO)", UIKit.Orange, new Vector2(380f, -30f));

        modeText = UIKit.NewText("Modo", rect, "", 44, UIKit.Accent);
        UIKit.SetAnchored(modeText.rectTransform, BottomCenter, BottomCenter, new Vector2(0f, 170f), new Vector2(900f, 60f));

        var size = new Vector2(520f, 110f);

        var back = UIKit.NewButton("Voltar", rect, "VOLTAR", GrayButton, DarkText, size, Close);
        UIKit.SetAnchored((RectTransform)back.transform, BottomCenter, BottomCenter, new Vector2(-380f, 40f), size);

        startButton = UIKit.NewButton("Iniciar", rect, "INICIAR", UIKit.Accent, DarkText, size, TryStart);
        UIKit.SetAnchored((RectTransform)startButton.transform, BottomCenter, BottomCenter, new Vector2(380f, 40f), size);
    }

    SlotView BuildSlot(Transform parent, int index, string title, string role, Color color, Vector2 position)
    {
        var view = new SlotView();

        view.border = UIKit.NewImage("Borda" + (index + 1), parent, color, 36f);
        UIKit.SetAnchored(view.border.rectTransform, Center, Center, position, new Vector2(664f, 584f));

        var card = UIKit.NewImage("Slot" + (index + 1), parent, new Color(0.08f, 0.07f, 0.20f, 0.96f), 30f);
        UIKit.SetAnchored(card.rectTransform, Center, Center, position, new Vector2(640f, 560f));

        var header = UIKit.NewText("Titulo", card.transform, title, 64, color);
        UIKit.SetAnchored(header.rectTransform, TopCenter, TopCenter, new Vector2(0f, -28f), new Vector2(600f, 80f));

        var roleText = UIKit.NewText("Papel", card.transform, role, 36, Color.white,
                                     TextAlignmentOptions.Center, FontStyles.Normal);
        UIKit.SetAnchored(roleText.rectTransform, TopCenter, TopCenter, new Vector2(0f, -110f), new Vector2(600f, 50f));

        view.icon = UIKit.NewImage("Icone", card.transform, Color.white, 0f);
        view.icon.preserveAspect = true;
        view.icon.enabled = false;
        UIKit.SetAnchored(view.icon.rectTransform, Center, Center, new Vector2(0f, 25f), new Vector2(260f, 180f));

        view.device = UIKit.NewText("Dispositivo", card.transform, "", 48, Color.white);
        UIKit.SetAnchored(view.device.rectTransform, Center, Center, new Vector2(0f, -115f), new Vector2(580f, 110f));

        view.status = UIKit.NewText("Status", card.transform, "", 46, Color.white);
        UIKit.SetAnchored(view.status.rectTransform, BottomCenter, BottomCenter, new Vector2(0f, 36f), new Vector2(580f, 70f));

        return view;
    }
}