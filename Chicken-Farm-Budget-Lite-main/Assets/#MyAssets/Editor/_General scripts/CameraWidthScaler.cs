using UnityEngine;

[ExecuteAlways]
public class CameraWidthScaler : MonoBehaviour
{
    public float targetWidth = 10f; // Ўирина в world units, которую ты хочешь всегда показывать

    private Camera cam;

    void Update()
    {
        if (cam == null) cam = GetComponent<Camera>();
        if (cam == null || !cam.orthographic) return;

        float aspect = (float)Screen.width / Screen.height;
        cam.orthographicSize = targetWidth / aspect / 2f;
    }
}