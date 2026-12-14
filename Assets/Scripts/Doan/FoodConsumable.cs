using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

// Điều khiển ăn thức ăn và hồi máu sau khi hoàn tất.
public class FoodConsumable : MonoBehaviour
{
    [Header("--- KẾT NỐI UI KHO ĐỒ ---")]
    public GameObject inventoryPanel;
    [Header("--- CẤU HÌNH HỒI MÁU ---")]
    public float healAmount = 10f;
    public float eatDuration = 2.0f;
    [Header("--- HIỆU ỨNG VỤN THỨC ĂN (PARTICLE SYSTEM) ---")]
    public ParticleSystem foodParticles;
    [Header("--- CẤU HÌNH ÂM THANH (AUDIO) ---")]
    public AudioSource audioSource;
    public AudioClip healingSound;
    public AudioClip eatSound;
    [Tooltip("Thời gian trễ (giây) trước khi phát âm thanh tính từ lúc bấm ăn. Để 0 nếu muốn phát ngay.")]
    public float audioStartDelay = 0f;
    [Tooltip("Mốc thời gian BẮT ĐẦU phát trong file audio (giây). Để 0 nếu muốn phát từ đầu.")]
    public float audioStartTime = 0f;
    [Tooltip("Mốc thời gian KẾT THÚC phát trong file audio (giây). Để 0 nếu muốn phát đến hết file.")]
    public float audioEndTime = 0f;
    [Header("--- KẾT NỐI HỆ THỐNG ---")]
    public PlayerHealth playerHealth;
    public DrinkAnimation drinkAnimation;
    public bool IsEating { get; private set; } = false;

    private Coroutine eatAudioRoutine;
    private bool heldInHand;
    private Vector3 heldLocalPosition;
    private Quaternion heldLocalRotation;
    private void Awake()
    {
        heldInHand = transform.parent != null && transform.parent.name == "RightHand";
        heldLocalPosition = transform.localPosition;
        heldLocalRotation = transform.localRotation;
    }

    private void Start()
    {
        if (drinkAnimation == null)
            drinkAnimation = GetComponent<DrinkAnimation>();
        if (playerHealth == null)
            playerHealth = FindAnyObjectByType<PlayerHealth>();
        if (foodParticles == null)
            foodParticles = GetComponentInChildren<ParticleSystem>(true);
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        IsEating = false;
        StopFoodEffect();
        StopEatSound();
        if (heldInHand)
        {
            transform.localPosition = heldLocalPosition;
            transform.localRotation = heldLocalRotation;
        }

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
        if (Input.GetMouseButtonDown(1) && !IsEating)
        {
            EatFood();
        }
    }

    public void EatFood()
    {
        if (IsEating || Time.timeScale == 0f)
            return;
        var inventory = InventoryManager.Instance;
        var slot = inventory != null ? inventory.GetCurrentEquippedSlot() : null;
        if (inventory != null && (slot == null || slot.item == null))
            return;
        IsEating = true;
        PlayEatSound();
        if (inventory != null)
        {
            float duration = eatDuration + (drinkAnimation != null ? drinkAnimation.attackDuration + 0.05f : 0f);
            inventory.StartConsumeItem(slot, duration, ApplyAndStopEating);
        }

        if (drinkAnimation == null)
            StartCoroutine(EatRoutineWithoutAnimation());
        else
        {
            drinkAnimation.holdDuration = eatDuration;
            drinkAnimation.PlayDrinkAnimation(PlayFoodEffect, FinishEating);
        }
    }

    private void FinishEating()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.FinishConsumeImmediately();
        else
            ApplyAndStopEating();
    }

    private void ApplyAndStopEating()
    {
        ApplyEffect();
        StopFoodEffect();
        StopEatSound();
        IsEating = false;
    }

    private IEnumerator EatRoutineWithoutAnimation()
    {
        PlayFoodEffect();
        yield return new WaitForSeconds(eatDuration);
        FinishEating();
    }

#region AUDIO CONTROL
    public void PlayEatSound()
    {
        if (eatAudioRoutine != null)
            StopCoroutine(eatAudioRoutine);
        eatAudioRoutine = StartCoroutine(PlayAudioCustomRangeRoutine());
    }

    public void StopEatSound()
    {
        if (eatAudioRoutine != null)
        {
            StopCoroutine(eatAudioRoutine);
            eatAudioRoutine = null;
        }

        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }

    private IEnumerator PlayAudioCustomRangeRoutine()
    {
        yield return GameSoundEffects.PlayRange(audioSource, eatSound, audioStartDelay, audioStartTime, audioEndTime);
    }

#endregion
    // Có thể gọi khi model chưa được bật lần đầu (dùng đồ từ Balo).
    public void ApplyEffect()
    {
        if (playerHealth == null)
            playerHealth = FindAnyObjectByType<PlayerHealth>();
        if (playerHealth != null)
            playerHealth.Heal(healAmount);
        if (healingSound != null)
            AudioSource.PlayClipAtPoint(healingSound, transform.position);
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        StopFoodEffect();
        StopEatSound();
        IsEating = false;
    }

    private void PlayFoodEffect()
    {
        if (foodParticles != null)
        {
            foodParticles.gameObject.SetActive(true);
            foodParticles.Play();
        }
    }

    private void StopFoodEffect()
    {
        if (foodParticles != null)
        {
            foodParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }
}
