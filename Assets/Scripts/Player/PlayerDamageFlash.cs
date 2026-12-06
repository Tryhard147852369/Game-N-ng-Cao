using UnityEngine;
using UnityEngine.UI;

// Tạo viền đỏ nháy nhanh khi Player bị mất máu.
public class PlayerDamageFlash : MonoBehaviour
{
    private const float flashDuration = 0.32f;
    private const float maxAlpha = 0.72f;

    private Image overlayImage;
    private Texture2D edgeTexture;
    private Sprite edgeSprite;
    private float flashTimer;

    private void Awake()
    {
        CreateOverlay();
    }

    private void Update()
    {
        if (flashTimer <= 0f) return;

        flashTimer -= Time.unscaledDeltaTime;
        float fade = Mathf.Clamp01(flashTimer / flashDuration);
        overlayImage.color = new Color(1f, 1f, 1f, maxAlpha * fade);
    }

    public void Flash()
    {
        if (overlayImage == null) CreateOverlay();

        flashTimer = flashDuration;
        overlayImage.color = new Color(1f, 1f, 1f, maxAlpha);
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
                pixels[y * size + x] = new Color(1f, 0.02f, 0.02f, alpha);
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