using Kaco.InputSystem;
using Kaco.Player;
using UnityEngine;

[RequireComponent(typeof(InputReader))]
public class PlayerCombat : MonoBehaviour
{
    [SerializeField] private Transform _weaponHolster; // 무기 장착 위치
    private RuntimeEquipment _equipment; // 장비 데이터

    public PlayerAnimationController AnimationController { get; private set; }
    public WeaponBase CurrentWeapon { get; private set; }

    public bool IsAiming { get; set; }

    private PlayerCombatState _currentState;
    private MeleeCombatState _meleeState;
    private RangedCombatState _rangedState;

    private void Awake()
    {
        AnimationController = GetComponent<PlayerAnimationController>();
        _meleeState = new MeleeCombatState(this);
        _rangedState = new RangedCombatState(this);
        _currentState = _meleeState;
    }

    private void Start()
    {
        var controller = GetComponent<InventoryController>();
        if (controller != null) 
        {
            _equipment = controller.Equipment;

            _equipment.OnEquipmentSlotChanged += UpdateWeaponVisual;
        }
    }

    private void OnDisable()
    {
        if (_equipment != null)
        {
            _equipment.OnEquipmentSlotChanged -= UpdateWeaponVisual;
        }
    }

    private void UpdateWeaponVisual(Define.EquipmentType type, InventoryItem item)
    {
        if (type != Define.EquipmentType.Weapon) return;

        // 1. 기존 무기 제거
        if (CurrentWeapon != null)
        {
            Destroy(CurrentWeapon.gameObject);
            CurrentWeapon = null;
        }

        // 2. 무기 해제 상태거나 프리팹이 없으면 종료
        if (item.IsEmpty || !(item.item is WeaponSO weaponData) || weaponData.weaponPrefab == null)
        {
            AnimationController.SetWeaponType(0); 
            UpdateCombatState(null);
            Debug.Log("kk");
            return;
        }

        // 3. 새 무기 생성 및 초기화
        GameObject weaponObj = Instantiate(weaponData.weaponPrefab, _weaponHolster);
        CurrentWeapon = weaponObj.GetComponent<WeaponBase>();

        if (CurrentWeapon != null)
        {
            int weaponTypeInt = (int)weaponData.type;
            AnimationController.SetWeaponType(weaponTypeInt);
            Debug.Log(weaponTypeInt);
            CurrentWeapon.Init(weaponData);
        }

        UpdateCombatState(weaponData);
    }
     
    public void OnAttackInput()
    {
        _currentState?.OnAttackInput();
    }

    public void SetAiming(bool active)
    {
        _currentState?.OnAimInput(active);
    }

    public int GetWeaponMaxCombo()
    {
        if (CurrentWeapon != null && CurrentWeapon.WeaponData is MeleeWeaponSO meleeData)
        {
            return meleeData.maxCombo;

        }

        return 0;
    }

    private void SwitchState(PlayerCombatState newState)
    {
        _currentState?.ExitState();
        _currentState = newState;
        _currentState.EnterState();
    }

    private void UpdateCombatState(WeaponSO weaponData)
    {
        switch (weaponData)
        {
            case RangedWeaponSO:
                SwitchState(_rangedState);
                break;

            case MeleeWeaponSO:
                SwitchState(_meleeState);
                break;

            default:
                SwitchState(_meleeState);
                break;
        }
    }

    public void OnAnimationEvent(int eventID)
    {
        Define.CombatEventType evt = (Define.CombatEventType)eventID;
        _currentState?.OnAnimationEvent(evt);
    }

    public void EnableHit() => OnAnimationEvent(1);
    public void DisableHit() => OnAnimationEvent(2);
    public void OnAttackEnd() => OnAnimationEvent(3);
}

