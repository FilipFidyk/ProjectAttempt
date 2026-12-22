using System;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using Nodify;

namespace ProjectAttempt.ViewModels;

public partial class ConnectorViewModel : ViewModelBase
{

    public ConnectorViewModel(Guid id, ConnectorPosition position)
    {
        Id = id;
        connectorPosition = position;
    }

    public Guid Id { get; }

    [ObservableProperty]
    private string title = string.Empty;

    [ObservableProperty]
    private Point anchor;

    [ObservableProperty]
    private bool isConnected;

    [ObservableProperty]
    private double opacity;

    [ObservableProperty]
    private ConnectorPosition connectorPosition;
}
