using UnityEngine;
using static Define;

public class MeleeCombatState : PlayerCombatState
{
    private int _comboCounter;
    private bool _isAttacking;
    private bool _nextAttackBuffered;
    private bool _comboWindowOpen;

    public MeleeCombatState(PlayerCombat context) : base(context) { }

    public override void EnterState()
    {
        ResetCombo();
    }

    public override void ExitState()
    {
        ResetCombo();
    }

    public override void OnAttackInput()
    {
        // 공격 중이 아니면 1타 시작
        if (!_isAttacking)
        {
            _isAttacking = true;
            _comboCounter = 0;
            PlayAttackAnimation(_comboCounter);
        }
        // 콤보 윈도우가 열려있으면 다음 공격 예약
        else if (_comboWindowOpen)
        {
            _nextAttackBuffered = true;
        }
    }

    public override void OnAnimationEvent(CombatEventType eventType)
    {
        // Animation Event를 문자열이나 Enum으로 받아 분기 처리
        switch (eventType)
        {
            case CombatEventType.EnableHit:
                _comboWindowOpen = true;
                _ctx.CurrentWeapon?.EnableHit();
                break;
            case CombatEventType.DisableHit:
                _ctx.CurrentWeapon?.DisableHit();
                CheckCombo();
                break;
            case CombatEventType.AttackEnd:
                ResetCombo();
                break;
        }
    }

    private void PlayAttackAnimation(int index)
    {
        _nextAttackBuffered = false;
        _ctx.AnimationController.PlayAttackAnimation(index);
    }

    private void CheckCombo()
    {
        _comboWindowOpen = false;

        // 예약된 공격이 있고, 콤보가 남아있다면 다음 공격 실행
        if (_nextAttackBuffered && _comboCounter < _ctx.GetWeaponMaxCombo() - 1)
        {
            _comboCounter++;
            Debug.Log(_comboCounter);
            PlayAttackAnimation(_comboCounter);
        }
        else
        {
            // 예약 없으면 종료 대기 (AttackEnd 이벤트가 와서 ResetCombo 호출함)
        }
    }

    private void ResetCombo()
    {
        _comboCounter = 0;
        _isAttacking = false;
        _nextAttackBuffered = false;
        _comboWindowOpen = false;
        _ctx.AnimationController.SetComboIndex(0);
    }
}
