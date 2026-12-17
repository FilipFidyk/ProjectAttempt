using System;

namespace ProjectAttempt.Models;

public class CircuitConnection
{
    public CircuitConnection(Guid source, Guid target)
    {
        Id = Guid.NewGuid();
        Source = source;
        Target = target;
    }

    public Guid Id { get; }
    public Guid Source { get; }
    public Guid Target { get; }
}