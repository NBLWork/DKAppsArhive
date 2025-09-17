using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using System.Linq;

#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteAlways]
public class MyMonoInstaller : MonoInstaller
{
    protected IfNotBoundBinder BindFromNew<T>()
    {
        return Container.BindInterfacesAndSelfTo<T>().FromNew().AsSingle().NonLazy();
    }

    protected ScopeConcreteIdArgConditionCopyNonLazyBinder BindFromInstance<T>(T instance)
    {
        return Container.BindInterfacesAndSelfTo<T>().FromInstance(instance);
    }

    protected void QueueForInject(object instance)
    {
        Container.QueueForInject(instance);
    }


#if UNITY_EDITOR
    void OnValidate()
    {
        if (Application.isPlaying)
            return;

        var sceneContext = GetComponent<SceneContext>();
        if (sceneContext == null)
            return;

        if (this == null)
        {
            RemoveFromSceneContext(sceneContext);
            return;
        }

        if (!sceneContext.Installers.Contains(this))
        {
            Undo.RecordObject(sceneContext, "Auto Add Installer");
            var newInstallers = sceneContext.Installers.ToList();
            newInstallers.Add(this);
            sceneContext.Installers = newInstallers;
            EditorUtility.SetDirty(sceneContext);
        }
    }

    private void OnDestroy()
    {
        if (Application.isPlaying)
            return;

        var sceneContext = GetComponent<SceneContext>();
        if (sceneContext == null)
            return;

        RemoveFromSceneContext(sceneContext);
    }

    private void RemoveFromSceneContext(SceneContext sceneContext)
    {
        if (sceneContext.Installers.Contains(this))
        {
            Undo.RecordObject(sceneContext, "Auto Remove Installer");
            var newInstallers = sceneContext.Installers.ToList();
            newInstallers.Remove(this);
            sceneContext.Installers = newInstallers;
            EditorUtility.SetDirty(sceneContext);
        }
    }
#endif
}
