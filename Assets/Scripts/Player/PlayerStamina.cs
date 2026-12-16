using UnityEngine;
using UnityEngine.UI;

// Trừ thể lực khi chạy, hồi khi nghỉ và làm chậm lúc kiệt sức.
public sealed class PlayerStamina : MonoBehaviour
{
    public Slider staminaSlider;
    public float maxStamina = 100f;
    public float sprintMultiplier = 1.5f;
    [Header("Exhaustion")]
    [Range(0.1f, 1f)]
    public float exhaustedMovementMultiplier = 0.5f;
    public AudioClip exhaustionBreathClip;
    [Min(0f)]
    public float breathSegmentStart = 0f;
    [Min(0.1f)]
    public float breathSegmentDuration = 2.5f;
    public AudioSource exhaustionBreathSource;
    public float drainRate = 22f, recoveryRate = 18f, recoveryDelay = 1f;
    public float Current { get; private set; }
    public bool IsSprinting { get; private set; }

    private float recoveryTimer;
    private bool breathPlayed;
    private Coroutine breathRoutine;
    private bool exhausted;
    private void Awake()
    {
        Current = maxStamina;
        if (exhaustionBreathSource == null)
            exhaustionBreathSource = GetComponent<AudioSource>();
        RefreshUI();
    }

    public float UpdateSprint(bool requested, float deltaTime)
    {
        if (Time.timeScale == 0 || deltaTime <= 0)
            return exhausted ? exhaustedMovementMultiplier : 1f;
        IsSprinting = requested && !exhausted && Current > 0;
        if (IsSprinting)
        {
            Current = Mathf.Max(0, Current - drainRate * deltaTime);
            recoveryTimer = recoveryDelay;
            if (Current == 0)
            {
                exhausted = true;
                IsSprinting = false;
                GetScreenFlash().ShowExhaustion();
                PlayExhaustionBreath();
            }
        }
        else
            Recover(deltaTime);
        RefreshUI();
        return exhausted ? exhaustedMovementMultiplier : (IsSprinting ? sprintMultiplier : 1f);
    }

    private void Recover(float deltaTime)
    {
        // Hết sức thì chờ hồi ít nhất 25% mới chạy tiếp.
        recoveryTimer = Mathf.Max(0, recoveryTimer - deltaTime);
        if (recoveryTimer > 0)
            return;
        Current = Mathf.Min(maxStamina, Current + recoveryRate * deltaTime);
        if (Current >= maxStamina * .25f)
        {
            if (exhausted)
                GetScreenFlash().HideExhaustion();
            exhausted = false;
            breathPlayed = false;
        }
    }

    private void RefreshUI()
    {
        if (staminaSlider == null)
            return;
        staminaSlider.maxValue = maxStamina;
        staminaSlider.value = Current;
    }

    public void RestoreToFull()
    {
        Current = maxStamina;
        exhausted = false;
        breathPlayed = false;
        recoveryTimer = recoveryDelay;
        StopExhaustionBreath();
        RefreshUI();
    }

    private void PlayExhaustionBreath()
    {
        if (breathPlayed)
            return;
        breathPlayed = true;
        if (exhaustionBreathClip == null || exhaustionBreathSource == null)
            return;
        if (breathRoutine != null)
            StopCoroutine(breathRoutine);
        breathRoutine = StartCoroutine(PlayBreathSegment());
    }

    private System.Collections.IEnumerator PlayBreathSegment()
    {
        exhaustionBreathSource.Stop();
        exhaustionBreathSource.clip = exhaustionBreathClip;
        float start = Mathf.Clamp(breathSegmentStart, 0f, Mathf.Max(0f, exhaustionBreathClip.length - 0.05f));
        float end = Mathf.Min(exhaustionBreathClip.length, start + Mathf.Max(0.1f, breathSegmentDuration));
        float duration = end - start;
        exhaustionBreathSource.time = start;
        exhaustionBreathSource.Play();
        yield return new WaitForSecondsRealtime(duration);
        exhaustionBreathSource.Stop();
        breathRoutine = null;
    }

    public void StopExhaustionBreath()
    {
        if (breathRoutine != null)
        {
            StopCoroutine(breathRoutine);
            breathRoutine = null;
        }

        if (exhaustionBreathSource != null)
            exhaustionBreathSource.Stop();
        PlayerDamageFlash flash = GetComponent<PlayerDamageFlash>();
        if (flash != null)
            flash.HideExhaustion();
    }

    private void OnDisable()
    {
        IsSprinting = false;
        StopExhaustionBreath();
    }

    private PlayerDamageFlash GetScreenFlash()
    {
        var flash = GetComponent<PlayerDamageFlash>();
        return flash != null ? flash : gameObject.AddComponent<PlayerDamageFlash>();
    }
}
