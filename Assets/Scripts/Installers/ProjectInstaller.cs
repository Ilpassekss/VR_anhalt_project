using UnityEngine;
using Zenject;

public class ProjectInstaller : MonoInstaller
{
    
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    public override void InstallBindings()
    {
        // core game
        Container.Bind<GameBootstrapper>().FromComponentInHierarchy().AsSingle();
        Container.Bind<StateMachine<IGameState>>().AsSingle();
        Container.Bind<ISceneLoader>().To<SceneLoader>().AsSingle();
        


        // determination of all base game states 
        Container.Bind<GameplayState>().AsSingle();
        Container.Bind<MainMenuState>().AsSingle();
    }

}
