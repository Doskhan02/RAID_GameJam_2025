using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CameraService : MonoBehaviour
{
    [System.Serializable]
    public class CameraWaypoint
    {
        // Изменено: теперь используем Transform
        public Transform waypointTransform; 
        public float durationToReach = 2.0f; // Time to move to this point
        public float dwellTime = 1.0f; // Time to stay at this point before moving to the next
    }

    [SerializeField] private Transform target;
    [SerializeField] private float smoothness = 5f; // Default value for better initial behavior
    [SerializeField] private Vector3 offset;
    [SerializeField] private Vector3 battleLookPos;

    // Добавлено: offset для поворота
    [Header("Rotation Settings")]
    [SerializeField] private Vector3 rotationOffset = new Vector3(-10f, 0f, 0f); // Offset for general tracking rotation (e.g., look down slightly)

    // Добавлено: поле для поворота в меню
    [Header("Menu Settings")]
    [SerializeField] private Transform menuPosition; // Установите в инспекторе пустой Transform, представляющий позицию и поворот камеры в меню
    // [SerializeField] private Vector3 menuRotation = new Vector3(-10f, 0f, 0f); // Альтернатива: задать поворот напрямую

    // Cutscene properties
    [Header("Cutscene Settings")]
    [SerializeField] private List<CameraWaypoint> cutsceneWaypoints = new List<CameraWaypoint>();
    [SerializeField] private bool isCutsceneActive = false;
    [SerializeField] private float cutsceneSpeedMultiplier = 1.0f; // Allows for faster/slower cutscenes

    private Camera _camera;
    private Coroutine cutsceneCoroutine;
    
    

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
        }

        // Проверка, что menuPosition назначен, если он нужен
        if (menuPosition == null)
        {
            Debug.LogWarning("[CameraService] Menu Position Transform is not assigned. Camera will not move to a specific menu position.");
        }
    }

    private void LateUpdate()
    {
        if (isCutsceneActive) return; // Cutscene всегда имеет приоритет, если активна

        if (!GameManager.Instance.IsGameActive)
        {
            // Если игра не активна (в меню), перемещаем камеру к позиции и поворачиваем к ориентации menuPosition
            if (menuPosition != null && _camera != null)
            {
                // Плавное перемещение позиции
                _camera.transform.position = Vector3.Lerp(_camera.transform.position, menuPosition.position, Time.deltaTime * smoothness);
                // Плавное вращение к ориентации menuPosition
                _camera.transform.rotation = Quaternion.Lerp(_camera.transform.rotation, menuPosition.rotation, Time.deltaTime * smoothness);
            }
            else if (_camera != null && menuPosition == null) // Если menuPosition не назначен, но камера есть
            {
                // Можно установить какой-то базовый поворот или оставить как есть
                // Пример: _camera.transform.rotation = Quaternion.Euler(rotationOffset); // Применить общий offset поворота, если нужно
            }
            return; // Выйти из метода, чтобы не выполнять логику слежения за персонажем
        }
        
        // --- Логика слежения за персонажем (работает только если игра активна и cutscene не запущена) ---
        if (target == null)
        {
            target = GameManager.Instance.Spawner.GetPlayerCharacter().transform; // Пытаемся получить игрока из фабрики
        }
        if (target == null || _camera == null) return; // Проверка снова, на случай, если игрок не был найден

        Vector3 targetPosition =  target.position + offset;
        Vector3 targetRotationEuler = rotationOffset; // Базовый поворот

        if (target.position.x > 1f) 
        {
            targetPosition = battleLookPos;
            // Можно задать специфичный поворот для режима боя, если нужно
            // targetRotationEuler = battleRotationOffset; // Например, Vector3(-20f, 45f, 0f)
        }

        _camera.transform.position = Vector3.Lerp(_camera.transform.position, targetPosition, Time.deltaTime * smoothness);
        
        // Вычисляем желаемый поворот из offset
        Quaternion targetRotation = Quaternion.Euler(targetRotationEuler);
        // Плавно вращаемся к желаемому повороту
        _camera.transform.rotation = Quaternion.Lerp(_camera.transform.rotation, targetRotation, Time.deltaTime * smoothness);
    }

    public void StartCutscene()
    {
        if (isCutsceneActive || cutsceneWaypoints.Count == 0) return;

        if (cutsceneCoroutine != null)
        {
            StopCoroutine(cutsceneCoroutine);
        }

        cutsceneCoroutine = StartCoroutine(ExecuteCutscene());
    }

    public void StopCutscene()
    {
        isCutsceneActive = false;
        if (cutsceneCoroutine != null)
        {
            StopCoroutine(cutsceneCoroutine);
            cutsceneCoroutine = null;
        }
    }

    public IEnumerator ExecuteCutscene()
    {
        isCutsceneActive = true;

        foreach (var waypoint in cutsceneWaypoints)
        {
            // Проверка, назначен ли Transform
            if (waypoint.waypointTransform == null)
            {
                Debug.LogWarning($"[CameraService] Waypoint Transform is null. Skipping this waypoint.");
                continue; // Пропускаем этот вейпоинт
            }

            // Move to the waypoint's position and rotation
            float elapsedTime = 0f;
            Vector3 startPosition = _camera.transform.position;
            Quaternion startRotation = _camera.transform.rotation; // Сохраняем начальный поворот
            float actualDuration = waypoint.durationToReach / cutsceneSpeedMultiplier;
            Vector3 targetWaypointPosition = waypoint.waypointTransform.position;
            Quaternion targetWaypointRotation = waypoint.waypointTransform.rotation; // Получаем поворот из Transform

            while (elapsedTime < actualDuration)
            {
                _camera.transform.position = Vector3.Lerp(startPosition, targetWaypointPosition, elapsedTime / actualDuration);
                // Плавный переход поворота
                _camera.transform.rotation = Quaternion.Slerp(startRotation, targetWaypointRotation, elapsedTime / actualDuration); 
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            // Ensure we reach the exact position and rotation
            _camera.transform.position = targetWaypointPosition;
            _camera.transform.rotation = targetWaypointRotation; // Устанавливаем точно нужный поворот в конце

            // Wait at the waypoint for the dwell time
            yield return new WaitForSeconds(waypoint.dwellTime / cutsceneSpeedMultiplier);
        }

        isCutsceneActive = false;
    }

    // Optional: Method to set waypoints at runtime
    public void SetCutsceneWaypoints(List<CameraWaypoint> waypoints)
    {
        cutsceneWaypoints = new List<CameraWaypoint>(waypoints);
    }

    // Optional: Method to add a single waypoint
    public void AddCutsceneWaypoint(Transform transform, float durationToReach = 2.0f, float dwellTime = 1.0f)
    {
        cutsceneWaypoints.Add(new CameraWaypoint
        {
            waypointTransform = transform,
            durationToReach = durationToReach,
            dwellTime = dwellTime
        });
    }

    // Optional: Method to clear all waypoints
    public void ClearCutsceneWaypoints()
    {
        cutsceneWaypoints.Clear();
    }
}