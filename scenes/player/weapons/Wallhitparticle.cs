using Godot;
using System;

public partial class Wallhitparticle : GpuParticles3D
{
	// Called when the node enters the scene tree for the first time.
	public void Initialize(Vector3 initialPos, Vector3 normal){
        GlobalPosition = initialPos;
        Emitting = true;

        LookAt(normal + initialPos);
	}

	public void _on_timer_timeout(){
        QueueFree();
	}
}
