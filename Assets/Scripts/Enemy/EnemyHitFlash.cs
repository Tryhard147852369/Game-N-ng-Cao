using System.Collections.Generic;
using UnityEngine;

// Làm vật liệu quái chuyển đỏ ngắn lúc nhận sát thương.
public class EnemyHitFlash : MonoBehaviour
{
    private struct FlashMaterial
    {
        public Material material;
        public string colorProperty;
        public Color originalColor;
    }

    private readonly List<FlashMaterial> materials = new List<FlashMaterial>();
    private float flashTime;
    private void Awake()
    {
        CacheMaterials();
    }

    private void Update()
    {
        if (flashTime <= 0f)
            return;
        flashTime -= Time.unscaledDeltaTime;
        if (flashTime <= 0f)
            RestoreColors();
    }

    public void Play()
    {
        if (materials.Count == 0)
            CacheMaterials();
        flashTime = 0.18f;
        foreach (FlashMaterial item in materials)
        {
            Color redTint = new Color(1f, 0.04f, 0.04f, item.originalColor.a);
            item.material.SetColor(item.colorProperty, Color.Lerp(item.originalColor, redTint, 0.65f));
        }
    }

    private void CacheMaterials()
    {
        materials.Clear();
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
        foreach (Renderer targetRenderer in renderers)
        {
            foreach (Material material in targetRenderer.materials)
            {
                if (material == null)
                    continue;
                string property = material.HasProperty("_BaseColor") ? "_BaseColor" : material.HasProperty("_Color") ? "_Color" : null;
                if (property == null)
                    continue;
                materials.Add(new FlashMaterial { material = material, colorProperty = property, originalColor = material.GetColor(property) });
            }
        }
    }

    private void RestoreColors()
    {
        foreach (FlashMaterial item in materials)
        {
            if (item.material != null)
                item.material.SetColor(item.colorProperty, item.originalColor);
        }
    }

    private void OnDisable()
    {
        RestoreColors();
        flashTime = 0f;
    }
}
