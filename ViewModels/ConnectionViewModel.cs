using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ProjectAttempt.ViewModels;

public partial class ConnectionViewModel : ViewModelBase
{
    public ConnectionViewModel(Guid id, ConnectorViewModel s, ConnectorViewModel t)
    {
        Id = id;
        source = s;
        target = t;

        Source.IsConnected = true;
        Target.IsConnected = true;
    }

    public Guid Id { get; }

    [ObservableProperty]
    private ConnectorViewModel source;

    [ObservableProperty]
    private ConnectorViewModel target;
}
