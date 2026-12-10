using System.Collections;

using UnityEngine;

using UnityEngine.EventSystems;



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
            playerStamina = FindObjectOfType<PlayerStamina>();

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

        if (inventoryPanel != null && inventoryPanel.activeSelf) return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;



        if (Input.GetMouseButtonDown(1) && !IsDrinking)

        {

            DrinkWater();

        }

    }



public void DrinkWater()
    {
        if (IsDrinking) return;
        IsDrinking = true;

        InventorySlotUI currentSlot = null;
        if (InventoryManager.Instance != null)
            currentSlot = InventoryManager.Instance.GetCurrentEquippedSlot();

        float drinkDuration = 2.0f;
        if (drinkAnimation != null)
            drinkDuration = Mathf.Max(0.1f, drinkAnimation.holdDuration + drinkAnimation.attackDuration + 0.05f);

        if (InventoryManager.Instance != null && currentSlot != null)
        {
            InventoryManager.Instance.StartConsumeItem(currentSlot, drinkDuration, () =>
            {
                RestoreStaminaToFull();
                IsDrinking = false;
            });
        }

        if (drinkAnimation != null)
        {
            drinkAnimation.PlayDrinkAnimation(
                onReachPeak: () => { },
                onFinishAll: () =>
                {
                    if (InventoryManager.Instance != null)
                        InventoryManager.Instance.FinishConsumeImmediately();
                    else
                    {
                        RestoreStaminaToFull();
                        ConsumeOneItemLocal();
                    }
                });
        }
        else
        {
            StartCoroutine(DrinkRoutineWithoutAnimation(drinkDuration));
        }
    }



    private IEnumerator DrinkRoutineWithoutAnimation(float drinkDuration)

    {

        yield return new WaitForSeconds(drinkDuration);



        if (InventoryManager.Instance != null)

        {

            InventoryManager.Instance.FinishConsumeImmediately();

        }

        else

        {

            RestoreStaminaToFull();

            ConsumeOneItemLocal();

        }

    }



private void RestoreStaminaToFull()
    {
        if (playerStamina != null)
        {
            playerStamina.RestoreToFull();

            PlayerDamageFlash flash = playerStamina.GetComponent<PlayerDamageFlash>();
            if (flash == null) flash = playerStamina.gameObject.AddComponent<PlayerDamageFlash>();
            flash.FlashManaRestore();
        }

        if (manaRestoreSound != null)
        {
            AudioSource.PlayClipAtPoint(manaRestoreSound, transform.position);
        }
    }



    private void ConsumeOneItemLocal()

    {

        IsDrinking = false;



        if (InventoryManager.Instance != null)

        {

            InventorySlotUI currentSlot = InventoryManager.Instance.GetCurrentEquippedSlot();

            if (currentSlot != null)

            {

                currentSlot.DeductCount(1);

            }

        }

    }



    private void OnDisable()

    {

        IsDrinking = false;

    }





}
