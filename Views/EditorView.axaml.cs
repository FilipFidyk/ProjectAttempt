using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Nodify;
using ProjectAttempt;
using ProjectAttempt.ViewModels;


namespace ProjectAttempt.Views;

public partial class EditorView : UserControl
{
    public EditorView()
    {
        InitializeComponent();

        NodeContextPopup.OverlayInputPassThroughElement = Editor;
        DragDrop.SetAllowDrop(Editor, true);
        Editor.AddHandler(DragDrop.DragOverEvent, OnDragOver);
        Editor.AddHandler(DragDrop.DropEvent, OnDrop);
        Editor.AddHandler(
            InputElement.PointerPressedEvent,
            OnEditorPointerPressed,
            Avalonia.Interactivity.RoutingStrategies.Tunnel);
    }

    private void OnEditorPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(Editor).Properties.IsLeftButtonPressed)
        {
            NodeContextPopup.IsOpen = false;
            return;
        }

        if (!e.GetCurrentPoint(Editor).Properties.IsRightButtonPressed)
            return;

        for (var visual = e.Source as Visual;
             visual is not null;
             visual = visual.GetVisualParent())
        {
            if (visual is ItemContainer item)
            {
                NodeContextPopup.PlacementTarget = item;
                NodeContextPopup.IsOpen = true;
                NodeContextPopup.DataContext = item.DataContext;
                break;
            }
        }
    }

    private void OnNodeMenuItemClick(object? sender, RoutedEventArgs e)
    {
        NodeContextPopup.IsOpen = false;
    }

    private void OnDrop(object? sender, DragEventArgs e)
    {
        string? definitionName = e.DataTransfer.TryGetValue(NodeDragFormats.DefinitionId);
        if (string.IsNullOrWhiteSpace(definitionName))
            return;

        Point pointerPos = e.GetPosition(Editor);
        var evm = DataContext as EditorViewModel;

        var graphToViewport = Editor.ViewportTransform.Value;
        if (!graphToViewport.HasInverse)
            throw new InvalidOperationException("The editor viewport transform cannot be inverted.");

        Point graphPoint = graphToViewport.Invert().Transform(pointerPos);
        evm!.AddNode(definitionName, graphPoint);
    }

    private void OnDragOver(object? sender, DragEventArgs e)
    {
        string? definitionName = e.DataTransfer.TryGetValue(NodeDragFormats.DefinitionId);
        if (!string.IsNullOrWhiteSpace(definitionName))
        {
            e.DragEffects = DragDropEffects.Copy;
        }
        else
        {
            e.DragEffects = DragDropEffects.None;
        }
    }
}