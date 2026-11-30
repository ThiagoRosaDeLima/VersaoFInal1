using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
    static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
    static readonly Vector2 BottomCenter = new Vector2(0.5f, 0f);
    static readonly Color DarkText = new Color(0.08f, 0.08f, 0.12f, 1f);
    static readonly Color GrayButton = new Color(0.75f, 0.78f, 0.85f, 1f);

    GameObject hudRoot, endRoot;
    CanvasGroup endGroup;
    Button retryButton;
    TextMeshProUGUI timeText, countdownText, endTitle, endSubtitle, endStats;
    RectTransform barFill, barMarker;
    Image barFillImage, barMarkerImage;

    void Awake()
    {
        UIKit.EnsureEventSystem();
        var canvas = UIKit.NewOverlayCanvas("GameUI", transform, 10);
        BuildHud(canvas.transform);
        BuildEnd(canvas.transform);
    }

    void Start()
    {
        var gm = GameManager.Instance;
        if (gm == null)
        {
            Debug.LogError("GameUI: não há GameManager na cena.");
            enabled = false;
            return;
        }
        gm.OnStateChanged += HandleState;
        HandleState(gm.Current);
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged -= HandleState;
    }

    // ---------- Construção da interface ----------

    void BuildHud(Transform parent)
    {
        var root = UIKit.NewRect("HUD", parent);
        UIKit.Stretch(root);
        hudRoot = root.gameObject;

        var bar = UIKit.NewImage("BarraMeteoro", root, UIKit.Darker, 22f);
        UIKit.SetAnchored(bar.rectTransform, TopCenter, TopCenter, new Vector2(0, -72), new Vector2(980, 44));

        var label = UIKit.NewText("Rotulo", root, "METEORO A CAMINHO", 30, UIKit.Accent, TextAlignmentOptions.Left);
        UIKit.SetAnchored(label.rectTransform, TopCenter, TopCenter, new Vector2(0, -24), new Vector2(980, 40));

        timeText = UIKit.NewText("Tempo", root, "5:00", 40, Color.white, TextAlignmentOptions.Right);
        UIKit.SetAnchored(timeText.rectTransform, TopCenter, TopCenter, new Vector2(0, -24), new Vector2(980, 40));

        barFillImage = UIKit.NewImage("Preenchimento", bar.transform, UIKit.Accent, 16f);
        barFill = barFillImage.rectTransform;
        barFill.anchorMin = Vector2.zero;
        barFill.anchorMax = new Vector2(0f, 1f);
        barFill.offsetMin = new Vector2(4f, 4f);
        barFill.offsetMax = new Vector2(-4f, -4f);

        barMarkerImage = UIKit.NewImage("Meteoro", bar.transform, UIKit.Orange, 27f);
        barMarker = barMarkerImage.rectTransform;
        barMarker.sizeDelta = new Vector2(54f, 54f);
        var glow = UIKit.NewImage("Brilho", barMarker, Color.white, 10f);
        UIKit.SetAnchored(glow.rectTransform, Center, Center, Vector2.zero, new Vector2(20f, 20f));

        countdownText = UIKit.NewText("Contagem", root, "3", 260, UIKit.Accent);
        UIKit.SetAnchored(countdownText.rectTransform, Center, Center, Vector2.zero, new Vector2(1000, 400));
        countdownText.gameObject.SetActive(false);
    }

    void BuildEnd(Transform parent)
    {
        var root = UIKit.NewRect("Fim", parent);
        UIKit.Stretch(root);
        endRoot = root.gameObject;
        endGroup = endRoot.AddComponent<CanvasGroup>();

        var dim = UIKit.NewImage("Fundo", root, new Color(0f, 0f, 0f, 0.65f), 0f);
        UIKit.Stretch(dim.rectTransform);

        var card = UIKit.NewImage("Cartao", root, UIKit.Dark, 40f);
        UIKit.SetAnchored(card.rectTransform, Center, Center, Vector2.zero, new Vector2(1150, 660));

        endTitle = UIKit.NewText("Titulo", card.transform, "", 100, UIKit.Accent);
        UIKit.SetAnchored(endTitle.rectTransform, TopCenter, TopCenter, new Vector2(0, -50), new Vector2(1050, 130));

        endSubtitle = UIKit.NewText("Subtitulo", card.transform, "", 40, Color.white,
                                    TextAlignmentOptions.Center, FontStyles.Normal);
        UIKit.SetAnchored(endSubtitle.rectTransform, TopCenter, TopCenter, new Vector2(0, -190), new Vector2(1050, 70));

        endStats = UIKit.NewText("Estatisticas", card.transform, "", 38, UIKit.Accent,
                                 TextAlignmentOptions.Center, FontStyles.Normal);
        UIKit.SetAnchored(endStats.rectTransform, TopCenter, TopCenter, new Vector2(0, -275), new Vector2(1050, 150));

        var size = new Vector2(480, 110);
        retryButton = UIKit.NewButton("JogarDeNovo", card.transform, "JOGAR DE NOVO", UIKit.Accent, DarkText, size,
                                      () => GameManager.Instance.RestartSameMode());
        UIKit.SetAnchored((RectTransform)retryButton.transform, BottomCenter, BottomCenter, new Vector2(-270, 60), size);

        var menuButton = UIKit.NewButton("MenuPrincipal", card.transform, "MENU PRINCIPAL", GrayButton, DarkText, size,
                                         () => GameManager.Instance.BackToMenu());
        UIKit.SetAnchored((RectTransform)menuButton.transform, BottomCenter, BottomCenter, new Vector2(270, 60), size);
    }

    // ---------- Estados ----------

    void HandleState(GameManager.State state)
    {
        hudRoot.SetActive(state == GameManager.State.Countdown || state == GameManager.State.Playing);
        endRoot.SetActive(state == GameManager.State.Ended);
        countdownText.gameObject.SetActive(false);

        if (state == GameManager.State.Ended)
        {
            FillEnd();
            endGroup.alpha = 0f;
            Select(retryButton);
        }
    }

    static void Select(Button button)
    {
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(button.gameObject);
    }

    // ---------- Atualização a cada frame ----------

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;

        switch (gm.Current)
        {
            case GameManager.State.Countdown:
                UpdateBar(gm);
                UpdateCountdown(gm);
                break;

            case GameManager.State.Playing:
                UpdateBar(gm);
                UpdateGo(gm);
                break;

            case GameManager.State.Ended:
                endGroup.alpha = Mathf.MoveTowards(endGroup.alpha, 1f, Time.unscaledDeltaTime * 2f);
                break;
        }
    }

    void UpdateBar(GameManager gm)
    {
        float p = Mathf.Clamp01(gm.Progress01);
        barFill.anchorMax = new Vector2(p, 1f);
        barFillImage.enabled = p > 0.01f;

        barMarker.anchorMin = new Vector2(p, 0.5f);
        barMarker.anchorMax = new Vector2(p, 0.5f);
        barMarker.anchoredPosition = Vector2.zero;

        Color c = p < 0.6f
            ? Color.Lerp(UIKit.Accent, UIKit.Orange, p / 0.6f)
            : Color.Lerp(UIKit.Orange, UIKit.Danger, (p - 0.6f) / 0.4f);

        float left = gm.TimeLeft;
        bool urgent = left <= 30f && gm.Current == GameManager.State.Playing;
        if (urgent)
        {
            c *= 0.65f + 0.35f * Mathf.Sin(Time.time * 10f);   // pisca nos últimos 30 segundos
            c.a = 1f;
        }
        barFillImage.color = c;
        barMarkerImage.color = urgent ? UIKit.Danger : UIKit.Orange;

        int total = Mathf.CeilToInt(left);
        timeText.text = (total / 60) + ":" + (total % 60).ToString("00");
        timeText.color = urgent ? UIKit.Danger : Color.white;
    }

    void UpdateCountdown(GameManager gm)
    {
        int n = Mathf.Max(1, Mathf.CeilToInt(gm.CountdownLeft));
        float frac = Mathf.Clamp01(n - gm.CountdownLeft);
        countdownText.gameObject.SetActive(true);
        countdownText.text = n.ToString();
        countdownText.rectTransform.localScale = Vector3.one * Mathf.Lerp(1.6f, 1f, frac);
        countdownText.color = new Color(UIKit.Accent.r, UIKit.Accent.g, UIKit.Accent.b, 1f - frac * 0.5f);
    }

    void UpdateGo(GameManager gm)
    {
        float elapsed = gm.MatchDuration - gm.TimeLeft;
        bool show = elapsed < 0.9f;
        countdownText.gameObject.SetActive(show);
        if (!show) return;

        float t = elapsed / 0.9f;
        countdownText.text = "JÁ!";
        countdownText.rectTransform.localScale = Vector3.one * Mathf.Lerp(1.4f, 1f, t);
        countdownText.color = new Color(UIKit.Good.r, UIKit.Good.g, UIKit.Good.b, 1f - t);
    }

    void FillEnd()
    {
        var gm = GameManager.Instance;
        bool won = gm.Outcome != GameManager.Ending.Meteor;

        endTitle.text = gm.Outcome == GameManager.Ending.Rescue ? "FINAL FELIZ!"
            : (gm.Outcome == GameManager.Ending.Revenge ? "VINGANÇA COMPLETA!"
            : (gm.Outcome == GameManager.Ending.Betrayal ? "FINAL DO VILÃO" : "O METEORO CAIU!"));

        endTitle.color = gm.Outcome == GameManager.Ending.Rescue ? UIKit.Good
            : (gm.Outcome == GameManager.Ending.Revenge ? UIKit.Accent
            : (gm.Outcome == GameManager.Ending.Betrayal ? UIKit.Orange : UIKit.Danger));

        endSubtitle.text = gm.Outcome == GameManager.Ending.Rescue ? "Vocês escaparam juntos antes do fim do mundo."
            : (gm.Outcome == GameManager.Ending.Revenge ? "Os traidores pagaram caro, e o meteoro ainda vem aí."
            : (gm.Outcome == GameManager.Ending.Betrayal ? "O melhor amigo fugiu com a esposa antes do fim do mundo." : "Ninguém escapou do apocalipse."));

        var sb = new System.Text.StringBuilder();
        if (won)
        {
            int total = Mathf.CeilToInt(gm.TimeLeft);
            sb.AppendLine("Tempo restante: " + (total / 60) + ":" + (total % 60).ToString("00"));
        }

        var wallets = FindObjectsByType<PlayerWallet>(FindObjectsSortMode.None);
        System.Array.Sort(wallets, (a, b) => a.PlayerIndex.CompareTo(b.PlayerIndex));
        foreach (var wallet in wallets)
            sb.AppendLine("Jogador " + (wallet.PlayerIndex + 1) + ": " + wallet.TotalCollected + " caixas coletadas");

        endStats.text = sb.ToString();
    }
}