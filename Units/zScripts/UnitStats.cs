using Godot;
using System;

namespace HeroBobbleLeague.UnitStats;

[GlobalClass]
public partial class UnitStats : Resource
{
    [Export] public int Health;
    [Export] public int Damage;
    [Export] public int Cost;
    [Export] public int MaxForce;
}