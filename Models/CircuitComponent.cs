using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls.Templates;

namespace ProjectAttempt.Models;

public class CircuitComponent
{
    public CircuitComponent(
        IDataTemplate dataTemplate,
        Point location,
        int inputCount)
    {
        Id = Guid.NewGuid();
        DataTemplate = dataTemplate;
        Location = location;
        InputCount = inputCount;
        FlipScale = 1;
        RotateAngle = 0;
        Connectors = [];
    }

    public CircuitComponent(NodeDefinition def, Point location)
    {
        Id = Guid.NewGuid();
        DataTemplate = def.PreviewTemplate;
        InputCount = def.InputCount;
        Location = location;
        FlipScale = 1;
        RotateAngle = 0;
        Connectors = [];
    }

    public Guid Id { get; }

    public int InputCount { get; }
    public List<Guid> Connectors { get; }

    public IDataTemplate DataTemplate { get; }

    public Point Location { get; set; }

    public double FlipScale { get; set; }

    public int RotateAngle { get; set; }
}
