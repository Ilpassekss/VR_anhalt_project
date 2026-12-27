using UnityEngine;
using Zenject;

public class MainMenuState : IGameState
{

    private StateMachine<IGameState> _fsm;

    [Inject]
    public void Construct(StateMachine<IGameState> gameStateMachine)
    {
        _fsm = gameStateMachine;
    }

    public void Enter()
    {
        Debug.Log("MainMenuState runs");
    }

    public void Exit()
    {
        EnterGamePlayScene();
        Debug.Log("MainMenuState ewit");
    }

    // hardcoded solution. Ideally, it should be replaced with a more flexible method.
    private void EnterGamePlayScene()
    {
        _fsm.Enter<LoadingState>().LoadScene<GameplayState>(PlayingScene.BowlingOneLineScene, () => Debug.Log("out of main menu"));
    }
}
