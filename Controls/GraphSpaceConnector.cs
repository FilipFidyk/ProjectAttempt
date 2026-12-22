using System;
using Avalonia;
using Nodify;
using Nodify.Compatibility;

namespace ProjectAttempt.Controls;

public class GraphSpaceConnector : Connector
{
    protected override Type StyleKeyOverride => typeof(Connector);

    protected override void OnConnectorDrag(Vector offset, MouseEventArgs e)
    {
        var editor = Editor
            ?? throw new InvalidOperationException("The connector is not attached to an editor.");

        var viewportTransform = editor.ViewportTransform.Value;
        if (!viewportTransform.HasInverse)
            throw new InvalidOperationException("The editor viewport transform cannot be inverted.");

        Point viewportPosition = e.GetPosition(editor);
        Point graphPosition = viewportTransform.Invert().Transform(viewportPosition);
        base.OnConnectorDrag(graphPosition - Anchor, e);
    }
}
