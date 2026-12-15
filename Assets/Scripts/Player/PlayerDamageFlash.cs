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
    private static readonly Vector2[] fatigueFootAnchors =
    {
        new Vector2(0.06f, 0.22f), new Vector2(0.12f, 0.27f),
        new Vector2(0.06f, 0.72f), new Vector2(0.12f, 0.77f),
        new Vector2(0.30f, 0.93f), new Vector2(0.36f, 0.89f),
        new Vector2(0.64f, 0.93f), new Vector2(0.70f, 0.89f),
        new Vector2(0.88f, 0.72f), new Vector2(0.94f, 0.67f),
        new Vector2(0.88f, 0.22f), new Vector2(0.94f, 0.27f)
    };
    
private GameObject overlayCanvas;
    private Image exhaustionEdge;
    private Image[] fatigueFootprints;
    private Texture2D fatigueFootTexture;
    private Sprite fatigueFootSprite;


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
        if (exhaustionEdge != null)
            exhaustionEdge.gameObject.SetActive(true);
        if (fatigueFootprints == null)
            return;
        foreach (Image footprint in fatigueFootprints)
            if (footprint != null)
                footprint.gameObject.SetActive(true);
    }

public void HideExhaustion()
    {
        if (exhaustionEdge != null)
            exhaustionEdge.gameObject.SetActive(false);
        if (fatigueFootprints == null)
            return;
        foreach (Image footprint in fatigueFootprints)
            if (footprint != null)
                footprint.gameObject.SetActive(false);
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
        exhaustionEdge.color = new Color(0f, 0f, 0f, 0.85f);
        exhaustionEdge.raycastTarget = false;
        edgeObject.SetActive(false);
        CreateFatigueFootprints(parent);
    }

    
private void CreateFatigueFootprints(Transform parent)
    {
        const int textureWidth = 96;
        const int textureHeight = 144;
        fatigueFootTexture = new Texture2D(textureWidth, textureHeight, TextureFormat.RGBA32, false);
        fatigueFootTexture.wrapMode = TextureWrapMode.Clamp;
        fatigueFootTexture.filterMode = FilterMode.Bilinear;
        Color[] pixels = new Color[textureWidth * textureHeight];

        for (int y = 0; y < textureHeight; y++)
        {
            for (int x = 0; x < textureWidth; x++)
            {
                float px = x / (float)(textureWidth - 1);
                float py = y / (float)(textureHeight - 1);
                float center = py > 0.32f && py < 0.56f ? 0.525f : 0.5f;
                float edge = (GetSoleHalfWidth(py) - Mathf.Abs(px - center)) * textureWidth;
                float body = Mathf.SmoothStep(0f, 1f, edge / 2f);
                body *= Mathf.SmoothStep(0f, 1f, py * textureHeight / 3f);
                body *= Mathf.SmoothStep(0f, 1f, (0.80f - py) * textureHeight / 3f);

                float toes = FootEllipseAlpha(px, py, 0.30f, 0.84f, 0.075f, 0.085f)
                    + FootEllipseAlpha(px, py, 0.43f, 0.87f, 0.052f, 0.095f)
                    + FootEllipseAlpha(px, py, 0.54f, 0.88f, 0.048f, 0.095f)
                    + FootEllipseAlpha(px, py, 0.65f, 0.86f, 0.045f, 0.09f)
                    + FootEllipseAlpha(px, py, 0.75f, 0.82f, 0.04f, 0.075f);
                float alpha = Mathf.Max(body, Mathf.Clamp01(toes));
                float pressure = Mathf.Max(
                    FootEllipseAlpha(px, py, 0.5f, 0.16f, 0.12f, 0.08f),
                    FootEllipseAlpha(px, py, 0.5f, 0.66f, 0.17f, 0.07f));
                alpha *= 0.72f + pressure * 0.28f;
                float tone = 0.94f - pressure * 0.12f;
                pixels[y * textureWidth + x] = new Color(tone, tone, tone, Mathf.Clamp01(alpha));
            }
        }

        fatigueFootTexture.SetPixels(pixels);
        fatigueFootTexture.Apply();
        fatigueFootSprite = Sprite.Create(fatigueFootTexture, new Rect(0, 0, textureWidth, textureHeight), new Vector2(0.5f, 0.5f));
        fatigueFootprints = new Image[fatigueFootAnchors.Length];
        for (int i = 0; i < fatigueFootprints.Length; i++)
        {
            GameObject markObject = new GameObject("Fatigue Footprint " + i, typeof(RectTransform), typeof(Image));
            markObject.transform.SetParent(parent, false);
            RectTransform markRect = markObject.GetComponent<RectTransform>();
            markRect.anchorMin = fatigueFootAnchors[i];
            markRect.anchorMax = fatigueFootAnchors[i];
            markRect.sizeDelta = new Vector2(72f, 108f);
            markRect.localScale = new Vector3(i % 2 == 0 ? 1f : -1f, 1f, 1f);
            markRect.localEulerAngles = new Vector3(0f, 0f, i % 2 == 0 ? -12f : 12f);
            Image mark = markObject.GetComponent<Image>();
            mark.sprite = fatigueFootSprite;
            float shade = 0.38f + (i % 3) * 0.035f;
            mark.color = new Color(shade, shade, shade, 0.82f);
            mark.raycastTarget = false;
            markObject.SetActive(false);
            fatigueFootprints[i] = mark;
        }
    }

    private float FootEllipseAlpha(float x, float y, float centerX, float centerY, float radiusX, float radiusY)
    {
        float dx = (x - centerX) / radiusX;
        float dy = (y - centerY) / radiusY;
        float distance = Mathf.Sqrt(dx * dx + dy * dy);
        float edge = Mathf.InverseLerp(1f, 1.12f, distance);
        return 1f - Mathf.SmoothStep(0f, 1f, edge);
    }

    private float GetSoleHalfWidth(float y)
    {
        if (y < 0f || y > 0.80f)
            return 0f;
        if (y < 0.08f) return Mathf.Lerp(0.045f, 0.12f, y / 0.08f);
        if (y < 0.18f) return Mathf.Lerp(0.12f, 0.17f, (y - 0.08f) / 0.10f);
        if (y < 0.30f) return Mathf.Lerp(0.17f, 0.15f, (y - 0.18f) / 0.12f);
        if (y < 0.43f) return Mathf.Lerp(0.15f, 0.115f, (y - 0.30f) / 0.13f);
        if (y < 0.52f) return 0.115f;
        if (y < 0.62f) return Mathf.Lerp(0.115f, 0.19f, (y - 0.52f) / 0.10f);
        if (y < 0.73f) return Mathf.Lerp(0.19f, 0.22f, (y - 0.62f) / 0.11f);
        return Mathf.Lerp(0.22f, 0.18f, (y - 0.73f) / 0.07f);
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
        if (fatigueFootSprite != null)
            Destroy(fatigueFootSprite);
        if (fatigueFootTexture != null)
            Destroy(fatigueFootTexture);
    }
}
