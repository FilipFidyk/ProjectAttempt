using System;
using System.Collections.Generic;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls.Templates;
using Avalonia.Markup.Xaml.MarkupExtensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Nodify;
using ProjectAttempt.Models;

namespace ProjectAttempt.ViewModels;

public partial class NodeViewModel : ViewModelBase
{
    private CircuitComponent _component;
    private int _rotationAngle;


    // public NodeViewModel(NodeDefinition nodeDef)
    // {
    //     

    //     LeftConnector = new(ConnectorPosition.Left);
    //     RightConnector = new(ConnectorPosition.Right);
    //     DataTemplate = nodeDef.PreviewTemplate;
    //     RotateCommand = new RelayCommand<object?>(Rotate, CanRotate);
    //     FlipCommand = new RelayCommand(Flip);
    //     DeleteCommand = new RelayCommand(Delete);
    // }

    public NodeViewModel(CircuitComponent component)
    {
        _component = component;

        DataTemplate = component.DataTemplate;
        LeftConnector = new(ConnectorPosition.Left);
        RightConnector = new(ConnectorPosition.Right);
        RotateCommand = new RelayCommand<object?>(Rotate, CanRotate);
        FlipCommand = new RelayCommand(Flip);
        DeleteCommand = new RelayCommand(Delete);
    }

    public event EventHandler<CircuitUpdatedEventArgs>? ComponentChangedEvent;
    public event EventHandler? ConnectorsChanged;
    public event EventHandler? Deleted;
    public ICommand RotateCommand { get; }
    public ICommand FlipCommand { get; }
    public ICommand DeleteCommand { get; }
    public IDataTemplate DataTemplate { get; }
    public ConnectorViewModel LeftConnector { get; }
    public ConnectorViewModel RightConnector { get; }
    public virtual IEnumerable<ConnectorViewModel> Connectors
    {
        get
        {
            yield return LeftConnector;
            yield return RightConnector;
        }
    }

    public Guid Id => _component.Id;

    public int RotationAngle
    {
        get => _rotationAngle;
        private set => SetProperty(ref _rotationAngle, value);
    }

    public double FlipScale
    {
        get => _component.FlipScale;
    }

    public Point Location
    {
        get => _component.Location;
        set
        {
            if (value == _component.Location) return;

            var moveComponentParams = new MoveComponentParams(_component.Id, value);
            var eventArgs = new CircuitUpdatedEventArgs(ActionType.MoveComponent, moveComponentParams);
            ComponentChangedEvent?.Invoke(this, eventArgs);
        }
    }

    [ObservableProperty]
    private bool _isSelected;
    partial void OnIsSelectedChanged(bool value)
    {
        SetConnectorOpacity(value ? 1 : 0);
    }

    public void NotifyLocationChanged() => OnPropertyChanged(nameof(Location));

    public void NotifyFlipScaleChanged()
    {
        FlipConnectors();
        ConnectorsChanged?.Invoke(this, EventArgs.Empty);
        OnPropertyChanged(nameof(FlipScale));
    }

    protected virtual void SetConnectorOpacity(double opacity)
    {
        LeftConnector.Opacity = opacity;
        RightConnector.Opacity = opacity;
    }

    protected virtual void RotateBy(int degrees)
    {
        if (degrees is not (90 or -90))
        {
            throw new ArgumentOutOfRangeException(
                nameof(degrees),
                "Rotation must be exactly 90 or -90 degrees.");
        }

        RotationAngle = (RotationAngle + degrees + 360) % 360;
        RotateConnectors(degrees);
    }

    protected virtual void RotateConnectors(int degrees)
    {
        LeftConnector.ConnectorPosition = RotatePosition(LeftConnector.ConnectorPosition, degrees);
        RightConnector.ConnectorPosition = RotatePosition(RightConnector.ConnectorPosition, degrees);
    }

    protected virtual void FlipConnectors()
    {
        LeftConnector.ConnectorPosition = FlipPosition(LeftConnector.ConnectorPosition);
        RightConnector.ConnectorPosition = FlipPosition(RightConnector.ConnectorPosition);
    }

    private static bool CanRotate(object? parameter) =>
        TryGetRotation(parameter, out _);

    private void Rotate(object? parameter)
    {
        if (!TryGetRotation(parameter, out int degrees))
        {
            throw new ArgumentOutOfRangeException(
                nameof(parameter),
                "Rotation must be exactly 90 or -90 degrees.");
        }

        RotateBy(degrees);
        ConnectorsChanged?.Invoke(this, EventArgs.Empty);
    }
    private static ConnectorPosition RotatePosition(ConnectorPosition position, int degrees) =>
        degrees switch
        {
            90 => position switch
            {
                ConnectorPosition.Left => ConnectorPosition.Top,
                ConnectorPosition.Top => ConnectorPosition.Right,
                ConnectorPosition.Right => ConnectorPosition.Bottom,
                ConnectorPosition.Bottom => ConnectorPosition.Left,
                _ => throw new ArgumentOutOfRangeException(nameof(position))
            },
            -90 => position switch
            {
                ConnectorPosition.Left => ConnectorPosition.Bottom,
                ConnectorPosition.Bottom => ConnectorPosition.Right,
                ConnectorPosition.Right => ConnectorPosition.Top,
                ConnectorPosition.Top => ConnectorPosition.Left,
                _ => throw new ArgumentOutOfRangeException(nameof(position))
            },
            _ => throw new ArgumentOutOfRangeException(nameof(degrees))
        };

    protected static ConnectorPosition FlipPosition(ConnectorPosition position) =>
        position switch
        {
            ConnectorPosition.Left => ConnectorPosition.Right,
            ConnectorPosition.Right => ConnectorPosition.Left,
            ConnectorPosition.Top => ConnectorPosition.Top,
            ConnectorPosition.Bottom => ConnectorPosition.Bottom,
            _ => throw new ArgumentOutOfRangeException(nameof(position))
        };

    private static bool TryGetRotation(object? parameter, out int degrees)
    {
        if (parameter is int value && value is 90 or -90)
        {
            degrees = value;
            return true;
        }

        if (parameter is string text &&
            int.TryParse(text, out value) &&
            value is 90 or -90)
        {
            degrees = value;
            return true;
        }

        degrees = 0;
        return false;
    }


    private void Delete()
    {
        Deleted?.Invoke(this, EventArgs.Empty);
    }

    private void Flip()
    {
        var flipComponentParams = new FlipComponentParams(_component.Id, -_component.FlipScale);
        var eventArgs = new CircuitUpdatedEventArgs(ActionType.FlipComponent, flipComponentParams);
        ComponentChangedEvent?.Invoke(this, eventArgs);
    }

}
