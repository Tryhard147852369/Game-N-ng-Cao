using UnityEngine;

public class PlayerCharacterAnimation : MonoBehaviour
{
    public GameObject characterPrefab;
    public AnimationClip idleClip;
    public AnimationClip runClip;
    public AnimationClip sprintClip;
    public AnimationClip attackClip;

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
    private Transform attachedWeapon;
    private bool thirdPerson;

    private void Awake()
    {
        // Ẩn mô hình cũ, giữ nguyên vũ khí gắn dưới camera.
        var camera = GetComponentInChildren<Camera>();
        foreach (var item in GetComponentsInChildren<Renderer>(true))
            if (camera == null || (item.transform != camera.transform && !item.transform.IsChildOf(camera.transform)))
                item.enabled = false;

        if (characterPrefab == null) return;

        var character = Instantiate(characterPrefab, transform);
        character.name = "PlayerCharacter";
        character.transform.localPosition = Vector3.down * 1.8f;
        character.transform.localScale = Vector3.one * 1.8f;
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
        if (animator == null || animator.runtimeAnimatorController == null) return;
        animationController = new AnimatorOverrideController(animator.runtimeAnimatorController);
        animator.runtimeAnimatorController = animationController;
        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        Play(idleClip);
    }

    private void Update()
    {
        if (animationController == null) return;
        UpdateHandWeapon();
        if (Input.GetMouseButtonDown(0) && Cursor.lockState == CursorLockMode.Locked && Time.timeScale > 0f)
        {
            attackTime = attackClip != null ? attackClip.length : 0f;
            Play(attackClip);
            return;
        }

        if (attackTime > 0f)
        {
            attackTime -= Time.deltaTime;
            return;
        }

        bool moving = Mathf.Abs(Input.GetAxisRaw("Horizontal")) + Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.01f;
        var nextClip = moving ? (Input.GetKey(KeyCode.LeftShift) && sprintClip != null ? sprintClip : runClip) : idleClip;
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
        thirdPerson = isThirdPerson;
        if (renderers != null)
        {
            foreach (var item in renderers)
                item.enabled = isThirdPerson || !IsHeadPart(item.gameObject.name);
        }

        handBone = FindWeaponHand();
        if (weaponAnchor != null) UpdateHandWeapon(true);
    }

    private Transform FindWeaponHand()
    {
        if (animator == null) return null;

        foreach (Transform bone in animator.GetComponentsInChildren<Transform>(true))
            if (bone.name == "jointItemR") return bone;

        return animator.isHuman ? animator.GetBoneTransform(HumanBodyBones.RightHand) : null;
    }

    private void UpdateHandWeapon(bool force = false)
    {
        if (weaponAnchor == null || handBone == null) return;
        Transform held = null;
        foreach (Transform item in weaponAnchor)
            if (item.gameObject.activeSelf) { held = item; break; }
        if (!force && held == attachedWeapon) return;

        attachedWeapon = held;
        if (held == null)
        {
            weaponAnchor.SetParent(firstPersonWeaponParent, false);
            weaponAnchor.localPosition = firstPersonWeaponPosition;
            weaponAnchor.localRotation = firstPersonWeaponRotation;
            weaponAnchor.localScale = firstPersonWeaponScale;
            return;
        }

        weaponAnchor.SetParent(handBone, false);
        weaponAnchor.localScale = Vector3.one / Mathf.Max(0.01f, animator.transform.lossyScale.x);
        weaponAnchor.localRotation = Quaternion.Inverse(held.localRotation);
        weaponAnchor.localPosition = -(weaponAnchor.localRotation * Vector3.Scale(weaponAnchor.localScale, held.localPosition));
    }

    private bool IsHeadPart(string name)
    {
        name = name.ToLowerInvariant();
        return name.Contains("head") || name.Contains("hair") || name.Contains("eye") ||
               name.Contains("beard") || name.Contains("moustache") || name.Contains("eyebrow") ||
               name.Contains("eyelash") || name.Contains("face") || name.Contains("helmet");
    }
}
