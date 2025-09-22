using System.Collections.Generic;
using UnityEngine;

public class EventQueueManager : MonoBehaviour
{
    #region SINGLETON

    static public EventQueueManager Instance;

    private void Awake()
    {
        if (Instance != null) Destroy(Instance);
        Instance = this;
    }
    #endregion

    public Queue<ICommand> Commands => _commands;
    [SerializeField] private Queue<ICommand> _commands = new Queue<ICommand>();

    public void AddEventToList(ICommand command) => _commands.Enqueue(command);

    private void ExecuteCommands()
    {

        while (_commands.Count > 0)
        {
            _commands.Dequeue().Execute();
        } 
    }

    private void Update() => ExecuteCommands();
}