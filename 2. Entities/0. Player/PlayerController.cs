using Kaco.InputSystem;
using Kaco.Player;
using UnityEngine;

//onAttackPerformed->Attack->OnAttack->Animation
public class PlayerController : MonoBehaviour
{
    [SerializeField]private InputReader _inputReader;

    private PlayerMovement _movement;
    private PlayerCombat _combat;
    private PlayerInteractor _interactor;
    private PlayerAnimationController _animation;

    public bool CanMove { get; set; } = true;
    public bool CanAttack { get; set; } = true;
    public bool CanInteract { get; set; } = true;

    private void Awake()
    {
        _inputReader = GetComponent<InputReader>(); 
        _movement = GetComponent<PlayerMovement>();
        _combat = GetComponent<PlayerCombat>();
        _interactor = GetComponent<PlayerInteractor>();
    }

    private void OnEnable()
    {
        if (_inputReader == null) return;

        //Movement
        _inputReader.onJumpPerformed += HandleJump;
        _inputReader.onSprintActivated += HandleSprintStart;
        _inputReader.onSprintDeactivated += HandleSprintEnd;
        _inputReader.onCrouchActivated += HandleCrouchStart;
        _inputReader.onCrouchDeactivated += HandleCrouchEnd;
        _inputReader.onWalkToggled += HandleWalkToggle;

        //Combat
        _inputReader.onAttackPerformed += HandleAttack;

        //Interactor
        _inputReader.onInteractPerformed += HandleInteractTap;
        _inputReader.onInteractHoldStarted += HandleInteractHold;
        _inputReader.onInteractHoldCanceled += HandleInteractHoldCancel;
    } 

    private void OnDisable()
    {
        if (_inputReader == null) return;

        //Movement
        _inputReader.onJumpPerformed -= HandleJump;
        _inputReader.onSprintActivated -= HandleSprintStart;
        _inputReader.onSprintDeactivated -= HandleSprintEnd;
        _inputReader.onCrouchActivated -= HandleCrouchStart;
        _inputReader.onCrouchDeactivated -= HandleCrouchEnd;
        _inputReader.onWalkToggled -= HandleWalkToggle;

        //Combat
        _inputReader.onAttackPerformed -= HandleAttack;

        //Interactor
        _inputReader.onInteractPerformed -= HandleInteractTap;
        _inputReader.onInteractHoldStarted -= HandleInteractHold;
        _inputReader.onInteractHoldCanceled -= HandleInteractHoldCancel;
    }

    private void HandleJump()
    {
        if (CanMove && _movement != null)
            _movement.DoJump();
    }

    private void HandleSprintStart()
    {
        if (CanMove && _movement != null)
            _movement.OnSprintActivated();
    }

    private void HandleSprintEnd()
    {
        if (_movement != null)
            _movement.OnSprintDeactivated();
    }

    private void HandleCrouchStart()
    {
        if (CanMove && _movement != null)
            _movement.OnCrouchActivated();
    }

    private void HandleCrouchEnd()
    {
        if (_movement != null)
            _movement.OnCrouchDeactivated();
    }

    private void HandleWalkToggle()
    {
        // _movement.ToggleWalk(); 
    }

    private void HandleAttack()
    {
        // UI가 열려있거나, 상호작용 중이면 공격 불가
        if (!CanAttack || UI_Utility.IsPointerOverUI()) return;

        if (_combat != null)
            _combat.OnAttackInput();
    }

    private void HandleInteractTap()
    {
        if (!CanInteract || _interactor == null) return;
        _interactor.HandleTap(); // PlayerInteractor에 public으로 열어줘야 함
    }

    private void HandleInteractHold()
    {
        if (!CanInteract || _interactor == null) return;
        _interactor.HandleHold(); // PlayerInteractor에 public으로 열어줘야 함
    }

    private void HandleInteractHoldCancel()
    {
        if (_interactor != null)
            _interactor.ResetHold();
    }

}
