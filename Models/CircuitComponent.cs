using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls.Templates;

namespace ProjectAttempt.Models;

public class CircuitComponent
{
    private readonly List<Guid> _inputConnectors;
    private readonly Guid _outputConnector;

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
        _inputConnectors = [Guid.NewGuid()];
        _outputConnector = Guid.NewGuid();

        if (InputCount == 2) _inputConnectors.Add(Guid.NewGuid());
    }

    public CircuitComponent(NodeDefinition def, Point location)
    {
        Id = Guid.NewGuid();
        DataTemplate = def.PreviewTemplate;
        InputCount = def.InputCount;
        Location = location;
        FlipScale = 1;
        RotateAngle = 0;
        _inputConnectors = [Guid.NewGuid()];
        _outputConnector = Guid.NewGuid();

        if (InputCount == 2) _inputConnectors.Add(Guid.NewGuid());
    }

    public Guid Id { get; }

    public int InputCount { get; }

    public IDataTemplate DataTemplate { get; }

    public Point Location { get; set; }

    public double FlipScale { get; set; }

    public int RotateAngle { get; set; }

    public Guid GetInputConnector(int index = 0)
    {
        if (index < 0 || index >= _inputConnectors.Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        return _inputConnectors[index];
    }

    public Guid GetOutputConnector() => _outputConnector;

    public bool HasConnector(Guid id) =>
        _outputConnector == id ||
        _inputConnectors[0] == id ||
        (InputCount == 2 && _inputConnectors[1] == id);
}
