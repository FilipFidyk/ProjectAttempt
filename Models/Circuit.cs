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

    public void MoveNode()
    {
        throw new NotImplementedException();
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
