using Godot;

public partial class BaseEntity : CharacterBody3D
{



    public enum EntityState
    {
        Wander,
        Attack,
        Target,
    }

    public EntityState CurrentState = EntityState.Wander;
    public NavigationAgent3D _navigationAgent;

    public float _movementSpeed = 6.0f;
    public Vector3 _movementTargetPosition = new Vector3(-3.0f, 0.0f, 2.0f);

    public float Health = 100;

    public Vector3 WanderTarget = Vector3.Zero;

    public Vector3 MovementTarget
    {
        get { return _navigationAgent.TargetPosition; }
        set { _navigationAgent.TargetPosition = value; }
    }

    public override void _Ready()
    {
        base._Ready();

        _navigationAgent = GetNode<NavigationAgent3D>("NavigationAgent3D");

        // These values need to be adjusted for the actor's speed
        // and the navigation layout.
        _navigationAgent.PathDesiredDistance = 0.5f;
        _navigationAgent.TargetDesiredDistance = 0.5f;

        // Make sure to not await during _Ready.
        Callable.From(ActorSetup).CallDeferred();
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Input.IsActionJustPressed("interact"))
        {
            InitiateAttackState();
        }
        base._PhysicsProcess(delta);


        StateMachine();


        if (_navigationAgent.IsNavigationFinished())
        {
            return;
        }



    }

    protected void MoveTowardsTarget()
    {

        Vector3 currentAgentPosition = GlobalTransform.Origin;
        Vector3 nextPathPosition = _navigationAgent.GetNextPathPosition();

        LookAt(nextPathPosition);


        Velocity = currentAgentPosition.DirectionTo(nextPathPosition) * _movementSpeed;


        MoveAndSlide();
    }

    public async void ActorSetup()
    {
        // Wait for the first physics frame so the NavigationServer can sync.
        await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);

        // Now that the navigation map is no longer empty, set the movement target.
        MovementTarget = _movementTargetPosition;
    }

    public void StateMachine()
    {
        if (CurrentState == EntityState.Wander)
        {
            WanderState();
        }
        else if(CurrentState == EntityState.Attack){
            AttackState();
        }

    }
    virtual public void WanderState() {

        if (GlobalPosition.DistanceSquaredTo(WanderTarget) <= 10) {
            WanderTarget = Vector3.Zero;
        }
        if (WanderTarget == Vector3.Zero) {
            int tries = 0;
            while (tries < 5)
            {// dangerous
                tries += 1; // important dont forgot sob
                RandomNumberGenerator rng = new RandomNumberGenerator();

                float maxRadius = 20f;
                float theta = rng.RandfRange(0, Mathf.Tau);
                float dist = maxRadius * Mathf.Sqrt(rng.Randf());

                Vector3 pos = GlobalPosition + new Vector3(
                    dist * Mathf.Cos(theta),
                    0,
                    dist * Mathf.Sin(theta)
                );
                GD.Print($"pos: {pos}, theta: {theta}, r: {dist}");
                WanderTarget = Global.Instance.navCheck.Navcheck(pos);
                if (WanderTarget != Vector3.Zero) {
                    break;
                }
            }
        }
        MovementTarget = WanderTarget;
        MoveTowardsTarget();
    }

    virtual public void AttackState()
    {

    }

    virtual public void InitiateAttackState(){

    }

}
