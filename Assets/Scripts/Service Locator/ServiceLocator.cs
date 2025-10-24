using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;

public class ServiceLocator : MonoBehaviour
{
    static ServiceLocator global;
    static Dictionary<Scene, ServiceLocator> sceneContainers;
    static List<GameObject> tmpSceneGameObjects;

    readonly ServiceManager services = new ServiceManager();

    const string k_globalServiceLocatorName = "ServiceLocator [Global]";
    const string k_sceneServiceLocatorName = "ServiceLocator [Scene]";

    internal void ConfigureAsGlobal(bool dontDestroyOnLoad)
    {
        if (global == this)
        {
            Debug.LogWarning("ServiceLocator is already configured as global.");
        }
        else if (global != null)
        {
            Debug.LogError("Another ServiceLocator is already configured as global.");
        }
        else
        {
            global = this;
            if (dontDestroyOnLoad) DontDestroyOnLoad(gameObject);
        }
    }

    internal void ConfigureForScene()
    {
        Scene scene = gameObject.scene;

        if (sceneContainers.ContainsKey(scene))
        {
            Debug.LogError("Another ServiceLocator is already configured for this scene.");
            return;
        }

        sceneContainers.Add(scene, this);
    }

    public static ServiceLocator Global
    {
        get
        {
            if (global != null) return global;

            if (FindFirstObjectByType<ServiceLocatorGlobalBootstrapper>() is { } found)
            {
                found.BootstrapOnDemand();
                return global;
            }

            var container = new GameObject(k_globalServiceLocatorName, typeof(ServiceLocator));
            container.AddComponent<ServiceLocatorGlobalBootstrapper>().BootstrapOnDemand();

            return global;
        }
    }

    public static ServiceLocator For(MonoBehaviour mb)
    {
        return mb.GetComponentInParent<ServiceLocator>().OrNull() ?? ForSceneOf(mb) ?? Global;
    }

    public static ServiceLocator ForSceneOf(MonoBehaviour mb)
    {
        Scene scene = mb.gameObject.scene;

        if (sceneContainers.TryGetValue(scene, out ServiceLocator container) && container != mb)
        {
            return container;
        }

        tmpSceneGameObjects.Clear();
        scene.GetRootGameObjects(tmpSceneGameObjects);

        foreach (GameObject go in tmpSceneGameObjects.Where(go => go.GetComponent<ServiceLocatorSceneBootstrapper>() != null))
        {
            if (go.TryGetComponent(out ServiceLocatorSceneBootstrapper bootstrapper) && bootstrapper.Container != mb)
            {
                bootstrapper.BootstrapOnDemand();
                return bootstrapper.Container;
            }
        }

        return Global;
    }

    public ServiceLocator Register<T>(T service)
    {
        services.Register(service);
        return this;
    }

    public ServiceLocator Register(Type type, object service)
    {
        services.Register(type, service);
        return this;
    }

    public ServiceLocator Get<T>(out T service) where T : class
    {
        if (TryGetService(out service)) return this;

        if (TryGetNextInHierarchy(out ServiceLocator container))
        {
            container.Get(out service);
            return this;
        }

        throw new ArgumentException($"Service of type {typeof(T).FullName} is not registered.");
    }

    public T Get<T>() where T : class
    {
        Type type = typeof(T);
        T service = null;

        if (TryGetService(type, out service)) return service;

        if (TryGetNextInHierarchy(out ServiceLocator container))
        {
            return container.Get<T>();
        }

        throw new ArgumentException($"Service of type {type.FullName} is not registered.");
    }

    bool TryGetService<T>(out T service) where T : class
    {
        return services.TryGet(out service);
    }

    bool TryGetService<T>(Type type, out T service) where T : class
    {
        return services.TryGet(out service);
    }

    bool TryGetNextInHierarchy(out ServiceLocator container)
    {
        if (this == global)
        {
            container = null;
            return false;
        }

        container = transform.parent.OrNull()?.GetComponentInParent<ServiceLocator>().OrNull() ?? ForSceneOf(this);
        return container != null;
    }

    private void OnDestroy()
    {
        if (this == global)
        {
            global = null;
        }
        else if (sceneContainers.ContainsValue(this))
        {
            sceneContainers.Remove(gameObject.scene);
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        global = null;
        sceneContainers = new Dictionary<Scene, ServiceLocator>();
        tmpSceneGameObjects = new List<GameObject>();
    }

#if UNITY_EDITOR
    [MenuItem("GameObject/ServiceLocator/Add Global")]
    static void AddGlobal()
    {
        var go = new GameObject(k_globalServiceLocatorName, typeof(ServiceLocatorGlobalBootstrapper));
    }

    [MenuItem("GameObject/ServiceLocator/Add Scene")]
    static void AddScene()
    {
        var go = new GameObject(k_sceneServiceLocatorName, typeof(ServiceLocatorSceneBootstrapper));
    }
#endif
}
