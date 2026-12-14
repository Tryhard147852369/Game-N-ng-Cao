using UnityEngine;
using UnityEngine.UI;

// Hiện thanh máu của quái đầu tiên dưới tâm ngắm.
public sealed class EnemyHealthUI : MonoBehaviour
{
    public Camera viewCamera;
    public Slider healthBar;
    public float viewDistance = 20f;
    private void Start()
    {
        if (viewCamera == null)
            viewCamera = Camera.main;
        Show(null, null);
    }

    private void Update()
    {
        if (viewCamera == null || healthBar == null)
            return;
        if (Time.timeScale == 0)
            return;
        var ray = viewCamera.ViewportPointToRay(new Vector3(.5f, .5f));
        var hits = Physics.RaycastAll(ray, viewDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
        Transform player = viewCamera.transform.root;
        foreach (var hit in hits)
        {
            if (hit.transform == player || hit.transform.IsChildOf(player))
                continue;
            EnemyHealth enemy = hit.collider.GetComponentInParent<EnemyHealth>();
            NewEnemyHealth boss = hit.collider.GetComponentInParent<NewEnemyHealth>();
            if (enemy != null || boss != null)
            {
                Show(enemy, boss);
                return;
            }

            break;
        }

        Show(null, null);
    }

    private void Show(EnemyHealth enemy, NewEnemyHealth boss)
    {
        if (healthBar == null)
            return;
        float current = enemy != null ? enemy.currentHealth : boss != null ? boss.currentHealth : 0f;
        float maximum = enemy != null ? enemy.maxHealth : boss != null ? boss.maxHealth : 0f;
        bool visible = current > 0f;
        healthBar.gameObject.SetActive(visible);
        if (!visible)
            return;
        healthBar.maxValue = maximum;
        healthBar.value = current;
    }
}
