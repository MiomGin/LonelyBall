using UnityEngine;

// Player ¸÷×´Ì¬»ùÀà
public abstract class PlayerState
{
    protected PlayerController player;

    public PlayerState(PlayerController _player)
    {
        this.player = _player;
    }

    public virtual void Enter() { }
    public virtual void Update() { }
    public virtual void FixedUpdate() { }
    public virtual void Exit() { }

}
