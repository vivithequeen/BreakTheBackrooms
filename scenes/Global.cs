using Godot;
using System;
public partial class Global : Node
{

    public static Global Instance { get; private set; }
    public Main mainScene;
    public CharacterBody3D player;
    public GameUi gameUi;
    public NavigationCheck navCheck;


    public bool mainSceneReady;

    public RandomNumberGenerator rng;

    public int Money;
    public override void _Ready()
    {
        Instance = this;
        rng = new RandomNumberGenerator();
    }
}
