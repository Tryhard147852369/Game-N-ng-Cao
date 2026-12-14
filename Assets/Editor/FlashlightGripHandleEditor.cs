#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(FlashlightController))]
public class FlashlightGripHandleEditor : Editor
{
private void OnSceneGUI()
{
    var flashlightController = (FlashlightController)target;
    if (flashlightController == null) return;

    var playerAnimation = flashlightController.GetComponentInParent<PlayerCharacterAnimation>();
    var animator = playerAnimation != null
        ? playerAnimation.GetComponentInChildren<Animator>(true)
        : null;
    Transform hand = animator != null ? animator.GetBoneTransform(HumanBodyBones.RightHand) : null;
    var inventory = Object.FindAnyObjectByType<InventoryManager>();
    Transform anchor = inventory != null ? inventory.rightHand : null;
    if (hand == null || anchor == null) return;

    bool attachedToHand = anchor == hand || anchor.IsChildOf(hand);
    var viewCamera = playerAnimation != null
        ? playerAnimation.GetComponentInChildren<Camera>(true)
        : Camera.main;
    Quaternion gripRotation = viewCamera != null ? viewCamera.transform.rotation : flashlightController.transform.rotation;
    Vector3 gripPosition = attachedToHand
        ? anchor.TransformPoint(flashlightController.heldLocalPosition)
        : hand.position + gripRotation * flashlightController.heldLocalPosition;

    Transform flashlight = FindFlashlight(anchor);
    UpdatePreview(flashlight, gripPosition, gripRotation, attachedToHand);

    EditorGUI.BeginChangeCheck();
    Vector3 movedPosition = Handles.PositionHandle(gripPosition, gripRotation);
    Handles.color = Color.cyan;
    Handles.Label(gripPosition, "Flashlight Grip (drag)");
    if (!EditorGUI.EndChangeCheck()) return;

    Undo.RecordObject(flashlightController, "Move flashlight grip");
    flashlightController.heldLocalPosition = attachedToHand
        ? anchor.InverseTransformPoint(movedPosition)
        : Quaternion.Inverse(gripRotation) * (movedPosition - hand.position);
    EditorUtility.SetDirty(flashlightController);
}

    private static Transform FindFlashlight(Transform root)
    {
        foreach (Transform child in root)
            if (child.name.IndexOf("Flashlight", System.StringComparison.OrdinalIgnoreCase) >= 0)
                return child;

        foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
            if (child.name.IndexOf("Flashlight", System.StringComparison.OrdinalIgnoreCase) >= 0)
                return child;
        return null;
    }

    private static GameObject preview;
    private static Transform previewSource;

    private void OnDisable()
    {
        DestroyPreview();
    }

    private static void DestroyPreview()
    {
        if (preview != null) Object.DestroyImmediate(preview);
        preview = null;
        previewSource = null;
    }

private static void UpdatePreview(Transform source, Vector3 position, Quaternion rotation, bool attachedToHand)
    {
        if (source == null)
        {
            DestroyPreview();
            return;
        }

        MeshFilter sourceFilter = source.GetComponentInChildren<MeshFilter>(true);
        MeshRenderer sourceRenderer = source.GetComponentInChildren<MeshRenderer>(true);
        if (sourceFilter == null || sourceFilter.sharedMesh == null || sourceRenderer == null)
        {
            DestroyPreview();
            return;
        }

        if (preview == null || previewSource != source || preview.GetComponent<MeshFilter>() == null)
        {
            DestroyPreview();
            preview = new GameObject("Flashlight Grip Preview");
            preview.hideFlags = HideFlags.HideAndDontSave;
            previewSource = source;
            preview.AddComponent<MeshFilter>().sharedMesh = sourceFilter.sharedMesh;
            var renderer = preview.AddComponent<MeshRenderer>();
            renderer.sharedMaterials = sourceRenderer.sharedMaterials;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        preview.transform.SetPositionAndRotation(position, rotation);
        preview.transform.localScale = source.lossyScale * (attachedToHand ? 1f : 0.55f);
    }
}
#endif
