using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
    private static T instance;
    private static bool isInitialized = false;
    private static readonly object lockObject = new object();

    public static T Instance
    {
        get
        {
            if (!isInitialized)
            {
                Debug.LogError($"Singleton<{typeof(T)}> not initialized. Make sure it exists in the scene or is created before access.");
            }
            return instance;
        }
    }

    public static bool Exists => instance != null;

    protected virtual void Awake()
    {
        InitializeSingleton();
    }

    private void InitializeSingleton()
    {
        lock (lockObject)
        {
            if (instance == null)
            {
                instance = (T)this;
                isInitialized = true;
                DontDestroyOnLoad(gameObject);
            }
            else if (instance != this)
            {
                Debug.LogWarning($"[Singleton] Destroying duplicate instance of '{typeof(T)}'");
                Destroy(gameObject);
            }
        }
    }

    protected virtual void OnDestroy()
    {
        lock (lockObject)
        {
            if (instance == this)
            {
                instance = null;
                isInitialized = false;
            }
        }
    }
}