using Godot;
using System;

public partial class Interactable : Node3D
{

    [Export] String methodName;
    [Export] Node methodOwner;
    [Export] String hoverText;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
    }

    public virtual void Interact()
    {
        GD.Print("shits working");
        if (methodOwner.HasMethod(methodName))
        {
            methodOwner.Call(methodName);
        }

    }

    public virtual String GetText(){
        return hoverText;
    }
}
