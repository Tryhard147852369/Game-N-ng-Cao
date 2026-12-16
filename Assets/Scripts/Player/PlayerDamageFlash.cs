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
        new Vector2(0.10f, 0.30f),
        new Vector2(0.08f, 0.52f),
        new Vector2(0.16f, 0.78f),
        new Vector2(0.34f, 0.90f),
        new Vector2(0.66f, 0.90f),
        new Vector2(0.84f, 0.78f),
        new Vector2(0.92f, 0.52f),
        new Vector2(0.90f, 0.30f)
    };
    private static readonly Vector2[] manaDropAnchors =
    {
        new Vector2(0.12f, 0.32f),
        new Vector2(0.08f, 0.56f),
        new Vector2(0.22f, 0.84f),
        new Vector2(0.43f, 0.93f),
        new Vector2(0.70f, 0.91f),
        new Vector2(0.90f, 0.76f),
        new Vector2(0.93f, 0.48f),
        new Vector2(0.84f, 0.22f)
    };
    private GameObject overlayCanvas;
    private Image exhaustionEdge;
    private bool exhausted;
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
    private Image[] manaDrops;
    private Vector2[] manaDropPositions;
    private float manaDropTimer;
    private Texture2D manaDropTexture;
    private Sprite manaDropSprite;
    private void Awake()
    {
        CreateOverlay();
    }

    private void Update()
    {
        UpdateExhaustion();
        UpdateScreenEdge();
        UpdateHealingMarks();
        UpdateManaDrops();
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

    public void FlashManaRestore()
    {
        ShowEdge(new Color(0.04f, 0.38f, 1f), healingFlashDuration, healingFlashAlpha);
        manaDropTimer = healingFlashDuration;
        for (int i = 0; i < manaDrops.Length; i++)
        {
            manaDrops[i].gameObject.SetActive(true);
            manaDrops[i].rectTransform.anchoredPosition = manaDropPositions[i];
            manaDrops[i].color = new Color(0.01f, 0.12f, 0.58f, 1f);
        }
    }

    public void ShowExhaustion()
    {
        exhausted = true;
    }

    public void HideExhaustion()
    {
        exhausted = false;
    }

    private void ShowEdge(Color color, float duration, float alpha)
    {
        if (overlayImage == null)
            CreateOverlay();
        flashColor = color;
        activeFlashDuration = duration;
        activeFlashAlpha = alpha;
        flashTimer = duration;
        overlayImage.color = new Color(color.r, color.g, color.b, alpha);
    }

    private void UpdateScreenEdge()
    {
        if (flashTimer <= 0f)
            return;
        flashTimer = Mathf.Max(0f, flashTimer - Time.unscaledDeltaTime);
        Color color = flashColor;
        color.a = activeFlashAlpha * Mathf.Clamp01(flashTimer / activeFlashDuration);
        overlayImage.color = color;
    }

    private void UpdateHealingMarks()
    {
        if (healingTimer <= 0f)
            return;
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

    private void UpdateManaDrops()
    {
        if (manaDropTimer <= 0f)
            return;
        manaDropTimer = Mathf.Max(0f, manaDropTimer - Time.unscaledDeltaTime);
        float fade = Mathf.Clamp01(manaDropTimer / healingFlashDuration);
        float rise = (1f - fade) * 30f;
        for (int i = 0; i < manaDrops.Length; i++)
        {
            Color color = manaDrops[i].color;
            color.a = fade;
            manaDrops[i].color = color;
            manaDrops[i].rectTransform.anchoredPosition = manaDropPositions[i] + Vector2.up * rise;
            manaDrops[i].gameObject.SetActive(manaDropTimer > 0f);
        }
    }

    private void CreateOverlay()
    {
        GameObject canvasObject = new GameObject("Player Damage Flash", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        overlayCanvas = canvasObject;
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;
        canvas.sortingOrder = 32000;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        edgeSprite = CreateEdgeSprite();
        CreateExhaustionOverlay(canvasObject.transform);
        GameObject imageObject = new GameObject("Red Screen Edges", typeof(RectTransform), typeof(Image));
        imageObject.transform.SetParent(canvasObject.transform, false);
        RectTransform rect = imageObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        overlayImage = imageObject.GetComponent<Image>();
        overlayImage.sprite = edgeSprite;
        overlayImage.raycastTarget = false;
        overlayImage.color = new Color(1f, 1f, 1f, 0f);
        CreateHealingMarks(canvasObject.transform);
        CreateManaDrops(canvasObject.transform);
    }

    private void CreateExhaustionOverlay(Transform parent)
    {
        GameObject edgeObject = new GameObject("Black Fatigue Edges", typeof(RectTransform), typeof(Image));
        edgeObject.transform.SetParent(parent, false);
        edgeObject.transform.SetAsFirstSibling();
        RectTransform rect = edgeObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        exhaustionEdge = edgeObject.GetComponent<Image>();
        exhaustionEdge.sprite = edgeSprite;
        exhaustionEdge.color = new Color(0f, 0f, 0f, 0f);
        exhaustionEdge.raycastTarget = false;
        edgeObject.SetActive(false);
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

    private void CreateManaDrops(Transform parent)
    {
        manaDrops = new Image[manaDropAnchors.Length];
        manaDropPositions = new Vector2[manaDropAnchors.Length];
        manaDropSprite = CreateManaDropSprite();
        for (int i = 0; i < manaDrops.Length; i++)
        {
            GameObject dropObject = new GameObject("Mana Drop " + i, typeof(RectTransform), typeof(Image));
            dropObject.transform.SetParent(parent, false);
            RectTransform rect = dropObject.GetComponent<RectTransform>();
            rect.anchorMin = manaDropAnchors[i];
            rect.anchorMax = manaDropAnchors[i];
            rect.sizeDelta = new Vector2(24f, 34f);
            manaDropPositions[i] = Vector2.zero;
            Image drop = dropObject.GetComponent<Image>();
            drop.sprite = manaDropSprite;
            drop.raycastTarget = false;
            drop.color = new Color(0.01f, 0.12f, 0.58f, 0f);
            dropObject.SetActive(false);
            manaDrops[i] = drop;
        }
    }

    private Sprite CreateManaDropSprite()
    {
        const int size = 48;
        manaDropTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        manaDropTexture.wrapMode = TextureWrapMode.Clamp;
        manaDropTexture.filterMode = FilterMode.Bilinear;
        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            float height = y / (float)(size - 1);
            float halfWidth = height < 0.4f ? 0.23f + 0.15f * Mathf.Sin(height / 0.4f * Mathf.PI * 0.5f) : 0.38f * (1f - height) / 0.6f;
            for (int x = 0; x < size; x++)
            {
                float distance = Mathf.Abs(x / (float)(size - 1) - 0.5f);
                float alpha = Mathf.Clamp01((halfWidth - distance) * size * 2f);
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }
        }

        manaDropTexture.SetPixels(pixels);
        manaDropTexture.Apply();
        return Sprite.Create(manaDropTexture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    private void OnDestroy()
    {
        if (overlayCanvas != null)
            Destroy(overlayCanvas);
        if (edgeSprite != null)
            Destroy(edgeSprite);
        if (edgeTexture != null)
            Destroy(edgeTexture);
        if (manaDropSprite != null)
            Destroy(manaDropSprite);
        if (manaDropTexture != null)
            Destroy(manaDropTexture);
    }

    // Viền chỉ ở mép màn hình và mờ dần, không che tâm ngắm.
    private void UpdateExhaustion()
    {
        if (exhaustionEdge == null || Time.timeScale == 0f)
            return;
        Color tint = exhaustionEdge.color;
        tint.a = Mathf.MoveTowards(tint.a, exhausted ? 0.28f : 0f, Time.deltaTime * 0.7f);
        exhaustionEdge.color = tint;
        exhaustionEdge.gameObject.SetActive(tint.a > 0f || exhausted);
    }
}
