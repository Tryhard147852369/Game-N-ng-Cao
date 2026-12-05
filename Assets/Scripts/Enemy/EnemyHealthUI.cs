using UnityEngine;
using UnityEngine.UI;

public sealed class EnemyHealthUI : MonoBehaviour
{
    public Camera viewCamera;
    public Slider healthBar;
    public float viewDistance = 20f;

    private void Start() { Show(null); }

    private void Update()
    {
        if (viewCamera == null || healthBar == null) return;
        if (Time.timeScale == 0) return;

        // Hiện máu của quái đang nằm trước tâm ngắm.
        var ray = viewCamera.ViewportPointToRay(new Vector3(.5f, .5f));
        EnemyHealth enemy = null;
        if (Physics.Raycast(ray, out RaycastHit hit, viewDistance))
            enemy = hit.collider.GetComponentInParent<EnemyHealth>();
        Show(enemy);
    }

    private void Show(EnemyHealth enemy)
    {
        if (healthBar == null) return;
        bool visible = enemy != null && enemy.currentHealth > 0;
        healthBar.gameObject.SetActive(visible);
        if (!visible) return;

        // Dùng lại khung thanh máu, chỉ cập nhật giá trị.
        healthBar.maxValue = enemy.maxHealth;
        healthBar.value = enemy.currentHealth;
    }
}
