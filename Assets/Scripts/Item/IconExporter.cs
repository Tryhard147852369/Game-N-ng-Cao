using UnityEngine;
using System.IO;

// Chụp icon từ camera bằng lệnh Export PNG trong Inspector.
public class IconExporter : MonoBehaviour
{
    public string iconName = "Axe_Icon"; // Tên file ảnh sẽ lưu
    [ContextMenu("Export PNG")]
    public void ExportPNG()
    {
        Camera camera = GetComponent<Camera>();
        if (camera == null)
            camera = Camera.main;
        if (camera == null)
            return;
        Texture2D image = CaptureIcon(camera);
        string folder = Path.Combine(Application.dataPath, "Icons");
        try
        {
            Directory.CreateDirectory(folder);
            File.WriteAllBytes(Path.Combine(folder, Path.GetFileName(iconName) + ".png"), image.EncodeToPNG());
        }
        finally
        {
            DestroyImmediate(image);
        }
#if UNITY_EDITOR
        UnityEditor.AssetDatabase.Refresh();
#endif
    }

    // Trả lại target cũ để việc chụp icon không làm thay đổi camera của scene.
    private Texture2D CaptureIcon(Camera camera)
    {
        RenderTexture oldTarget = camera.targetTexture, oldActive = RenderTexture.active;
        var target = RenderTexture.GetTemporary(512, 512, 24);
        var image = new Texture2D(512, 512, TextureFormat.RGBA32, false);
        try
        {
            camera.targetTexture = target;
            camera.Render();
            RenderTexture.active = target;
            image.ReadPixels(new Rect(0, 0, 512, 512), 0, 0);
            image.Apply();
            return image;
        }
        catch
        {
            DestroyImmediate(image);
            throw;
        }
        finally
        {
            camera.targetTexture = oldTarget;
            RenderTexture.active = oldActive;
            RenderTexture.ReleaseTemporary(target);
        }
    }
}
