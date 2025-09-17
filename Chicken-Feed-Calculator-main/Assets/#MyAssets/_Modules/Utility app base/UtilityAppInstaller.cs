using UnityEngine;
using Zenject;

public class UtilityAppInstaller : MyMonoInstaller
{
    [SerializeField]
    InputRestrictions inputField;

    public override void InstallBindings()
    {
        BindFromInstance(inputField);
    }
}