using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Avalonia;
using CommunityToolkit.Mvvm.Input;
using Nodify;
using ProjectAttempt.Models;
using ProjectAttempt.Stores;

namespace ProjectAttempt.ViewModels;

public class EditorViewModel : ViewModelBase
{
    private readonly NodeCatalogueStore _ncs;
    public EditorViewModel(NodeCatalogueStore ncs)
    {
        _ncs = ncs;

        PendingConnection = new(this);
        DisconnectConnectorCommand = new RelayCommand<ConnectorViewModel>(Disconnect);
    }


    public ObservableCollection<NodeViewModel> Nodes { get; } = [];
    public ObservableCollection<ConnectionViewModel> Connections { get; } = [];

    public PendingConnectionViewModel PendingConnection { get; }

    public ICommand DisconnectConnectorCommand { get; }

    public void AddNode(string definitionName, Point point)
    {
        NodeDefinition nodeDef = _ncs.Get(definitionName);
        NodeViewModel nvm = nodeDef.InputCount == 2
            ? new BinaryNodeViewModel(nodeDef)
            : new NodeViewModel(nodeDef);
        nvm.Location = point;
        nvm.ConnectorsChanged += OnNodeConnectorsChanged;
        nvm.Deleted += OnNodeDeleted;

        Nodes.Add(nvm);
    }

    private void OnNodeDeleted(object? sender, EventArgs e)
    {
        if (sender is not NodeViewModel node)
            throw new InvalidOperationException("The deleted node was not provided.");

        var connectors = node.Connectors.ToHashSet();
        var removedConnections = Connections
            .Where(connection => connectors.Contains(connection.Source) ||
                                 connectors.Contains(connection.Target))
            .ToArray();

        foreach (var connection in removedConnections)
            Connections.Remove(connection);

        foreach (var connector in connectors)
            connector.IsConnected = false;

        Nodes.Remove(node);
    }

    private void OnNodeConnectorsChanged(object? sender, EventArgs e)
    {
        if (sender is not NodeViewModel node)
            throw new InvalidOperationException("The node whose connectors changed was not provided.");

        var connectors = node.Connectors.ToHashSet();
        var removedConnections = Connections
            .Where(connection => connectors.Contains(connection.Source) ||
                                 connectors.Contains(connection.Target))
            .ToArray();

        foreach (var connection in removedConnections)
            Connections.Remove(connection);

        var affectedConnectors = removedConnections
            .SelectMany(connection => new[] { connection.Source, connection.Target })
            .Distinct();

        foreach (var connector in affectedConnectors)
        {
            connector.IsConnected = Connections.Any(connection =>
                connection.Source == connector || connection.Target == connector);
        }
    }

    public void Connect(ConnectorViewModel source, ConnectorViewModel target)
    {
        if (source != target)
        {
            if (source.ConnectorPosition == ConnectorPosition.Left &&
                target.ConnectorPosition == ConnectorPosition.Right)
            {
                (source, target) = (target, source);
            }

            Connections.Add(new ConnectionViewModel(source, target));
        }
    }

    private void Disconnect(ConnectorViewModel connector)
    {
        var connection = Connections.First(x => x.Source == connector || x.Target == connector);
        connection.Source.IsConnected = false;  // This is not correct if there are multiple connections to the same connector
        connection.Target.IsConnected = false;
        Connections.Remove(connection);
    }

}
