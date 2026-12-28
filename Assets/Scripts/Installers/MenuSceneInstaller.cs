using UnityEngine;
using Zenject;

public class MenuSceneInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<MainMenuController>().FromComponentInHierarchy().AsSingle();
        Container.Bind<MainMenuUIController>().FromComponentInHierarchy().AsSingle();
    }   
}
