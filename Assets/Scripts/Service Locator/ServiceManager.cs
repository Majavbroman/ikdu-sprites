using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ServiceManager : MonoBehaviour
{
    readonly Dictionary<Type, object> services = new Dictionary<Type, object>();
    public IEnumerable<object> RegisteredServices => services.Values;

    public bool TryGet<T>(out T service) where T : class
    {
        if (services.TryGetValue(typeof(T), out object value))
        {
            service = value as T;
            return true;
        }

        service = null;
        return false;
    }

    public T Get<T>() where T : class
    {
        Type type = typeof(T);
        if (services.TryGetValue(type, out object value))
        {
            return value as T;
        }

        throw new InvalidOperationException($"Service of type {type.FullName} is not registered.");
    }

    public ServiceManager Register<T>(T service)
    {
        Type type = typeof(T);

        if (!services.TryAdd(type, service))
        {
            throw new InvalidOperationException($"Service of type {type} is already registered.");
        }

        return this;
    }

    public ServiceManager Register(Type type, object service)
    {
        if (!type.IsInstanceOfType(service))
        {
            throw new InvalidOperationException($"Service of type {type} is not an instance of {type}.");
        }

        if (!services.TryAdd(type, service))
        {
            throw new InvalidOperationException($"Service of type {type.FullName} is already registered.");
        }

        return this;
    }
}
