using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public static class UIKit
{
    public static readonly Color Dark = new Color(0.07f, 0.08f, 0.13f, 0.92f);
    public static readonly Color Darker = new Color(0.03f, 0.04f, 0.07f, 0.85f);
    public static readonly Color Accent = new Color(1f, 0.80f, 0.15f, 1f);
    public static readonly Color Orange = new Color(1f, 0.50f, 0.10f, 1f);
    public static readonly Color Danger = new Color(0.95f, 0.22f, 0.20f, 1f);
    public static readonly Color Good = new Color(0.30f, 0.85f, 0.40f, 1f);
    public static readonly Color Blue = new Color(0.25f, 0.60f, 1f, 1f);

    const int SpriteSize = 64;
    const int SpriteRadius = 24;
    static Sprite roundedSprite;

    static Sprite RoundedSprite
    {
        get
        {
            if (roundedSprite == null) roundedSprite = BuildRoundedSprite();
            return roundedSprite;
        }
    }

    static Sprite BuildRoundedSprite()
    {
        var tex = new Texture2D(SpriteSize, SpriteSize, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        var pixels = new Color32[SpriteSize * SpriteSize];

        for (int y = 0; y < SpriteSize; y++)
        {
            for (int x = 0; x < SpriteSize; x++)
            {
                float px = x + 0.5f, py = y + 0.5f;
                float cx = Mathf.Clamp(px, SpriteRadius, SpriteSize - SpriteRadius);
                float cy = Mathf.Clamp(py, SpriteRadius, SpriteSize - SpriteRadius);
                float dist = Mathf.Sqrt((px - cx) * (px - cx) + (py - cy) * (py - cy));
                byte alpha = (byte)(Mathf.Clamp01(SpriteRadius - dist + 0.5f) * 255f);
                pixels[y * SpriteSize + x] = new Color32(255, 255, 255, alpha);
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply();
        var border = new Vector4(SpriteRadius, SpriteRadius, SpriteRadius, SpriteRadius);
        return Sprite.Create(tex, new Rect(0, 0, SpriteSize, SpriteSize), new Vector2(0.5f, 0.5f),
                             100f, 0, SpriteMeshType.FullRect, border);
    }

    public static RectTransform NewRect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        return rt;
    }

    // radius <= 0 cria um retângulo reto
    public static Image NewImage(string name, Transform parent, Color color, float radius = 16f)
    {
        var rt = NewRect(name, parent);
        var img = rt.gameObject.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        if (radius > 0f)
        {
            img.sprite = RoundedSprite;
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = SpriteRadius / radius;
        }
        return img;
    }

    public static TextMeshProUGUI NewText(string name, Transform parent, string text, float size, Color color,
        TextAlignmentOptions align = TextAlignmentOptions.Center, FontStyles style = FontStyles.Bold)
    {
        var rt = NewRect(name, parent);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = size;
        t.color = color;
        t.alignment = align;
        t.fontStyle = style;
        t.raycastTarget = false;
        return t;
    }

    public static Button NewButton(string name, Transform parent, string label, Color color, Color labelColor,
        Vector2 size, UnityAction onClick)
    {
        var img = NewImage(name, parent, color, 26f);
        img.raycastTarget = true;
        img.rectTransform.sizeDelta = size;

        var button = img.gameObject.AddComponent<Button>();
        button.targetGraphic = img;
        var colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
        colors.selectedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
        colors.pressedColor = new Color(0.65f, 0.65f, 0.65f, 1f);
        button.colors = colors;
        button.onClick.AddListener(onClick);

        var text = NewText("Label", img.transform, label, size.y * 0.38f, labelColor);
        Stretch(text.rectTransform);
        return button;
    }

    public static void SetAnchored(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
    {
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.anchoredPosition = position;
        rt.sizeDelta = size;
    }

    public static void Stretch(RectTransform rt, float margin = 0f)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(margin, margin);
        rt.offsetMax = new Vector2(-margin, -margin);
    }

    public static void SetupScaler(CanvasScaler scaler)
    {
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
    }

    public static Canvas NewOverlayCanvas(string name, Transform parent, int sortingOrder)
    {
        var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.transform.SetParent(parent, false);
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;
        SetupScaler(go.GetComponent<CanvasScaler>());
        return canvas;
    }

    // Garante um EventSystem que funcione com o novo Input System (botões do menu)
    public static void EnsureEventSystem()
    {
        var es = Object.FindFirstObjectByType<EventSystem>();
        if (es == null) es = new GameObject("EventSystem", typeof(EventSystem)).GetComponent<EventSystem>();

        var legacy = es.GetComponent<StandaloneInputModule>();
        if (legacy != null)
        {
            legacy.enabled = false;
            Object.Destroy(legacy);
        }

        if (es.GetComponent<InputSystemUIInputModule>() == null)
        {
            var module = es.gameObject.AddComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions();
        }
    }
}