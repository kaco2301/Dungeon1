using Kaco.UI.Inventory;
using System;
using System.Collections.Generic;
using UnityEngine;
//Stat 수정기
[RequireComponent(typeof(Health))]
public class PlayerStat : MonoBehaviour
{
    [SerializeField] private PlayerStatSO baseStatSO;
    [SerializeField] private EquipmentSO equipmentData;
    [SerializeField] private Stat currentStats = new();

    public Stat CurrentStats => currentStats; 
    public float CurrentCombatPower { get; private set; }
    public int Exp { get; set; }
    public int Gold { get; set; }

    public event Action<Stat> OnStatsUpdated; 
    public event Action<float> OnCombatPowerUpdated;

    private void Start()
    {
        Exp = baseStatSO.initialExp;
        Gold = baseStatSO.initialGold;
        RecalculateStats(equipmentData.GetCurrentEquipmentState());
    }
    private void OnEnable()
    {
        equipmentData.OnEquipmentSlotChanged += OnEquipmentChangedHandler;
    }

    private void OnDisable()
    {
        equipmentData.OnEquipmentSlotChanged -= OnEquipmentChangedHandler;
    }

    private void OnEquipmentChangedHandler(Define.EquipmentType type, InventoryItem item)
    {
        // 장비가 변경되었으므로, SO에서 '현재 장비 상태 전체'를 다시 가져와
        // 기존 RecalculateStats 메서드를 호출합니다.
        RecalculateStats(equipmentData.GetCurrentEquipmentState());
    }

    private Stat BuildBaseStat()
    {
        return new Stat
        {
            // Primary Stats (SO에서 기본값 로드)
            Strength = baseStatSO.Strength,
            Dexterity = baseStatSO.Dexterity,
            Intelligence = baseStatSO.Intelligence,
            Vitality = baseStatSO.Vitality,
            Agility = baseStatSO.Agility,

            // Derived Stats (SO에서 기본값 로드)
            Level = baseStatSO.Level,
            PhysicalDmgBonus = baseStatSO.BasePhysicalDmgBonus,
            SpellDmgBonus = baseStatSO.BaseSpellDmg, // SO에 SpellDmg가 없으므로 0으로 시작
            MaxHp = baseStatSO.BaseMaxHp,
            MaxMana = baseStatSO.BaseMaxMana, // SO에 MaxMana가 없으므로 0으로 시작
            Defense = baseStatSO.BaseDefense,
            MoveSpeed = baseStatSO.BaseMoveSpeed,
            AttackSpeed = baseStatSO.BaseAttackSpeed, // 기본 공속 100% (Stat 생성자 기본값과 동일)
            ActionSpeed = baseStatSO.BaseActionSpeed  // 기본 행동 속도 100% (Stat 생성자 기본값과 동일)
        };
    }

    private void ApplyEquipment(Stat statToModify, IReadOnlyDictionary<Define.EquipmentType, InventoryItem> currentEquipment)
    {
        foreach (var item in currentEquipment.Values)
        {
            if (item.item is EquippableItemSO equippableItem)
            {
                foreach (var modifierData in equippableItem.statModifiers)
                {
                    if (modifierData.statModifier != null)
                    {
                        // 4. 각 모디파이어의 AffectStat 함수를 호출하여 statToModify를 직접 변경합니다.
                        modifierData.statModifier.AffectStat(statToModify, modifierData.value);
                    }
                }
            }
        }
    }

    private void RecalculateStats(IReadOnlyDictionary<Define.EquipmentType, InventoryItem> currentEquipment)
    {
        float prevHp = currentStats.Hp;

        // 1. SO 기반으로 기본 스탯 객체 생성
        Stat statsToCalculate = BuildBaseStat();

        // 2. 장비 스탯 적용 (statsToCalculate 객체를 직접 수정)
        ApplyEquipment(statsToCalculate, currentEquipment);

        // 3. 파생 스탯 계산 (StatService의 순수 함수 사용)
        // 장비 스탯이 적용된 statsToCalculate를 기반으로 계산된 "새" Stat 객체가 반환됨
        Stat finalStats = StatService.CalculateDerivedStats(statsToCalculate);

        // 4. [최종 확정 단계]
        currentStats = finalStats;

        currentStats.RunSpeed = currentStats.MoveSpeed * baseStatSO.RunMultiplier;
        currentStats.SprintSpeed = currentStats.MoveSpeed * baseStatSO.SprintMultiplier;


        // HP 보정: 스탯 변경 전의 HP를 기준으로 최대 체력을 넘지 않도록 Clamp
        currentStats.Hp = Mathf.Clamp(prevHp, 0, currentStats.MaxHp);

        //최종 공격력
        float currentWeaponAttack = 0f;
        if (currentEquipment.TryGetValue(Define.EquipmentType.Weapon, out InventoryItem weaponItem) &&
            weaponItem.item is WeaponSO weaponSO)
        {
            currentWeaponAttack = weaponSO.weaponAttackPower;
        }

        CurrentCombatPower = currentWeaponAttack * (1f + currentStats.PhysicalDmgBonus);

        OnStatsUpdated?.Invoke(currentStats); 
        OnCombatPowerUpdated?.Invoke(CurrentCombatPower);
    }



}
