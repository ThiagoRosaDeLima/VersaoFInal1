using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(PlayerInput), typeof(Health), typeof(PlayerWallet))]
public class PlayerHUD : MonoBehaviour
{
    static readonly Vector2 BottomLeft = Vector2.zero;
    static readonly Vector2 BottomCenter = new Vector2(0.5f, 0f);
    static readonly Vector2 TopLeft = new Vector2(0f, 1f);
    static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
    static readonly Vector2 TopRight = Vector2.one;
    static readonly Vector2 MidLeft = new Vector2(0f, 0.5f);
    static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
    static readonly Color[] PlayerColors = { UIKit.Blue, UIKit.Orange };

    PlayerInput pi;
    Health health;
    PlayerWallet wallet;
    PlayerRespawn respawn;
    PlayerInteract interact;
    StoryCharacter story;

    Canvas canvas;
    Image healthFill, flash, deadDim;
    TextMeshProUGUI roleLabel, healthText, coinText, deadText, promptText;
    GameObject promptRoot, promptFillObject;
    RectTransform promptFill;
    float shownHealth, flashAlpha, coinPop;
    int lastCoins = -1;
    bool roleShown;

    void Start()
    {
        pi = GetComponent<PlayerInput>();
        health = GetComponent<Health>();
        wallet = GetComponent<PlayerWallet>();
        respawn = GetComponent<PlayerRespawn>();
        interact = GetComponent<PlayerInteract>();

        Build();
        shownHealth = health.Current;
        health.OnDamaged += HandleDamaged;
    }

    void OnDestroy()
    {
        if (health != null) health.OnDamaged -= HandleDamaged;
    }

    void Build()
    {
        // Canvas preso à câmera deste jogador: acompanha a metade de tela dele
        var go = new GameObject("PlayerHUD", typeof(Canvas), typeof(CanvasScaler));
        go.transform.SetParent(transform, false);
        canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = pi.camera;
        canvas.planeDistance = pi.camera != null ? pi.camera.nearClipPlane + 0.02f : 0.35f;
        UIKit.SetupScaler(go.GetComponent<CanvasScaler>());

        int colorIndex = Mathf.Clamp(pi.playerIndex, 0, PlayerColors.Length - 1);

        // Efeitos de tela cheia (atrás dos painéis)
        flash = UIKit.NewImage("FlashDano", go.transform, new Color(1f, 0.05f, 0.05f, 0f), 0f);
        UIKit.Stretch(flash.rectTransform);
        deadDim = UIKit.NewImage("EscurecerNocaute", go.transform, new Color(0f, 0f, 0f, 0.55f), 0f);
        UIKit.Stretch(deadDim.rectTransform);
        deadDim.enabled = false;

        // Vida (canto inferior esquerdo)
        var panel = UIKit.NewImage("PainelVida", go.transform, UIKit.Dark, 26f);
        UIKit.SetAnchored(panel.rectTransform, BottomLeft, BottomLeft, new Vector2(36f, 36f), new Vector2(580f, 120f));

        var badge = UIKit.NewImage("Selo", panel.transform, PlayerColors[colorIndex], 22f);
        UIKit.SetAnchored(badge.rectTransform, MidLeft, MidLeft, new Vector2(18f, 0f), new Vector2(84f, 84f));
        var badgeText = UIKit.NewText("Jogador", badge.transform, "J" + (pi.playerIndex + 1), 42, Color.white);
        UIKit.Stretch(badgeText.rectTransform);

        roleLabel = UIKit.NewText("Rotulo", panel.transform, "VIDA", 28, new Color(1f, 1f, 1f, 0.8f), TextAlignmentOptions.Left);
        UIKit.SetAnchored(roleLabel.rectTransform, TopLeft, TopLeft, new Vector2(124f, -12f), new Vector2(320f, 36f));

        healthText = UIKit.NewText("Valor", panel.transform, "100", 32, Color.white, TextAlignmentOptions.Right);
        UIKit.SetAnchored(healthText.rectTransform, TopRight, TopRight, new Vector2(-22f, -12f), new Vector2(200f, 36f));

        var barBg = UIKit.NewImage("BarraFundo", panel.transform, new Color(0f, 0f, 0f, 0.55f), 16f);
        UIKit.SetAnchored(barBg.rectTransform, BottomLeft, BottomLeft, new Vector2(124f, 20f), new Vector2(434f, 46f));

        healthFill = UIKit.NewImage("BarraVida", barBg.transform, UIKit.Good, 12f);
        var fill = healthFill.rectTransform;
        fill.anchorMin = Vector2.zero;
        fill.anchorMax = Vector2.one;
        fill.offsetMin = new Vector2(4f, 4f);
        fill.offsetMax = new Vector2(-4f, -4f);

        // Caixas coletadas (canto superior direito)
        var coinPanel = UIKit.NewImage("PainelCaixas", go.transform, UIKit.Dark, 26f);
        UIKit.SetAnchored(coinPanel.rectTransform, TopRight, TopRight, new Vector2(-36f, -36f), new Vector2(260f, 96f));

        var crate = UIKit.NewImage("Caixa", coinPanel.transform, UIKit.Accent, 14f);
        UIKit.SetAnchored(crate.rectTransform, MidLeft, MidLeft, new Vector2(18f, 0f), new Vector2(64f, 64f));
        var crateText = UIKit.NewText("Letra", crate.transform, "A", 40, new Color(0.35f, 0.18f, 0.02f, 1f));
        UIKit.Stretch(crateText.rectTransform);

        coinText = UIKit.NewText("Contador", coinPanel.transform, "x 0", 54, Color.white, TextAlignmentOptions.Left);
        UIKit.SetAnchored(coinText.rectTransform, MidLeft, MidLeft, new Vector2(100f, 0f), new Vector2(150f, 70f));

        // Aviso de interação (embaixo, no centro)
        var prompt = UIKit.NewImage("Interacao", go.transform, UIKit.Dark, 24f);
        UIKit.SetAnchored(prompt.rectTransform, BottomCenter, BottomCenter, new Vector2(0f, 190f), new Vector2(860f, 120f));
        promptRoot = prompt.gameObject;

        promptText = UIKit.NewText("Texto", prompt.transform, "", 34, Color.white, TextAlignmentOptions.Center, FontStyles.Normal);
        UIKit.SetAnchored(promptText.rectTransform, TopCenter, TopCenter, new Vector2(0f, -12f), new Vector2(820f, 50f));

        var promptBar = UIKit.NewImage("Barra", prompt.transform, new Color(0f, 0f, 0f, 0.55f), 12f);
        UIKit.SetAnchored(promptBar.rectTransform, BottomCenter, BottomCenter, new Vector2(0f, 16f), new Vector2(780f, 26f));

        var promptFillImage = UIKit.NewImage("Preenchimento", promptBar.transform, UIKit.Good, 9f);
        promptFill = promptFillImage.rectTransform;
        promptFillObject = promptFillImage.gameObject;
        promptFill.anchorMin = Vector2.zero;
        promptFill.anchorMax = new Vector2(0f, 1f);
        promptFill.offsetMin = new Vector2(3f, 3f);
        promptFill.offsetMax = new Vector2(-3f, -3f);
        promptRoot.SetActive(false);

        // Aviso de nocaute (centro)
        deadText = UIKit.NewText("TextoNocaute", go.transform, "", 90, Color.white);
        UIKit.SetAnchored(deadText.rectTransform, Center, Center, Vector2.zero, new Vector2(1400f, 300f));
        deadText.gameObject.SetActive(false);
    }

    void HandleDamaged(float amount)
    {
        flashAlpha = 0.45f;
    }

    static Color HealthColor(float f)
    {
        return f > 0.5f
            ? Color.Lerp(UIKit.Accent, UIKit.Good, (f - 0.5f) * 2f)
            : Color.Lerp(UIKit.Danger, UIKit.Accent, f * 2f);
    }

    void Update()
    {
        if (canvas == null) return;

        var gm = GameManager.Instance;
        canvas.enabled = gm == null
            || gm.Current == GameManager.State.Countdown
            || gm.Current == GameManager.State.Playing;

        // Papel do jogador (o EndingManager o define quando a contagem começa)
        if (story == null) story = GetComponent<StoryCharacter>();
        if (story != null && !roleShown)
        {
            roleLabel.text = story.CharacterRole == StoryCharacter.Role.Protagonist ? "PROTAGONISTA" : "MELHOR AMIGO";
            roleShown = true;
        }

        // Vida (a barra desce e sobe com suavidade)
        shownHealth = Mathf.MoveTowards(shownHealth, health.Current, health.Max * 1.2f * Time.deltaTime);
        float frac = Mathf.Clamp01(shownHealth / health.Max);
        if (health.Current > 0f) frac = Mathf.Max(frac, 0.03f);
        healthFill.rectTransform.anchorMax = new Vector2(frac, 1f);
        healthFill.enabled = health.Current > 0f;
        healthFill.color = HealthColor(frac);
        healthText.text = Mathf.CeilToInt(health.Current).ToString();

        // Caixas (o número dá um pulinho quando aumenta)
        int coins = wallet.Amount;
        if (coins != lastCoins)
        {
            if (coins > lastCoins && lastCoins >= 0) coinPop = 1f;
            lastCoins = coins;
            coinText.text = "x " + coins;
        }
        coinPop = Mathf.MoveTowards(coinPop, 0f, Time.deltaTime * 4f);
        coinText.rectTransform.localScale = Vector3.one * (1f + 0.35f * coinPop);

        // Flash vermelho ao levar dano
        flashAlpha = Mathf.MoveTowards(flashAlpha, 0f, Time.deltaTime * 1.6f);
        flash.color = new Color(1f, 0.05f, 0.05f, flashAlpha);

        // Aviso de interação (salvar ou levar a esposa)
        bool showPrompt = interact != null && !health.IsDead && !string.IsNullOrEmpty(interact.Prompt);
        promptRoot.SetActive(showPrompt);
        if (showPrompt)
        {
            promptText.text = interact.Prompt;
            promptFillObject.SetActive(interact.Progress > 0.02f);
            promptFill.anchorMax = new Vector2(Mathf.Clamp01(interact.Progress), 1f);
        }

        // Nocaute
        bool dead = health.IsDead;
        deadDim.enabled = dead;
        deadText.gameObject.SetActive(dead);
        if (dead && respawn != null)
            deadText.text = "NOCAUTEADO!\n<size=45%>volta em " + Mathf.CeilToInt(respawn.TimeUntilRespawn) + "</size>";
    }
}