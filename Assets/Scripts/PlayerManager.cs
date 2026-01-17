using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public PlayerState CurrentState { get; private set; } = PlayerState.Idle;

    public void SetState(PlayerState newState)
    {        if (CurrentState == PlayerState.Dead)
            return;

       
        if (CurrentState == PlayerState.Attacking && newState != PlayerState.Idle)
            return;

        if ((CurrentState == PlayerState.Rolling || CurrentState == PlayerState.Hurt) &&
            (newState != PlayerState.Idle && newState != PlayerState.Falling))
            return;

        CurrentState = newState;
    }

    public void ForceState(PlayerState newState)
    {
        CurrentState = newState;
    }


    public bool CanMove =>
        CurrentState != PlayerState.Attacking &&
        CurrentState != PlayerState.Hurt &&
        CurrentState != PlayerState.Dead &&
        CurrentState != PlayerState.Rolling;

    public bool CanAttack =>
        CurrentState == PlayerState.Idle ||
        CurrentState == PlayerState.Walking;


    public bool CanRoll => CanMove;

    public bool IsInvulnerable =>
        CurrentState == PlayerState.Rolling || CurrentState == PlayerState.Hurt;
}
