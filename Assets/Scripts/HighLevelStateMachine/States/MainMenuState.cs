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
        Debug.Log("MainMenuState exit");
    }
}
