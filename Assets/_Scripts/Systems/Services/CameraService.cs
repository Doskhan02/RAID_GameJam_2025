using UnityEngine;

public class CameraService : MonoBehaviour
{
    [SerializeField] private Transform target;
    private Camera _camera;
    private Vector3 _targetProjection;
    
    private void Start()
    {
        _camera = Camera.main;
        if (_camera == null && TryGetComponent<Camera>(out _camera))
        {
            Debug.LogError("[CameraService] Camera not found");
            return;
        }
        if (!target)
        {
            Debug.LogError("[CameraService] Target object not found");
            return;
        }
        
        _targetProjection.y =  _camera.transform.position.y; 
    }

    private void LateUpdate()
    {
        _targetProjection.x = target.position.x;
        _targetProjection.z = target.position.z;
        _camera.transform.position = Vector3.Lerp(_camera.transform.position, _targetProjection, 0.1f);
    }
}
