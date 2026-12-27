using UnityEngine;

public class GameplayState : IGameState
{
    public void Enter()
    {
        Debug.Log("GameplayState runs");
    }

    public void Exit()
    {
        Debug.Log("GameplayState ewit");
    }
}
