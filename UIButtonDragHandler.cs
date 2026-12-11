using Godot;
using System;

namespace HeroBobbleLeague.Drag;

public partial class UIButtonDragHandler : BaseDragHandler
{
    public override void _Ready()
    {
        Connect("button_up", new Callable(this, nameof(_onButtonUp)));
        Connect("mouse_exited", new Callable(this, nameof(_onMouseExited)));
    }

    private void _onButtonUp()
    {
        _tryCompleteDrag();
    }
    private void _onMouseExited()
    {
        if (_activeDragHandler == this) return; //prevents it from summoning whenever you exit the button
        if ((bool)Get("button_pressed") && Input.IsMouseButtonPressed(MouseButton.Left))
        {
            _beginDragging();
        }
    }
    

    protected override void _completeDrag()
    {
        _drag.Place(_dragObject.Position);
        _clearDragVars();
    }
}
