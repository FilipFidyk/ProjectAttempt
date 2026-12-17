using System;
using System.Collections.Generic;
using Avalonia;

namespace ProjectAttempt.Models;

public class Circuit
{
    private readonly Dictionary<Guid, CircuitComponent> _components = new();
    private readonly Dictionary<Guid, CircuitConnection> _connections = new();

    public event EventHandler<CircuitUpdatedEventArgs>? CircuitUpdatedEvent;

    public void AddComponent(NodeDefinition def, Point location)
    {
        var component = new CircuitComponent(def, SnapToGridPoint(location));
        _components[component.Id] = component;

        var addComponentParams = new AddComponentParams(component);
        var eventArgs = new CircuitUpdatedEventArgs(ActionType.AddComponent, addComponentParams);
        CircuitUpdatedEvent?.Invoke(this, eventArgs);
    }

    public void MoveComponent(Guid id, Point location)
    {
        _components[id].Location = SnapToGridPoint(location);

        // TODO : location is not needed as we will just refresh the vm to read the component again 
        var moveComponentParams = new MoveComponentParams(id, location);
        var eventArgs = new CircuitUpdatedEventArgs(ActionType.MoveComponent, moveComponentParams);
        CircuitUpdatedEvent?.Invoke(this, eventArgs);
    }

    public void FlipComponent(Guid id, double flipScale)
    {
        _components[id].FlipScale = flipScale;

        // TODO : flipScale is not needed as we will just refresh the vm to read the component again 
        var flipComponentParams = new FlipComponentParams(id, flipScale);
        var eventArgs = new CircuitUpdatedEventArgs(ActionType.FlipComponent, flipComponentParams);
        CircuitUpdatedEvent?.Invoke(this, eventArgs);
    }
    public void RotateComponent(Guid id, int rotateAngle)
    {
        _components[id].RotateAngle = (_components[id].RotateAngle + rotateAngle + 360) % 360;

        var rotateComponentParams = new RotateComponentParams(id, rotateAngle);
        var eventArgs = new CircuitUpdatedEventArgs(ActionType.RotateComponent, rotateComponentParams);
        CircuitUpdatedEvent?.Invoke(this, eventArgs);
    }

    public void DeleteComponent(Guid id)
    {
        _components.Remove(id);

        var deleteComponentParams = new DeleteComponentParams(id);
        var eventArgs = new CircuitUpdatedEventArgs(ActionType.DeleteComponent, deleteComponentParams);
        CircuitUpdatedEvent?.Invoke(this, eventArgs);
    }

    public void AddConnection()
    {
        throw new NotImplementedException();
    }

    public void RemoveConnection()
    {
        throw new NotImplementedException();
    }

    private static Point SnapToGridPoint(Point location) =>
        new(
            Math.Round(location.X / Constants.GridSize) * Constants.GridSize,
            Math.Round(location.Y / Constants.GridSize) * Constants.GridSize);

}
