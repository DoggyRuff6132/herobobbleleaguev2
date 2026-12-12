using Godot;
using System;
using HeroBobbleLeague.Drag;
using System.Collections.Generic;

public partial class HoverUnit : Node3D, IDraggable
{
    [Export] private Area3D collider;
    [Export] private PackedScene boardUnit;
    [Export] private MeshInstance3D mesh;
    private List<Area3D> _areas_entered = [];

    readonly Color VALID_COLOR = new Color(1,1,1,0.5f);
    readonly Color INVALID_COLOR = new Color(1,0,0,0.5f);

    public override void _Ready()
    {
        collider.AreaEntered += (area) => _areas_entered.Add(area);
        collider.AreaExited += (area) => _areas_entered.Remove(area);
    }

    public bool HasValidLocation()
    {
        return _areas_entered.Count == 0;
    }

    public void Place(Vector3 pos)
    {
        BoardUnit instance = boardUnit.Instantiate() as BoardUnit;
        GetParent().AddChild(instance);
        instance.Position = pos;
    }

    public void SetInvalidLocationVisual()
    {
        var mat = new StandardMaterial3D
        {
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            AlbedoColor = INVALID_COLOR
        };
        mesh.MaterialOverride = mat;
        
    }

    public void SetValidLocationVisual()
    {
        var mat = new StandardMaterial3D
        {
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            AlbedoColor = VALID_COLOR
        };
        mesh.MaterialOverride = mat;
    }
}