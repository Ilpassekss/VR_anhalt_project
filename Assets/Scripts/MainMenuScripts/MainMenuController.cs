using System;
using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    [HideInInspector] public event Action<int> ChangePlayersCount;
    [HideInInspector] public event Action GoToBowlingLine;
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
