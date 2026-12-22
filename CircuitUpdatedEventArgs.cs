using System;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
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
    AddComponent,
    RotateComponent,
    FlipComponent,
    MoveComponent,
    DeleteComponent,
    AddConnection,
    DeleteConnection,
}

public interface IActionParams { }

public class AddComponentParams : IActionParams
{
    public AddComponentParams(CircuitComponent component)
    {
        Component = component;
    }

    public CircuitComponent Component { get; }
}

public class MoveComponentParams : IActionParams
{
    public MoveComponentParams(Guid id, Point location)
    {
        Id = id;
        Location = location;
    }

    public Guid Id { get; }
    public Point Location { get; }
}

public class FlipComponentParams : IActionParams
{
    public FlipComponentParams(Guid id, double flipScale)
    {
        Id = id;
        FlipScale = flipScale;
    }

    public Guid Id { get; }
    public double FlipScale { get; }
}

public class RotateComponentParams : IActionParams
{
    public RotateComponentParams(Guid id, int rotateAngle)
    {
        Id = id;
        RotateAngle = rotateAngle;
    }

    public Guid Id { get; }
    public int RotateAngle { get; }
}

public class DeleteComponentParams : IActionParams
{
    public DeleteComponentParams(Guid id)
    {
        Id = id;
    }

    public Guid Id { get; }
}

public class AddConnectionParams : IActionParams
{
    public AddConnectionParams(Guid id, Guid sourceId, Guid targetId)
    {
        Id = id;
        SourceId = sourceId;
        TargetId = targetId;
    }

    public Guid Id { get; }

    public Guid SourceId { get; }

    public Guid TargetId { get; }

}

public class DeleteConnectionParams : IActionParams
{
    public DeleteConnectionParams(Guid id)
    {
        Id = id;
    }

    public Guid Id { get; }
}