using System;

namespace ProjectAttempt;

public class CircuitUpdatedEventArgs : EventArgs
{

    public CircuitUpdatedEventArgs(
        Guid id,
        ActionType action,
        IActionParams parameters) : base()
    {
        Id = id;
        Action = action;
        Parameters = parameters;
    }
    public Guid Id { get; }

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

}
