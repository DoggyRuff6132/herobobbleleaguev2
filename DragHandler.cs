using Godot;
using System;
using KyleGodotMath.CameraUtils;
using HeroBobbleLeague.Drag;

public partial class DragHandler : Button
{
    private Camera3D camera => (Camera3D)GetTree().GetFirstNodeInGroup("Camera");
    private IDraggable _drag;
    private Node3D _dragObject => _drag as Node3D; //we have 2 drag references so we can treat one as a movable object
    [Export] private Control _show_when_dragging;
    [Export] private Control _hide_when_dragging;
    [Export] private StringName hotkey;
    [Export] PackedScene prefab;

    private static bool _nudge_mode = false;
    private const float NUDGE_SENSITIVITY = 0.25f;
#nullable enable
    private static DragHandler? _activeDragHandler = null;
#nullable disable

    public override void _Ready()
    {
        ButtonUp += _onButtonUp;
        MouseExited += _onMouseExited;
    }

    private void _onButtonUp()
    {
        _tryPlaceUnit();
    }
    private void _onMouseExited()
    {
        if (_activeDragHandler == this) return; //prevents it from summoning whenever you exit the button
        if (ButtonPressed && Input.IsMouseButtonPressed(MouseButton.Left))
        {
            _beginDragging();
        }
    }
    
    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed(hotkey) && _activeDragHandler != this)
        {
            _beginDragging();
        }
        
        if (_activeDragHandler != this) return;
        
        if (@event.IsActionPressed("cancel"))
        {
            _clearDragVars();
        }        

        if (@event is InputEventMouseButton mb_event) //Handle all mouse inputs
        {
            if (mb_event.ButtonIndex == MouseButton.Left) // Left click
            {
                if (!mb_event.Pressed) //just released
                {
                    _tryPlaceUnit();
                }

            }
        }
    }

    Vector3? _nudge_prev;
    public override void _Process(double delta)
    {
        if (_drag == null) return;

        if (_nudge_mode)
        {
            if (Input.IsMouseButtonPressed(MouseButton.Left)){
                Vector3? nudge_new = CameraUtils.GetMousePositionOnPlane(camera, 0);
                if (_nudge_prev is Vector3 n_prev)
                {
                    if (nudge_new is Vector3 n_new){
                        Vector3 distance = n_new-n_prev;
                        _dragObject.Position += distance * NUDGE_SENSITIVITY;
                    }
                }
                
                _nudge_prev = nudge_new;
            } else
            {
                _nudge_prev = null;
            }
        }
        else if (CameraUtils.GetMousePositionOnPlane(camera, 0) is Vector3 pos)
        {
                _dragObject.Position = pos;
        }

        if (_drag.CanPlace())
        {
            _drag.SetValidLocationVisual();
        } 
        else
        {
            _drag.SetInvalidLocationVisual();
        }
    }


    private void _beginDragging()
    {
        _drag = (IDraggable)prefab.Instantiate();
        if (_dragObject != null)
        {
            AddChild(_dragObject);
            _activeDragHandler = this;
		    if (_show_when_dragging != null) _show_when_dragging.Show();
            if (_hide_when_dragging != null) _hide_when_dragging.Hide();
        }
    }

    private void _tryPlaceUnit()
    {
        if (_dragObject == null) return;
        if (!_dragObject.IsInsideTree()) return;
        if ((bool)_show_when_dragging.Get("hovering_trash")) { _clearDragVars(); return; } //TODO fix this line

        if (_drag.CanPlace())
        {
            _placeUnit();
        } else
        {
            _nudge_mode = true;
        }
    }

    private void _placeUnit()
    {
        _drag.Place(_dragObject.Position);
        _clearDragVars();
    }

    private void _clearDragVars()
    {
        if (_drag != null)
        {
            _dragObject.QueueFree();
            _drag = null;
            _activeDragHandler = null;
            _nudge_mode = false;
            _nudge_prev = null;
            if (_show_when_dragging != null) _show_when_dragging.Hide();
            if (_hide_when_dragging != null) _hide_when_dragging.Show();
        }
    }
}
