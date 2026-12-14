using UnityEngine;

// Chọn animation nhân vật và căn tư thế tay góc nhìn thứ nhất.
public class PlayerCharacterAnimation : MonoBehaviour
{
    public GameObject characterPrefab;
    public RuntimeAnimatorController baseController;
    public AnimationClip idleClip;
    public AnimationClip runClip;
    public AnimationClip sprintClip;
    public AnimationClip jumpClip;
    public AnimationClip runningJumpClip;
    public AnimationClip fallingClip;
    public AnimationClip pickupClip;
    public AnimationClip attackClip;
    public AnimationClip flashlightAttackClip;
    public AnimationClip flashlightHoldClip;
    private Transform rightUpperArm;
    private Transform rightLowerArm;
    private Transform rightHand;
    private Transform leftHand;
    private float unlockTime;
    private const float unlockDuration = 1.25f;
    private Quaternion flashlightUpperArmRotation;
    private Quaternion flashlightLowerArmRotation;
    private Quaternion flashlightHandRotation;
    private bool hasFlashlightPose;
    private CharacterController movement;
    private PlayerStamina stamina;
    private Animator animator;
    private AnimatorOverrideController animationController;
    private Renderer[] renderers;
    private AnimationClip currentClip;
    private float attackTime;
    private Transform handBone;
    private Transform weaponAnchor;
    private Transform viewCamera;
    private void Awake()
    {
        movement = GetComponent<CharacterController>();
        stamina = GetComponent<PlayerStamina>();
        var oldBody = transform.Find("Cylinder");
        if (oldBody != null)
            oldBody.gameObject.SetActive(false);
        if (characterPrefab == null)
            return;
        var character = transform.Find("PlayerCharacter")?.gameObject;
        if (character == null)
        {
            character = Instantiate(characterPrefab, transform);
            character.name = "PlayerCharacter";
            character.transform.localPosition = Vector3.down * 1.8f;
            character.transform.localScale = Vector3.one * 1.8f;
        }

        animator = character.GetComponent<Animator>();
        renderers = character.GetComponentsInChildren<Renderer>(true);
        var inventory = FindAnyObjectByType<InventoryManager>();
        if (inventory == null || inventory.rightHand == null)
            return;
        weaponAnchor = inventory.rightHand;
    }

    private void Start()
    {
        if (animator == null)
            return;
        if (animator.runtimeAnimatorController == null)
            animator.runtimeAnimatorController = baseController;
        if (animator.runtimeAnimatorController == null)
            return;
        animationController = new AnimatorOverrideController(animator.runtimeAnimatorController);
        animator.runtimeAnimatorController = animationController;
        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        CacheFlashlightPose();
        Play(idleClip);
    }

    private float jumpTime;
    private float pickupTime;
    private void Update()
    {
        if (animationController == null || Time.timeScale == 0f)
            return;
        UpdateHandWeapon();
        bool moving = Cursor.lockState == CursorLockMode.Locked && Mathf.Abs(Input.GetAxisRaw("Horizontal")) + Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.01f;
        bool grounded = movement == null || movement.isGrounded;
        if (TryAttackAnimation() || UpdateActionTimers())
            return;
        if (Input.GetButtonDown("Jump") && grounded && Cursor.lockState == CursorLockMode.Locked)
        {
            var jump = moving && runningJumpClip != null ? runningJumpClip : jumpClip;
            if (jump != null)
            {
                jumpTime = jump.length;
                Play(jump);
                return;
            }
        }

        if (TickTimer(ref jumpTime))
            return;
        bool sprinting = stamina != null ? stamina.IsSprinting : Input.GetKey(KeyCode.LeftShift);
        var next = !grounded && fallingClip != null ? fallingClip : moving ? (sprinting && sprintClip != null ? sprintClip : runClip) : idleClip;
        if (next != currentClip)
            Play(next);
    }

    private bool TryAttackAnimation()
    {
        if (!Input.GetMouseButtonDown(0) || GetHeldWeaponData() == null || attackClip == null || Cursor.lockState != CursorLockMode.Locked || MouseMovement.CursorCapturedThisFrame)
            return false;
        attackTime = attackClip.length;
        Play(attackClip);
        return true;
    }

    private bool UpdateActionTimers()
    {
        if (TickTimer(ref pickupTime))
            return true;
        if (unlockTime > 0f)
        {
            if (currentClip != idleClip)
                Play(idleClip);
            return true;
        }

        return TickTimer(ref attackTime);
    }

    private bool TickTimer(ref float timer)
    {
        if (timer <= 0f)
            return false;
        timer = Mathf.Max(0f, timer - Time.deltaTime);
        return true;
    }

    private void Play(AnimationClip clip)
    {
        if (clip == null)
            return;
        animationController["Idle"] = clip;
        // Giữ nhịp chạy tự nhiên để tay chân vung rõ hơn.
        animator.speed = 1f;
        currentClip = clip;
        animator.Play("Base Layer.Idle", 0, 0f);
    }

    private Transform FindWeaponHand()
    {
        if (animator == null)
            return null;
        if (animator.isHuman)
            return animator.GetBoneTransform(HumanBodyBones.RightHand);
        foreach (Transform bone in animator.GetComponentsInChildren<Transform>(true))
            if (bone.name == "jointItemR" || bone.name == "hand_r")
                return bone;
        return null;
    }

    private void UpdateHandWeapon(bool force = false)
    {
        if (weaponAnchor == null)
            return;
        if (handBone == null)
            handBone = FindWeaponHand();
        if (handBone == null)
            return;
        if (weaponAnchor.parent == handBone && !force)
            return;
        weaponAnchor.SetParent(handBone, false);
        weaponAnchor.localPosition = Vector3.zero;
        Quaternion aimRotation = viewCamera != null ? viewCamera.rotation : transform.rotation;
        weaponAnchor.localRotation = Quaternion.Inverse(handBone.rotation) * aimRotation;
        weaponAnchor.localScale = Vector3.one / Mathf.Max(0.01f, animator.transform.lossyScale.x);
    }

    public void RefreshHeldItem()
    {
        UpdateHandWeapon(true);
    }

    public void PlayUnlock()
    {
        unlockTime = unlockDuration;
        attackTime = 0f;
        if (animator != null && animator.isHuman)
        {
            rightUpperArm = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
            rightLowerArm = animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
            rightHand = animator.GetBoneTransform(HumanBodyBones.RightHand);
        }

        if (animationController != null)
            Play(idleClip);
    }

    private bool IsItemHeld(string namePart)
    {
        if (weaponAnchor == null)
            return false;
        foreach (Transform item in weaponAnchor)
            if (item.gameObject.activeSelf && item.name.IndexOf(namePart, System.StringComparison.OrdinalIgnoreCase) >= 0)
                return true;
        return false;
    }

    private WeaponData GetHeldWeaponData()
    {
        if (weaponAnchor == null)
            return null;
        foreach (Transform item in weaponAnchor)
        {
            if (!item.gameObject.activeSelf || item.name.IndexOf("Key", System.StringComparison.OrdinalIgnoreCase) >= 0)
                continue;
            WeaponData weapon = item.GetComponent<WeaponData>();
            if (weapon != null && weapon.damage > 0)
                return weapon;
        }

        return null;
    }

    private void UpdateUnlockPose()
    {
        if (unlockTime > 0f && animator != null)
        {
            float progress = 1f - unlockTime / unlockDuration;
            float reach = Mathf.Sin(Mathf.Clamp01(progress) * Mathf.PI);
            if (rightUpperArm != null)
                rightUpperArm.localRotation *= Quaternion.Euler(-45f * reach, 0f, -35f * reach);
            if (rightLowerArm != null)
                rightLowerArm.localRotation *= Quaternion.Euler(65f * reach, 0f, 0f);
            if (rightHand != null)
                rightHand.localRotation *= Quaternion.Euler(0f, 0f, 45f * reach);
            unlockTime = Mathf.Max(0f, unlockTime - Time.deltaTime);
        }
    }

    private void UpdateFlashlightPose(bool flashlightHeld)
    {
        if (flashlightHeld && animator != null && animator.isHuman)
        {
            if (rightUpperArm == null)
                rightUpperArm = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
            if (rightLowerArm == null)
                rightLowerArm = animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
            if (rightHand == null)
                rightHand = animator.GetBoneTransform(HumanBodyBones.RightHand);
            rightUpperArm.localRotation = flashlightUpperArmRotation;
            rightLowerArm.localRotation = flashlightLowerArmRotation;
            rightHand.localRotation = flashlightHandRotation;
        }
    }

    private void UpdateHandSway(bool flashlightHeld)
    {
        CharacterController controller = movement;
        bool moving = Mathf.Abs(Input.GetAxisRaw("Horizontal")) + Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.01f;
        if (unlockTime > 0f || pickupTime > 0f || attackTime > 0f || jumpTime > 0f || (controller != null && !controller.isGrounded) || animator == null || !animator.isHuman || viewCamera == null)
            return;
        float cadence = Input.GetKey(KeyCode.LeftShift) ? 9f : 6f;
        float bob = moving ? Mathf.Sin(Time.time * cadence) * 0.025f : Mathf.Sin(Time.time * 2f) * 0.006f;
        float sway = moving ? Mathf.Sin(Time.time * cadence * 0.5f) * 0.018f : 0f;
        if (leftHand == null)
            leftHand = animator.GetBoneTransform(HumanBodyBones.LeftHand);
        if (rightHand == null)
            rightHand = animator.GetBoneTransform(HumanBodyBones.RightHand);
        PoseFirstPersonHand(leftHand, 0.22f + sway, 0.16f + bob, 0.48f);
        if (!flashlightHeld)
            PoseFirstPersonHand(rightHand, 0.78f - sway, 0.16f - bob, 0.48f);
    }

    private void CacheFlashlightPose()
    {
        if (animator == null || !animator.isHuman || flashlightHoldClip == null)
            return;
        flashlightHoldClip.SampleAnimation(animator.gameObject, 0f);
        flashlightUpperArmRotation = animator.GetBoneTransform(HumanBodyBones.RightUpperArm).localRotation;
        flashlightLowerArmRotation = animator.GetBoneTransform(HumanBodyBones.RightLowerArm).localRotation;
        flashlightHandRotation = animator.GetBoneTransform(HumanBodyBones.RightHand).localRotation;
        hasFlashlightPose = true;
    }

    public void SetFirstPerson(Transform camera)
    {
        if (camera == null || animator == null)
            return;
        viewCamera = camera;
        animator.transform.SetParent(camera, false);
        animator.transform.localPosition = new Vector3(0f, -1.60f, 0.65f);
        animator.transform.localRotation = Quaternion.identity;
        animator.transform.localScale = Vector3.one;
        if (animator.isHuman)
        {
            rightUpperArm = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
            rightLowerArm = animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
            rightHand = animator.GetBoneTransform(HumanBodyBones.RightHand);
        }

        if (renderers != null)
        {
            foreach (var item in renderers)
                item.enabled = false;
        }

        handBone = FindWeaponHand();
        if (weaponAnchor != null)
            UpdateHandWeapon(true);
    }

    public void PlayPickup()
    {
        if (pickupClip == null || animationController == null)
            return;
        unlockTime = 0f;
        attackTime = 0f;
        jumpTime = 0f;
        pickupTime = pickupClip.length;
        Play(pickupClip);
    }

    private void PoseFirstPersonHand(Transform hand, float screenX, float screenY, float depth)
    {
        if (viewCamera == null || hand == null)
            return;
        Camera camera = viewCamera.GetComponent<Camera>();
        if (camera == null)
            return;
        hand.position = camera.ViewportToWorldPoint(new Vector3(screenX, screenY, depth));
    }

    private void LateUpdate()
    {
        if (Time.timeScale == 0f)
            return;
        UpdateUnlockPose();
        bool flashlightHeld = hasFlashlightPose && IsItemHeld("Flashlight");
        UpdateFlashlightPose(flashlightHeld);
        UpdateHandSway(flashlightHeld);
    }
}
