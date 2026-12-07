using UnityEngine;

public class PlayerCharacterAnimation : MonoBehaviour
{
    public GameObject characterPrefab;
    public RuntimeAnimatorController baseController;

    public AnimationClip idleClip;
    public AnimationClip runClip;
    public AnimationClip sprintClip;
    public AnimationClip attackClip;
    public AnimationClip flashlightAttackClip;
    public AnimationClip flashlightHoldClip;

    private Transform rightUpperArm;
    private Transform rightLowerArm;
    private Transform rightHand;
    private float unlockTime;
    private const float unlockDuration = 1.25f;


    private Quaternion flashlightUpperArmRotation;
    private Quaternion flashlightLowerArmRotation;
    private Quaternion flashlightHandRotation;
    private bool hasFlashlightPose;
    private Animator animator;
    private AnimatorOverrideController animationController;
    private Renderer[] renderers;
    private AnimationClip currentClip;
    private float attackTime;
    private Transform weaponAnchor;
    private Transform firstPersonWeaponParent;
    private Vector3 firstPersonWeaponPosition;
    private Quaternion firstPersonWeaponRotation;
    private Vector3 firstPersonWeaponScale;
    private Transform handBone;
    
    private Vector3 attachedWeaponPosition;
    private Quaternion attachedWeaponRotation;
    private Vector3 attachedWeaponScale;
    
    private bool weaponPoseIsThirdPerson;
private bool hasSavedWeaponPose;
private Transform attachedWeapon;
    private bool thirdPerson;
    private Transform viewCamera;

private void Awake()
{
    // Hide the old scene model, but keep the weapon attached to the camera.
    var camera = GetComponentInChildren<Camera>();
    foreach (var item in GetComponentsInChildren<Renderer>(true))
        if (camera == null || (item.transform != camera.transform && !item.transform.IsChildOf(camera.transform)))
            item.enabled = false;

    if (characterPrefab == null) return;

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

    var inventory = FindObjectOfType<InventoryManager>();
    if (inventory != null && inventory.rightHand != null)
    {
        weaponAnchor = inventory.rightHand;
        firstPersonWeaponParent = weaponAnchor.parent;
        firstPersonWeaponPosition = weaponAnchor.localPosition;
        firstPersonWeaponRotation = weaponAnchor.localRotation;
        firstPersonWeaponScale = weaponAnchor.localScale;
    }
}

private void Start()
    {
        if (animator == null) return;
        if (animator.runtimeAnimatorController == null)
            animator.runtimeAnimatorController = baseController;
        if (animator.runtimeAnimatorController == null) return;

        animationController = new AnimatorOverrideController(animator.runtimeAnimatorController);
        animator.runtimeAnimatorController = animationController;
        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        CacheFlashlightPose();
        Play(idleClip);
    }

private void Update()
    {
        if (animationController == null) return;
        UpdateHandWeapon();

        if (Input.GetMouseButtonDown(0) && GetHeldWeaponData() != null &&
            Cursor.lockState == CursorLockMode.Locked && Time.timeScale > 0f && attackClip != null)
        {
            attackTime = attackClip.length;
            Play(attackClip);
            return;
        }

        if (unlockTime > 0f)
        {
            if (currentClip != idleClip) Play(idleClip);
            return;
        }

        if (attackTime > 0f)
        {
            attackTime -= Time.deltaTime;
            return;
        }

        bool moving = Mathf.Abs(Input.GetAxisRaw("Horizontal")) +
                      Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.01f;
        var nextClip = moving
            ? (Input.GetKey(KeyCode.LeftShift) && sprintClip != null ? sprintClip : runClip)
            : idleClip;
        if (nextClip != currentClip) Play(nextClip);
    }

    private void Play(AnimationClip clip)
    {
        if (clip == null) return;
        animationController["Idle"] = clip;
        // Giữ nhịp chạy tự nhiên để tay chân vung rõ hơn.
        animator.speed = 1f;
        currentClip = clip;
        animator.Play("Base Layer.Idle", 0, 0f);
    }

public void SetView(bool isThirdPerson, Transform camera)
    {
        viewCamera = camera;
        thirdPerson = isThirdPerson;


        if (animator != null)
        {
            animator.transform.localScale = Vector3.one * (isThirdPerson ? 1.8f : 1.0f);
            float modelHeight = isThirdPerson ? -1.8f : -1.35f;
            animator.transform.localPosition = Vector3.up * modelHeight +
                (isThirdPerson ? Vector3.zero : Vector3.forward * 1.4f);
        }

        if (renderers != null)
        {
            foreach (var item in renderers)
                item.enabled = isThirdPerson || IsFirstPersonArmPart(item.gameObject.name);
        }

        handBone = FindWeaponHand();
        if (weaponAnchor != null) UpdateHandWeapon(true);
    }

    private Transform FindWeaponHand()
    {
        if (animator == null) return null;
        if (animator.isHuman) return animator.GetBoneTransform(HumanBodyBones.RightHand);

        foreach (Transform bone in animator.GetComponentsInChildren<Transform>(true))
            if (bone.name == "jointItemR" || bone.name == "hand_r") return bone;

        return null;
    }

private void UpdateHandWeapon(bool force = false)
    {
        if (weaponAnchor == null) return;
        if (handBone == null) handBone = FindWeaponHand();
        if (handBone == null) return;

        Transform held = null;
        foreach (Transform item in weaponAnchor)
            if (item.gameObject.activeSelf) { held = item; break; }

        bool newWeapon = held != attachedWeapon || weaponPoseIsThirdPerson != thirdPerson;
        if (newWeapon)
        {
            RestoreAttachedWeaponPose();
            attachedWeapon = held;
            if (held != null) SaveWeaponPose(held, thirdPerson);
        }

        if (weaponAnchor.parent != handBone || force || newWeapon)
        {
            weaponAnchor.SetParent(handBone, false);
            weaponAnchor.localPosition = Vector3.zero;
            Quaternion aimRotation = viewCamera != null ? viewCamera.rotation : transform.rotation;
            weaponAnchor.localRotation = Quaternion.Inverse(handBone.rotation) * aimRotation;
            weaponAnchor.localScale = Vector3.one /
                Mathf.Max(0.01f, animator.transform.lossyScale.x);
        }

        if (held == null) return;

        WeaponSwing swing = held.GetComponent<WeaponSwing>();
        if (swing != null && swing.IsAttacking) return;

        if (swing != null && held.name.IndexOf("Key", System.StringComparison.OrdinalIgnoreCase) < 0)
        {
            swing.ResetPosition();
            held.localPosition = Vector3.zero;
            held.localScale = attachedWeaponScale;
            return;
        }

        held.localPosition = Vector3.zero;
        held.localRotation = attachedWeaponRotation;
        held.localScale = attachedWeaponScale;

        if (held.name.IndexOf("Flashlight", System.StringComparison.OrdinalIgnoreCase) >= 0)
            held.localRotation = Quaternion.identity;
        else if (held.name.IndexOf("Key", System.StringComparison.OrdinalIgnoreCase) >= 0)
            held.localRotation = Quaternion.Euler(0f, 180f, 0f);
    }

private void SaveWeaponPose(Transform held, bool isThirdPerson)
    {
        attachedWeaponPosition = held.localPosition;
        attachedWeaponRotation = held.localRotation;
        attachedWeaponScale = held.localScale;
        weaponPoseIsThirdPerson = isThirdPerson;
        hasSavedWeaponPose = true;
    }


private void RestoreAttachedWeaponPose()
    {
        if (!hasSavedWeaponPose || attachedWeapon == null) return;
        attachedWeapon.localPosition = attachedWeaponPosition;
        attachedWeapon.localRotation = attachedWeaponRotation;
        attachedWeapon.localScale = attachedWeaponScale;
        hasSavedWeaponPose = false;
        weaponPoseIsThirdPerson = false;
    }

    private bool IsHeadPart(string name)
    {
        name = name.ToLowerInvariant();
        return name.Contains("head") || name.Contains("hair") || name.Contains("eye") ||
               name.Contains("beard") || name.Contains("moustache") || name.Contains("eyebrow") ||
               name.Contains("eyelash") || name.Contains("face") || name.Contains("helmet");
    }

private bool IsFirstPersonArmPart(string name)
    {
        name = name.ToLowerInvariant();
        return name.Contains("hand") || name.Contains("glove");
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
        if (animationController != null) Play(idleClip);
    }

    private bool IsItemHeld(string namePart)
    {
        if (weaponAnchor == null) return false;
        foreach (Transform item in weaponAnchor)
            if (item.gameObject.activeSelf &&
                item.name.IndexOf(namePart, System.StringComparison.OrdinalIgnoreCase) >= 0)
                return true;
        return false;
    }

private WeaponData GetHeldWeaponData()
    {
        if (weaponAnchor == null) return null;

        foreach (Transform item in weaponAnchor)
        {
            if (!item.gameObject.activeSelf || item.name.IndexOf("Key", System.StringComparison.OrdinalIgnoreCase) >= 0)
                continue;

            WeaponData weapon = item.GetComponent<WeaponData>();
            if (weapon != null && weapon.damage > 0) return weapon;
        }
        return null;
    }


private void LateUpdate()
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
        if (weaponAnchor != null && handBone != null && viewCamera != null)
            weaponAnchor.rotation = viewCamera.rotation;


        if (!hasFlashlightPose || !IsItemHeld("Flashlight")) return;
        if (rightUpperArm == null)
            rightUpperArm = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
        if (rightLowerArm == null)
            rightLowerArm = animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
        if (rightHand == null)
            rightHand = animator.GetBoneTransform(HumanBodyBones.RightHand);

        rightUpperArm.localRotation = flashlightUpperArmRotation;
        rightLowerArm.localRotation = flashlightLowerArmRotation;
        rightHand.localRotation = flashlightHandRotation;
        if (attachedWeapon == null || viewCamera == null) return;

        var light = attachedWeapon.GetComponentInChildren<Light>(true);
        if (light == null) return;

        Quaternion lightOffset = Quaternion.Inverse(attachedWeapon.rotation) * light.transform.rotation;
        attachedWeapon.rotation = viewCamera.rotation * Quaternion.Inverse(lightOffset);
    }


private void CacheFlashlightPose()
    {
        if (animator == null || !animator.isHuman || flashlightHoldClip == null) return;

        flashlightHoldClip.SampleAnimation(animator.gameObject, 0f);
        flashlightUpperArmRotation = animator.GetBoneTransform(HumanBodyBones.RightUpperArm).localRotation;
        flashlightLowerArmRotation = animator.GetBoneTransform(HumanBodyBones.RightLowerArm).localRotation;
        flashlightHandRotation = animator.GetBoneTransform(HumanBodyBones.RightHand).localRotation;
        hasFlashlightPose = true;
    }
}
