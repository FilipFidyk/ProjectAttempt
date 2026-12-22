using System.Collections.Generic;
using CommunityToolkit.Mvvm.Input;
using Nodify;
using ProjectAttempt.Models;

namespace ProjectAttempt.ViewModels;

public class BinaryNodeViewModel : NodeViewModel
{
    public BinaryNodeViewModel(CircuitComponent component) : base(component)
    {
        SecondLeftConnnctor = new(_component.GetInputConnector(1), ConnectorPosition.Left);
    }

    public ConnectorViewModel SecondLeftConnnctor { get; }

    public override double RotationOffsetX => RotationAngle % 180 == 0 ? 0 : -10;

    public override double RotationOffsetY => RotationAngle % 180 == 0 ? 0 : 10;

    public override IEnumerable<ConnectorViewModel> Connectors
    {
        get
        {
            foreach (ConnectorViewModel connector in base.Connectors)
                yield return connector;

            yield return SecondLeftConnnctor;
        }
    }

    protected override void SetConnectorOpacity(double opacity)
    {
        base.SetConnectorOpacity(opacity);
        SecondLeftConnnctor.Opacity = opacity;
    }

    protected override void FlipConnectors()
    {
        base.FlipConnectors();
        SecondLeftConnnctor.ConnectorPosition = FlipPosition(SecondLeftConnnctor.ConnectorPosition);
    }

    protected override void RotateConnectors(int degrees)
    {
        base.RotateConnectors(degrees);
        SecondLeftConnnctor.ConnectorPosition = RotatePosition(SecondLeftConnnctor.ConnectorPosition, degrees);
    }
}
