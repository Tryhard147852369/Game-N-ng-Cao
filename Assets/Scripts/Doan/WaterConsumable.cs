using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

// Điều khiển uống nước và hồi đầy thể lực.
public class WaterConsumable : MonoBehaviour
{
    [Header("--- KẾT NỐI UI KHO ĐỒ ---")]
    public GameObject inventoryPanel;
    [Header("--- KẾT NỐI HỆ THỐNG ---")]
    public AudioClip manaRestoreSound;
    public PlayerStamina playerStamina;
    public DrinkAnimation drinkAnimation;
    public bool IsDrinking { get; private set; } = false;

    private void Start()
    {
        if (drinkAnimation == null)
            drinkAnimation = GetComponent<DrinkAnimation>();
        if (playerStamina == null)
            playerStamina = FindAnyObjectByType<PlayerStamina>();
    }

    private void OnEnable()
    {
        IsDrinking = false;
        if (drinkAnimation != null)
        {
            drinkAnimation.ResetToOriginalPosition();
            drinkAnimation.StopWaterEffect();
        }
    }

    private void Update()
    {
        if (Time.timeScale == 0f || Cursor.lockState != CursorLockMode.Locked)
            return;
        if (inventoryPanel != null && inventoryPanel.activeSelf)
            return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;
        if (Input.GetMouseButtonDown(1) && !IsDrinking)
        {
            DrinkWater();
        }
    }

    public void DrinkWater()
    {
        if (IsDrinking || Time.timeScale == 0f)
            return;
        var inventory = InventoryManager.Instance;
        var slot = inventory != null ? inventory.GetCurrentEquippedSlot() : null;
        if (inventory != null && (slot == null || slot.item == null))
            return;
        IsDrinking = true;
        float duration = drinkAnimation == null ? 2f : Mathf.Max(0.1f, drinkAnimation.holdDuration + drinkAnimation.attackDuration + 0.05f);
        if (inventory != null)
            inventory.StartConsumeItem(slot, duration, ApplyAndStopDrinking);
        if (drinkAnimation != null)
            drinkAnimation.PlayDrinkAnimation(null, FinishDrinking);
        else
            StartCoroutine(DrinkRoutineWithoutAnimation(duration));
    }

    private void FinishDrinking()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.FinishConsumeImmediately();
        else
            ApplyAndStopDrinking();
    }

    private void ApplyAndStopDrinking()
    {
        ApplyEffect();
        IsDrinking = false;
    }

    private IEnumerator DrinkRoutineWithoutAnimation(float duration)
    {
        yield return new WaitForSeconds(duration);
        FinishDrinking();
    }

    public void ApplyEffect()
    {
        if (playerStamina == null)
            playerStamina = FindAnyObjectByType<PlayerStamina>();
        if (playerStamina != null)
        {
            playerStamina.RestoreToFull();
            PlayerDamageFlash flash = playerStamina.GetComponent<PlayerDamageFlash>();
            if (flash == null)
                flash = playerStamina.gameObject.AddComponent<PlayerDamageFlash>();
            flash.FlashManaRestore();
        }

        if (manaRestoreSound != null)
        {
            AudioSource.PlayClipAtPoint(manaRestoreSound, transform.position);
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        IsDrinking = false;
    }
}
