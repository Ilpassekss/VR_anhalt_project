using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DebugConsole : MonoBehaviour
{

    public static DebugConsole debugConsole;
    [SerializeField] private TextMeshProUGUI logText; 
    private string logMessages = ""; 

    float initHeight;

    private void HandleLog(string logString, string stackTrace, LogType type){

        if (logText == null)
        {
            Debug.LogError("logText is not assigned in DebugConsole!");
            return;
        }

        string newLog = $"[{type}], {logString}\n";

        if (type == LogType.Error || type == LogType.Exception)
        {
            newLog += $"StackTrace: {stackTrace}\n";
        }

        // 
        logMessages += newLog;

        logText.text = logMessages;
    }

     private void OnEnable()
    {
        Application.logMessageReceived += HandleLog;
    }

    private void OnDisable()
    {
        Application.logMessageReceived -= HandleLog;
    }

    // public void ChangeDisplayPosition(float newPos){
    //     displayRect.anchoredPosition = new Vector2(displayRect.anchoredPosition.x, initHeight + newPos);
    // }


}
