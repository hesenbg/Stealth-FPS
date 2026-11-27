public abstract class EnemyState : BaseState<EnemyStateMachine.EnemyState>
{
    protected EnemyStateMachineContext context;

    public EnemyState(EnemyStateMachineContext _context, EnemyStateMachine.EnemyState statekey) : base(statekey)
    {
        context = _context;
    }

    protected bool SetDestination(UnityEngine.Vector3 target)
    {
        return context.SetDestination(target, StateKey);
    }
}