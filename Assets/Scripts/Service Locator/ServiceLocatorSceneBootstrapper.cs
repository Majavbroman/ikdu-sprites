using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("ServiceLocator/ServiceLocator Scene")]
public class ServiceLocatorSceneBootstrapper : Bootstrapper
{
    protected override void Bootstrap()
    {
        Container.ConfigureForScene();
    }
}