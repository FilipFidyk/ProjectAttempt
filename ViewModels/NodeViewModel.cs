using System;
using System.Collections.Generic;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls.Templates;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Nodify;
using ProjectAttempt.Models;

namespace ProjectAttempt.ViewModels;

public partial class NodeViewModel : ViewModelBase
{
    private Point _location;
    private int _rotationAngle;

    [ObservableProperty]
    private bool _isSelected;

    public NodeViewModel(NodeDefinition nodeDef)
    {
        _location = default;

        LeftConnector = new(ConnectorPosition.Left);
        RightConnector = new(ConnectorPosition.Right);
        DataTemplate = nodeDef.PreviewTemplate;
        RotateCommand = new RelayCommand<object?>(Rotate, CanRotate);
        FlipCommand = new RelayCommand(Flip);
        DeleteCommand = new RelayCommand(Delete);
    }

    private void Delete()
    {
        throw new NotImplementedException();
    }

    private void Flip()
    {
        throw new NotImplementedException();
    }

    public ConnectorViewModel LeftConnector { get; }
    public ConnectorViewModel RightConnector { get; }
    public ICommand RotateCommand { get; }
    public event EventHandler? Rotated;

    public virtual IEnumerable<ConnectorViewModel> Connectors
    {
        get
        {
            yield return LeftConnector;
            yield return RightConnector;
        }
    }
    public ICommand FlipCommand { get; }
    public ICommand DeleteCommand { get; }

    public int RotationAngle
    {
        get => _rotationAngle;
        private set => SetProperty(ref _rotationAngle, value);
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
        Rotated?.Invoke(this, EventArgs.Empty);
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

    partial void OnIsSelectedChanged(bool value)
    {
        SetConnectorOpacity(value ? 1 : 0);
    }

    protected virtual void SetConnectorOpacity(double opacity)
    {
        LeftConnector.Opacity = opacity;
        RightConnector.Opacity = opacity;
    }

    public IDataTemplate DataTemplate { get; }
    public Point Location
    {
        get => _location;
        set
        {
            var snapped = new Point(
                Math.Round(value.X / Constants.GridSize) * Constants.GridSize,
                Math.Round(value.Y / Constants.GridSize) * Constants.GridSize);

            SetProperty(ref _location, snapped);
        }
    }

}
