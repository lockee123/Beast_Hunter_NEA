
using Unity.Cinemachine;
using UnityEngine;

public class CinemachineZoom : MonoBehaviour
{
    public CinemachineCamera virtualCam;
    public float zoomSpeed = 2f;
    public float minZoom = 3f;
    public float maxZoom = 10f;

    void Update()
    {
        if (virtualCam == null)
            return;

        // Try to get the lens property via the camera's lens settings
        float currentZoom = virtualCam.Lens.OrthographicSize;

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0)
        {
            currentZoom -= scroll * zoomSpeed;
            currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
            virtualCam.Lens.OrthographicSize = currentZoom;
        }
    }
}
