using System;
using System.Collections.Generic;
using Avalonia;

namespace ProjectAttempt.Models;

public class Circuit
{
    private readonly Dictionary<Guid, CircuitComponent> _nodes = new();
    private readonly Dictionary<Guid, CircuitConnection> _connections = new();

    public event EventHandler<CircuitUpdatedEventArgs>? CircuitUpdatedEvent;

    public void AddNode(NodeDefinition def, Point location)
    {
        var component = new CircuitComponent(def, location);
        _nodes[component.Id] = component;

        var addNodeParams = new AddNodeParams(component);
        var eventArgs = new CircuitUpdatedEventArgs(ActionType.AddNode, addNodeParams);
        CircuitUpdatedEvent?.Invoke(this, eventArgs);
    }

    public void MoveNode(Guid id, Point location)
    {
        var snapped = new Point(
            Math.Round(location.X / Constants.GridSize) * Constants.GridSize,
            Math.Round(location.Y / Constants.GridSize) * Constants.GridSize);

        _nodes[id].Location = snapped;

        // TODO :  location is not needed as we will just refresh the vm to read the component again 
        var moveNodeParams = new MoveNodeParams(id, snapped);
        var eventArgs = new CircuitUpdatedEventArgs(ActionType.MoveNode, moveNodeParams);
        CircuitUpdatedEvent?.Invoke(this, eventArgs);
    }

    public void RemoveNode()
    {
        throw new NotImplementedException();
    }

    public void AddConnection()
    {
        throw new NotImplementedException();
    }

    public void RemoveConnection()
    {
        throw new NotImplementedException();
    }
}
