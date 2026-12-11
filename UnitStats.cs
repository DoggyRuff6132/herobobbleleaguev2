using Godot;
using System;

namespace HeroBobbleLeague.UnitData;

[GlobalClass]
public partial class UnitData : Resource
{
    public int Health;
    public int Damage;
    public int Cost;
    public int MaxForce;
}