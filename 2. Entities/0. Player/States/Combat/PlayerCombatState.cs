using static Define;

public abstract class PlayerCombatState
{
    protected PlayerCombat _ctx; // Context

    public PlayerCombatState(PlayerCombat context)
    {
        _ctx = context;
    }

    public abstract void EnterState();
    public abstract void ExitState();

    public virtual void OnAttackInput() { }
    public virtual void OnAimInput(bool isAiming) { }
    public virtual void OnAnimationEvent(CombatEventType eventType) { }
}
