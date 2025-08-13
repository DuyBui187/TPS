using UnityEngine;
using Controller;

[DisallowMultipleComponent]
[RequireComponent(typeof(MovePlayerInput))]
[RequireComponent(typeof(CharacterMover))]
[RequireComponent(typeof(PlayerShooting))]
[RequireComponent(typeof(PlayerAnimation))]
public class PlayerControl : SingletonMonobehaviour<PlayerControl>
{
    #region === Subsystem References ===

    public MovePlayerInput movePlayerInput { get; private set; }
    public CharacterMover characterMover { get; private set; }
    public PlayerShooting shooting { get; private set; }
    public PlayerAnimation anim { get; private set; }
    public PlayerStats stats { get; private set; }

    #endregion

    #region === Unity Lifecycle ===

    // Assign all required component references
    protected override void Awake()
    {
        base.Awake();

        movePlayerInput = GetComponent<MovePlayerInput>();
        characterMover = GetComponent<CharacterMover>();
        shooting = GetComponent<PlayerShooting>();
        anim = GetComponent<PlayerAnimation>();
        stats = GetComponent<PlayerStats>();
    }

    #endregion
}
