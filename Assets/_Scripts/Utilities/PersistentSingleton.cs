using UnityEngine;

/// <summary>
/// Author: https://github.com/iHateThisName
/// </summary>

public class PersistentSingleton<T> : MonoBehaviour where T : Component {
    [HideInInspector] public bool AutoUnparentOnAwake = true;
    private readonly static bool IsPersistent = true;
    protected static T instance;
    public static bool HasInstance => instance != null;
    public static T TryGetInstance() => HasInstance ? instance : null;
    private static bool applicationIsQuitting;
    private string SingletonType => IsPersistent ? "PersistentSingleton" : "Singleton";
    public static T Instance {
        get {
            if (instance == null) {
                instance = FindAnyObjectByType<T>();
                if (instance == null) {
                    var prefabReference = AssetReferencesSO.Instance.GetReference<T>();
                    if (prefabReference != null) {
                        instance = Instantiate(prefabReference);
                        instance.name = $"{typeof(T).Name} Reference-Generated";
                    } else {
                        GameObject go = new GameObject(typeof(T).Name + " Auto-Generated");
                        instance = go.AddComponent<T>();

                        Debug.LogWarning($"No prefab reference found for {typeof(T).Name}. An auto-generated instance has been created.");
                    }
                }
            }
            return instance;
        }
    }

    protected virtual void Awake() => InitializeSingleton();
    protected virtual void OnApplicationQuit() => applicationIsQuitting = true;

    protected virtual void InitializeSingleton() {
        if (!Application.isPlaying) return;
        if (this.AutoUnparentOnAwake) transform.SetParent(null);

        if (instance == null) {
            instance = this as T;
            DontDestroyOnLoad(gameObject);
            instance.name += $" {this.SingletonType}";

        } else if (instance != this) {
            Destroy(gameObject);
        }
    }
}

