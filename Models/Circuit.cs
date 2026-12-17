using System;
using System.Collections.Generic;

namespace ProjectAttempt.Models;

public class Circuit
{
    private readonly Dictionary<Guid, CircuitComponent> _nodes = new();
    private readonly Dictionary<Guid, CircuitConnection> _connections = new();

    public event EventHandler<CircuitUpdatedEventArgs>? CircuitUpdatedEvent;

    public void AddNode()
    {
        throw new NotImplementedException();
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
