using System;
using System.Collections.Generic;
using System.Drawing;
using Avalonia.Controls.Templates;

namespace ProjectAttempt.Models;

public class CircuitComponent
{
    public CircuitComponent(
        IDataTemplate dataTemplate,
        Point location)
    {
        Id = Guid.NewGuid();
        DataTemplate = dataTemplate;
        Location = location;
        FlipScale = 1;
        Connectors = [];
    }

    public List<Guid> Connectors { get; }

    public Guid Id { get; }

    public IDataTemplate DataTemplate { get; }

    public Point Location { get; set; }

    public int FlipScale { get; set; }
}
