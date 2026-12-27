using System;
using System.Xml.Serialization;
using UnityEngine;

public class TaskHandler : MonoBehaviour
{
    [SerializeField] BridgeLock bridgeLock;
    private bool bridgeSolved = false;
    private bool desertSolved = false;

    public event Action<string> taskUpdated;

    private void Start()
    {
        UpdateCurrentTask();
    }

    private void OnEnable()
    {
        bridgeLock.bridgeActive += UpdateBridgeState;
    }

    private void OnDisable()
    {
        bridgeLock.bridgeActive -= UpdateCurrentTask;
    }

    private void UpdateBridgeState()
    {
        bridgeSolved = true;
        UpdateCurrentTask();
    }

    private void UpdateCurrentTask()
    {
        string currentTask = string.Empty;

        if (!bridgeSolved && !desertSolved)
        {
            currentTask = "What is this creepy forest? There is a weird structure at the end of the forest, maybe I can find something to activate it?";
        }
        else if (bridgeSolved && !desertSolved)
        {
            currentTask = "There is a fortress with a big ominous gate ahead! Investigate the desert and open the gate.";
        }
        else if (bridgeSolved && desertSolved)
        {
            currentTask = "You made it! The gate is open. What treasures lie beyond it?";
        }

        taskUpdated?.Invoke(currentTask);
    }
}
