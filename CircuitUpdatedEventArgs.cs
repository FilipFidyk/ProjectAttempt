using System;
using System.ComponentModel;
using ProjectAttempt.Models;

namespace ProjectAttempt;

public class CircuitUpdatedEventArgs : EventArgs
{
    public CircuitUpdatedEventArgs(
        ActionType action,
        IActionParams parameters) : base()
    {
        Action = action;
        Parameters = parameters;
    }

    public ActionType Action { get; }

    /// i have no clue how to organise all the possible params
    public IActionParams Parameters { get; }
}

public enum ActionType
{
    AddNode,
    RotateNode,
    FlipNode,
    MoveNode,
    RemoveNode,
    AddConnection,
    RemoveConnection,
}

public interface IActionParams { }

public class AddNodeParams : IActionParams
{
    public AddNodeParams(CircuitComponent component)
    {
        Component = component;
    }

    public CircuitComponent Component { get; }
}
