using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;

namespace ProjectAttempt.Models;

public class Circuit
{
    private readonly Dictionary<Guid, CircuitComponent> _components = [];
    private readonly Dictionary<Guid, CircuitConnection> _connections = [];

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
        var component = _components[id];
        RemoveConnections(component);
        component.FlipScale = flipScale;

        // TODO : flipScale is not needed as we will just refresh the vm to read the component again 
        var flipComponentParams = new FlipComponentParams(id, flipScale);
        var eventArgs = new CircuitUpdatedEventArgs(ActionType.FlipComponent, flipComponentParams);
        CircuitUpdatedEvent?.Invoke(this, eventArgs);
    }
    public void RotateComponent(Guid id, int rotateAngle)
    {
        var component = _components[id];
        RemoveConnections(component);
        component.RotateAngle = (component.RotateAngle + rotateAngle + 360) % 360;

        var rotateComponentParams = new RotateComponentParams(id, rotateAngle);
        var eventArgs = new CircuitUpdatedEventArgs(ActionType.RotateComponent, rotateComponentParams);
        CircuitUpdatedEvent?.Invoke(this, eventArgs);
    }

    public void DeleteComponent(Guid id)
    {
        if (_components.TryGetValue(id, out var component))
            RemoveConnections(component);

        _components.Remove(id);

        var deleteComponentParams = new DeleteComponentParams(id);
        var eventArgs = new CircuitUpdatedEventArgs(ActionType.DeleteComponent, deleteComponentParams);
        CircuitUpdatedEvent?.Invoke(this, eventArgs);
    }

    public void AddConnection(Guid sourceId, Guid targetId)
    {
        if (sourceId == targetId) return;

        if (!_components.Any(x => x.Value.HasConnector(sourceId)) || !_components.Any(x => x.Value.HasConnector(targetId)))
            throw new InvalidOperationException("attempting to add a connection without present connector");

        var circuitConn = new CircuitConnection(sourceId, targetId);
        _connections.Add(circuitConn.Id, circuitConn);

        var addConnectionParams = new AddConnectionParams(circuitConn.Id, circuitConn.Source, circuitConn.Target);
        var eventArgs = new CircuitUpdatedEventArgs(ActionType.AddConnection, addConnectionParams);
        CircuitUpdatedEvent?.Invoke(this, eventArgs);
    }

    public void DeleteConnection(Guid connectorId)
    {
        var connections = _connections.Values
            .Where(connection =>
                connection.Source == connectorId ||
                connection.Target == connectorId)
            .ToArray();

        if (connections.Length == 0)
            throw new InvalidOperationException("No connection exists for the specified connector.");

        foreach (var connection in connections)
            RemoveConnection(connection);
    }

    private void RemoveConnections(CircuitComponent component)
    {
        var connections = _connections.Values
            .Where(connection =>
                component.HasConnector(connection.Source) ||
                component.HasConnector(connection.Target))
            .ToArray();

        foreach (var connection in connections)
            RemoveConnection(connection);
    }

    private void RemoveConnection(CircuitConnection connection)
    {
        _connections.Remove(connection.Id);

        var deleteConnectionParams = new DeleteConnectionParams(connection.Id);
        var eventArgs = new CircuitUpdatedEventArgs(ActionType.DeleteConnection, deleteConnectionParams);
        CircuitUpdatedEvent?.Invoke(this, eventArgs);
    }

    private static Point SnapToGridPoint(Point location) =>
        new(
            Math.Round(location.X / Constants.GridSize, MidpointRounding.AwayFromZero) * Constants.GridSize,
            Math.Round(location.Y / Constants.GridSize, MidpointRounding.AwayFromZero) * Constants.GridSize);

}
