using UnityEngine;
using UnityEngine.UI;

// Hiển thị viền màn hình khi Player nhận hoặc hồi máu.
public class PlayerDamageFlash : MonoBehaviour
{
    private const float damageFlashDuration = 0.32f;
    private const float healingFlashDuration = 0.75f;
    private const float damageFlashAlpha = 0.72f;
    private const float healingFlashAlpha = 0.38f;

    private static readonly Vector2[] healingAnchors =
    {
        new Vector2(0.10f, 0.30f), new Vector2(0.08f, 0.52f),
        new Vector2(0.16f, 0.78f), new Vector2(0.34f, 0.90f),
        new Vector2(0.66f, 0.90f), new Vector2(0.84f, 0.78f),
        new Vector2(0.92f, 0.52f), new Vector2(0.90f, 0.30f)
    };

    private Image overlayImage;
    private Texture2D edgeTexture;
    private Sprite edgeSprite;
    private float flashTimer;
    private float activeFlashDuration;
    private float activeFlashAlpha;
    private Color flashColor;
    private Text[] healingMarks;
    private Vector2[] healingMarkPositions;
    private float healingTimer;

    private void Awake()
    {
        CreateOverlay();
    }

    private void Update()
    {
        UpdateScreenEdge();
        UpdateHealingMarks();
    }

    public void Flash()
    {
        ShowEdge(new Color(1f, 0.02f, 0.02f), damageFlashDuration, damageFlashAlpha);
    }

    public void FlashHealing()
    {
        ShowEdge(new Color(0.08f, 1f, 0.18f), healingFlashDuration, healingFlashAlpha);
        healingTimer = healingFlashDuration;

        for (int i = 0; i < healingMarks.Length; i++)
        {
            healingMarks[i].gameObject.SetActive(true);
            healingMarks[i].rectTransform.anchoredPosition = healingMarkPositions[i];
            healingMarks[i].color = new Color(0.02f, 0.38f, 0.08f, 1f);
        }
    }

    private void ShowEdge(Color color, float duration, float alpha)
    {
        if (overlayImage == null) CreateOverlay();

        flashColor = color;
        activeFlashDuration = duration;
        activeFlashAlpha = alpha;
        flashTimer = duration;
        overlayImage.color = new Color(color.r, color.g, color.b, alpha);
    }

    private void UpdateScreenEdge()
    {
        if (flashTimer <= 0f) return;

        flashTimer = Mathf.Max(0f, flashTimer - Time.unscaledDeltaTime);
        Color color = flashColor;
        color.a = activeFlashAlpha * Mathf.Clamp01(flashTimer / activeFlashDuration);
        overlayImage.color = color;
    }

    private void UpdateHealingMarks()
    {
        if (healingTimer <= 0f) return;

        healingTimer = Mathf.Max(0f, healingTimer - Time.unscaledDeltaTime);
        float fade = Mathf.Clamp01(healingTimer / healingFlashDuration);
        float rise = (1f - fade) * 24f;

        for (int i = 0; i < healingMarks.Length; i++)
        {
            Color color = healingMarks[i].color;
            color.a = fade;
            healingMarks[i].color = color;
            healingMarks[i].rectTransform.anchoredPosition = healingMarkPositions[i] + Vector2.up * rise;
            healingMarks[i].gameObject.SetActive(healingTimer > 0f);
        }
    }

    private void CreateOverlay()
    {
        GameObject canvasObject = new GameObject(
            "Player Damage Flash",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler));

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;
        canvas.sortingOrder = 32000;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        GameObject imageObject = new GameObject(
            "Red Screen Edges",
            typeof(RectTransform),
            typeof(Image));
        imageObject.transform.SetParent(canvasObject.transform, false);

        RectTransform rect = imageObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        overlayImage = imageObject.GetComponent<Image>();
        overlayImage.sprite = CreateEdgeSprite();
        overlayImage.raycastTarget = false;
        overlayImage.color = new Color(1f, 1f, 1f, 0f);

        CreateHealingMarks(canvasObject.transform);
    }

    private void CreateHealingMarks(Transform parent)
    {
        healingMarks = new Text[healingAnchors.Length];
        healingMarkPositions = new Vector2[healingAnchors.Length];

        for (int i = 0; i < healingMarks.Length; i++)
        {
            GameObject markObject = new GameObject("Healing Plus " + i, typeof(RectTransform), typeof(Text));
            markObject.transform.SetParent(parent, false);

            RectTransform rect = markObject.GetComponent<RectTransform>();
            rect.anchorMin = healingAnchors[i];
            rect.anchorMax = healingAnchors[i];
            rect.sizeDelta = new Vector2(52f, 52f);
            healingMarkPositions[i] = Vector2.zero;

            Text mark = markObject.GetComponent<Text>();
            mark.text = "+";
            mark.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            mark.fontSize = 44;
            mark.fontStyle = FontStyle.Bold;
            mark.alignment = TextAnchor.MiddleCenter;
            mark.raycastTarget = false;
            mark.color = new Color(0.02f, 0.38f, 0.08f, 0f);
            markObject.SetActive(false);
            healingMarks[i] = mark;
        }
    }

    private Sprite CreateEdgeSprite()
    {
        const int size = 128;
        const int edgeWidth = 36;

        edgeTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        edgeTexture.wrapMode = TextureWrapMode.Clamp;
        edgeTexture.filterMode = FilterMode.Bilinear;

        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                int edge = Mathf.Min(x, y, size - 1 - x, size - 1 - y);
                float strength = Mathf.Clamp01((edgeWidth - edge) / (float)edgeWidth);
                float alpha = strength * strength * 0.9f;
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }
        }

        edgeTexture.SetPixels(pixels);
        edgeTexture.Apply();
        edgeSprite = Sprite.Create(edgeTexture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        return edgeSprite;
    }

    private void OnDestroy()
    {
        if (edgeSprite != null) Destroy(edgeSprite);
        if (edgeTexture != null) Destroy(edgeTexture);
    }
}
