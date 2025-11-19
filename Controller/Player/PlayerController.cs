using Kaco.InputSystem;
using Kaco.UI.Inventory;
using Kaco.Player;
using System.Collections.Generic;
using UnityEngine;
//onAttackPerformed->Attack->OnAttack->Animation
public class PlayerController : MonoBehaviour
{
    private InputReader _inputReader;

    private PlayerMovement _movement;
    private PlayerCombat _combat;
    private PlayerStat _playerStat;

    public float WalkSpeed { get; private set; }
    public float RunSpeed { get; private set; }
    public float SprintSpeed { get; private set; }

    private void Awake()
    {
        _inputReader = GetComponent<InputReader>();
        _movement = GetComponent<PlayerMovement>();
        _combat = GetComponent<PlayerCombat>();
        _playerStat = GetComponent<PlayerStat>();

        UpdateMovementSpeeds(_playerStat.CurrentStats);
    }

    private void UpdateMovementSpeeds(Stat newStats)
    {
        WalkSpeed = newStats.MoveSpeed;
        RunSpeed = newStats.RunSpeed;
        SprintSpeed = newStats.SprintSpeed;
    }

    private void OnEnable()
    {
        _playerStat.OnStatsUpdated += UpdateMovementSpeeds;
        _inputReader.onAttackPerformed += HandleAttackInput;
    } 

    private void OnDisable()
    {
        _inputReader.onAttackPerformed -= HandleAttackInput;
        _playerStat.OnStatsUpdated -= UpdateMovementSpeeds;
    }

    private void HandleAttackInput()
    {
        // 전투 로직은 Combat에게 전적으로 위임
        _combat.OnAttackInput();
    }

}
