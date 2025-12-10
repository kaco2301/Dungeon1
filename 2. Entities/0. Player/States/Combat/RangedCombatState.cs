using static Define;

public class RangedCombatState : PlayerCombatState
{
    private bool _isAiming;

    public RangedCombatState(PlayerCombat context) : base(context) { }

    public override void EnterState()
    {
        _isAiming = false;
        // 활 장착 애니메이션 등 처리
    }

    public override void ExitState()
    {
        // 조준 해제, 활 넣기 등
        if (_isAiming) SetAiming(false);
    }

    public override void OnAimInput(bool isAiming)
    {
        SetAiming(isAiming);
    }

    public override void OnAttackInput()
    {
        // 조준 중에만 발사 가능하게 할 것인지, 지향 사격도 가능한지 결정
        if (_isAiming)
        {
            // 발사 애니메이션 재생 -> 애니메이션 이벤트로 실제 발사(Fire)
            _ctx.AnimationController.PlayAttackAnimation(0); // 0번은 일반 사격
        }
    }

    public override void OnAnimationEvent(CombatEventType eventType)
    {
        if (eventType == CombatEventType.Shoot)
        {
            // 실제 화살 발사 로직 (WeaponBase를 RangedWeapon으로 캐스팅해서 호출)
            if (_ctx.CurrentWeapon is RangedWeapon rangedWeapon)
            {
                rangedWeapon.FireProjectile();
            }
        }
    }

    private void SetAiming(bool active)
    {
        _isAiming = active;
        _ctx.IsAiming = active; // PlayerCombat의 상태 업데이트 (PlayerController 등이 참조)

        // 애니메이터에 조준 상태 전달 (Blend Tree 사용)
        // _ctx.AnimationController.SetAiming(active);
    }
}