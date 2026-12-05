using UnityEngine;
using UnityEngine.UI;

public sealed class PlayerStamina : MonoBehaviour
{
    public Slider staminaSlider;
    public float maxStamina = 100f;
    public float sprintMultiplier = 1.5f;
    public float drainRate = 22f, recoveryRate = 18f, recoveryDelay = 1f;
    public float Current { get; private set; }
    public bool IsSprinting { get; private set; }
    private float recoveryTimer;
    private bool exhausted;

    private void Awake() { Current = maxStamina; RefreshUI(); }

    public float UpdateSprint(bool requested, float deltaTime)
    {
        if (Time.timeScale == 0 || deltaTime <= 0) return 1f;
        IsSprinting = requested && !exhausted && Current > 0;
        if (IsSprinting)
        {
            Current = Mathf.Max(0, Current - drainRate * deltaTime);
            recoveryTimer = recoveryDelay;
            if (Current == 0) { exhausted = true; IsSprinting = false; }
        }
        else Recover(deltaTime);
        RefreshUI();
        return IsSprinting ? sprintMultiplier : 1f;
    }

    private void Recover(float deltaTime)
    {
        // Hết sức thì chờ hồi ít nhất 25% mới chạy tiếp.
        recoveryTimer = Mathf.Max(0, recoveryTimer - deltaTime);
        if (recoveryTimer > 0) return;
        Current = Mathf.Min(maxStamina, Current + recoveryRate * deltaTime);
        if (Current >= maxStamina * .25f) exhausted = false;
    }

    private void RefreshUI()
    {
        if (staminaSlider == null) return;
        staminaSlider.maxValue = maxStamina;
        staminaSlider.value = Current;
    }
}
