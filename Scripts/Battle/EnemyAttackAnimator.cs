using Godot;
using System;

public partial class EnemyAttackAnimator : Node
{
    private EnemyBattle _enemy;
    private Vector3 _originalPosition;

    private enum State { Idle, Windup, Moving, AtTarget, Returning }
    private State _state = State.Idle;

    private AttackData _currentAttack;
    private CharacterBattle _currentTarget;
    private Action _onHit;
    private Action _onFinished;

    private float _timer = 0f;
    private Tween _tween;

    public void Initialize(EnemyBattle enemy)
    {
        _enemy = enemy;
        _originalPosition = enemy.GlobalPosition;
    }

    public void PlayAttack(AttackData attack, CharacterBattle target, Action onHit, Action onFinished = null)
    {
        _currentAttack = attack;
        _currentTarget = target;
        _onHit = onHit;
        _onFinished = onFinished;
        _originalPosition = _enemy.GlobalPosition;

        if (attack.Type == AttackData.AttackType.Melee)
            StartWindup();
        else
            StartRangedWindup();
    }

    private void StartWindup()
    {
        _state = State.Windup;
        _timer = _currentAttack.WindupDuration;
        GD.Print($"{_enemy.Stats.CharacterName} winding up → {_currentTarget.Stats.CharacterName}!");
    }

    private void StartRangedWindup()
    {
        _state = State.Windup;
        _timer = _currentAttack.ProjectileWindup;
    }

    public override void _Process(double delta)
    {
        if (_state == State.Idle) return;

        float dt = (float)delta;

        switch (_state)
        {
            case State.Windup:
                _timer -= dt;
                if (_timer <= 0f)
                {
                    if (_currentAttack.Type == AttackData.AttackType.Melee)
                        StartMoving();
                    else
                        LaunchProjectile();
                }
                break;

            case State.AtTarget:
                _timer -= dt;
                if (_timer <= 0f)
                    StartReturning();
                break;
        }
    }

    private void StartMoving()
    {
        _state = State.Moving;
        Vector3 targetPos = _currentTarget.GlobalPosition + new Vector3(0, 0, 1f);
        float distance = _enemy.GlobalPosition.DistanceTo(targetPos);
        float duration = distance / _currentAttack.MoveSpeed;

        _tween = CreateTween();
        _tween.TweenProperty(_enemy, "global_position", targetPos, duration);
        _tween.Finished += OnArrivedAtTarget;
    }

    private void OnArrivedAtTarget()
    {
        if (_currentAttack.HitDelay <= 0f)
        {
            HitTarget();
        }
        else
        {
            _state = State.AtTarget;
            _timer = _currentAttack.HitDelay;
        }
    }

    private void HitTarget()
    {
        GD.Print($"HitTarget called!");

        _onHit?.Invoke();
        _state = State.AtTarget;
        _timer = _currentAttack.TimeAtTarget;
    }

    private void StartReturning()
    {
        _state = State.Returning;
        float distance = _enemy.GlobalPosition.DistanceTo(_originalPosition);
        float duration = distance / _currentAttack.ReturnSpeed;

        _tween = CreateTween();
        _tween.TweenProperty(_enemy, "global_position", _originalPosition, duration);
        _tween.Finished += OnReturnFinished;
    }

    private void OnReturnFinished()
    {
        _state = State.Idle;
        _onFinished?.Invoke();
    }

    private void LaunchProjectile()
    {
        var projectile = new MeshInstance3D();
        projectile.Mesh = new SphereMesh();
        projectile.GlobalPosition = _enemy.GlobalPosition;
        _enemy.GetParent().AddChild(projectile);

        float distance = projectile.GlobalPosition.DistanceTo(_currentTarget.GlobalPosition);
        float duration = distance / _currentAttack.ProjectileSpeed;

        var tween = CreateTween();
        tween.TweenProperty(projectile, "global_position", _currentTarget.GlobalPosition, duration);
        tween.Finished += () =>
        {
            _onHit?.Invoke();
            projectile.QueueFree();
            _state = State.Idle;
            _onFinished?.Invoke();
        };
    }
}