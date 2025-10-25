using UnityEngine;

public class CameraService : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothness = 5f; // Default value for better initial behavior
    [SerializeField] private Vector3 offset;

    private Camera _camera;

    private void Start()
    {
        _camera = Camera.main;
        if (_camera == null)
        {
            if (!TryGetComponent<Camera>(out _camera))
            {
                Debug.LogError("[CameraService] Camera not found on this GameObject or as main camera");
                enabled = false; // Disable this script component as it cannot function without a camera
                return;
            }
        }

        if (target == null)
        {
            Debug.LogError("[CameraService] Target object not found");
            enabled = false; // Disable this script component as it cannot function without a target
        }
    }

    private void LateUpdate()
    {
        if (target == null || _camera == null) return;

        Vector3 targetPosition = target.position + offset;

        _camera.transform.position = Vector3.Lerp(_camera.transform.position, targetPosition, Time.deltaTime * smoothness);
    }
}