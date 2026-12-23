using Godot;

public partial class DeathMoth : BaseEntity
{
    private enum AttackPhase { PickSpot, Move, Shoot }

    [Export] public float MinRadius = 5f;      // set equal to MaxRadius for the circle's edge only
    [Export] public float MaxRadius = 10f;
    [Export] public int ShotsPerBurst = 3;
    [Export] public float TimeBetweenShots = 0.3f;
    [Export] public float WindupTime = 0.4f;   // pause after arriving
    [Export] public float MaxMoveTime = 4f;    // stops it getting stuck forever

    private AttackPhase _phase = AttackPhase.PickSpot;
    private float _timer = 0f;
    private int _shotsFired = 0;
    private readonly RandomNumberGenerator _rng = new();

    public override void _Ready()
    {
        // BaseEntity already sets up the navigation agent
        base._Ready();
        GetNode<AnimatedSprite3D>("AnimatedSprite3D").Play("walk");
    }

    public override void InitiateAttackState()
    {
        CurrentState = EntityState.Attack;
        _phase = AttackPhase.PickSpot;
    }

    public override void AttackState()
    {
        float delta = (float)GetPhysicsProcessDeltaTime();

        switch (_phase)
        {
            case AttackPhase.PickSpot:
                if (TryPickSpot(out Vector3 spot))
                {
                    MovementTarget = spot;
                    _timer = 0f;
                    _phase = AttackPhase.Move;
                }
                else
                {
                    StartShooting(); // no valid spot, so shoot from here
                }
                break;

            case AttackPhase.Move:
                _timer += delta;
                if (_navigationAgent.IsNavigationFinished() || _timer >= MaxMoveTime)
                {
                    StartShooting();
                }
                else
                {
                    MoveTowardsTarget();
                }
                break;

            case AttackPhase.Shoot:
                FacePlayer();
                _timer -= delta;
                if (_timer > 0f) break;

                if (_shotsFired < ShotsPerBurst)
                {
                    SpawnProjectile();
                    _shotsFired++;
                    _timer = TimeBetweenShots;
                }
                else
                {
                    _phase = AttackPhase.PickSpot; // repeat
                }
                break;
        }
    }

    private void StartShooting()
    {
        Velocity = Vector3.Zero;
        _shotsFired = 0;
        _timer = WindupTime;
        _phase = AttackPhase.Shoot;
    }

    private bool TryPickSpot(out Vector3 spot)
    {
        Vector3 center = Global.Instance.player.GlobalPosition;

        for (int i = 0; i < 5; i++)
        {
            float theta = _rng.RandfRange(0, Mathf.Tau);
            // sqrt of the squared range spreads points evenly over the ring
            float dist = Mathf.Sqrt(_rng.RandfRange(MinRadius * MinRadius, MaxRadius * MaxRadius));

            Vector3 pos = center + new Vector3(dist * Mathf.Cos(theta), 0, dist * Mathf.Sin(theta));
            spot = Global.Instance.navCheck.Navcheck(pos);

            if (spot != Vector3.Zero) return true;
        }

        spot = Vector3.Zero;
        return false;
    }

    private void FacePlayer()
    {
        Vector3 target = Global.Instance.player.GlobalPosition;
        target.Y = GlobalPosition.Y; // don't tilt up or down

        if (!GlobalPosition.IsEqualApprox(target))
        {
            LookAt(target);
        }
    }

    public void SpawnProjectile()
    {
        var scene = GD.Load<PackedScene>("res://scenes/entities/entity_projectile.tscn");
        var projectile = scene.Instantiate<EntityProjectile>();
        Global.Instance.mainScene.AddChild(projectile);

        Vector3 origin = GlobalPosition + new Vector3(0, 1, 0);
        Vector3 direction = (Global.Instance.player.GlobalPosition - origin).Normalized();
        projectile.Initialize(origin, direction);
    }
}
