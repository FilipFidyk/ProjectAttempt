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
    private readonly Circuit _circuit;
    public EditorViewModel(NodeCatalogueStore ncs, Circuit circuit)
    {
        _ncs = ncs;
        _circuit = circuit;
        _circuit.CircuitUpdatedEvent += OnCircuitUpdated;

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
        _circuit.AddComponent(nodeDef, point);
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

            _circuit.AddConnection(source.Id, target.Id);
        }
    }

    private void Disconnect(ConnectorViewModel? connector)
    {
        if (connector is null) throw new InvalidOperationException(nameof(connector) + "shouldn't be null");

        var connection = Connections.First(x => x.Source == connector || x.Target == connector);
        connection.Source.IsConnected = false;  // This is not correct if there are multiple connections to the same connector
        connection.Target.IsConnected = false;
        Connections.Remove(connection);
    }


    private void OnComponentChanged(object? sender, CircuitUpdatedEventArgs e)
    {
        switch (e.Action)
        {
            case ActionType.MoveComponent:
                var moveComponentParams = e.Parameters as MoveComponentParams;
                _circuit.MoveComponent(moveComponentParams!.Id, moveComponentParams!.Location);
                break;
            case ActionType.FlipComponent:
                var flipComponentParams = e.Parameters as FlipComponentParams;
                _circuit.FlipComponent(flipComponentParams!.Id, flipComponentParams!.FlipScale);
                break;
            case ActionType.RotateComponent:
                var rotateComponentParams = e.Parameters as RotateComponentParams;
                _circuit.RotateComponent(rotateComponentParams!.Id, rotateComponentParams!.RotateAngle);
                break;
            case ActionType.DeleteComponent:
                var deleteComponentParams = e.Parameters as DeleteComponentParams;
                _circuit.DeleteComponent(deleteComponentParams!.Id);
                break;
            default:
                throw new NotSupportedException();

        }
    }

    private void OnCircuitUpdated(object? sender, CircuitUpdatedEventArgs e)
    {
        switch (e.Action)
        {
            case ActionType.AddComponent:
                var addComponentParams = e.Parameters as AddComponentParams;
                var component = addComponentParams!.Component;
                NodeViewModel nvm = component.InputCount == 2
                    ? new BinaryNodeViewModel(component)
                    : new NodeViewModel(component);

                nvm.ComponentChangedEvent += OnComponentChanged;
                nvm.ConnectorsChanged += OnNodeConnectorsChanged;

                Nodes.Add(nvm);
                break;
            case ActionType.MoveComponent:
                var moveComponentParams = e.Parameters as MoveComponentParams;
                var nodeToMove = Nodes.Single(x => x.Id == moveComponentParams!.Id);
                nodeToMove.NotifyLocationChanged();
                break;
            case ActionType.FlipComponent:
                var flipComponentParams = e.Parameters as FlipComponentParams;
                var nodeToFlip = Nodes.Single(x => x.Id == flipComponentParams!.Id);
                nodeToFlip.NotifyFlipScaleChanged();
                break;
            case ActionType.RotateComponent:
                var rotateComponentParams = e.Parameters as RotateComponentParams;
                var nodeToRotate = Nodes.Single(x => x.Id == rotateComponentParams!.Id);
                nodeToRotate.NotifyRotateAngleChanged(rotateComponentParams!.RotateAngle);
                break;
            case ActionType.DeleteComponent:
                var deleteComponentParams = e.Parameters as DeleteComponentParams;
                var node = Nodes.Single(x => x.Id == deleteComponentParams!.Id);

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
                break;
            case ActionType.AddConnection:
                var addConnectionParams = e.Parameters as AddConnectionParams;
                var sourceConnector = Nodes
                    .SelectMany(node => node.Connectors)
                    .Single(connector => connector.Id == addConnectionParams!.SourceId);
                var targetConnector = Nodes
                    .SelectMany(node => node.Connectors)
                    .Single(connector => connector.Id == addConnectionParams!.TargetId);

                Connections.Add(new ConnectionViewModel(sourceConnector, targetConnector));
                break;
            default:
                throw new NotSupportedException();
        }
    }

}
