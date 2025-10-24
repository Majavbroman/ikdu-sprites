using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("ServiceLocatorGlobalBootstrapper/ServiceLocator Global")]
public class ServiceLocatorGlobalBootstrapper : Bootstrapper
{
    [SerializeField] bool dontDestroyOnLoad = true;

    protected override void Bootstrap()
    {
        Container.ConfigureAsGlobal(dontDestroyOnLoad);
    }
}
