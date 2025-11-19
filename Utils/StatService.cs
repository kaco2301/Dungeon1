using UnityEngine;
/// <summary>
/// Primary Stats(힘, 민첩 등)를 기반으로
/// Derived Stats(공격력, 회피율 등)를 계산하는 중앙 서비스
/// 모든 스탯 계산 공식은 이 클래스에 정의
/// </summary>
public static class StatService
{
    private const float STR_DMG_MOD = 0.01f;      // 힘 1당 물리 데미지 0.5 증가

    private const float DEX_ATK_SPD_MOD = 0.01f; // 손재주 1당 공속 1% 증가

    private const float INT_SPELL_MOD = 0.8f;    // 의지 1당 주문력 0.8 증가
    private const float INT_MANA_MOD = 10;       // 의지 1당 마나 10 증가

    private const float VIT_HP_MOD = 5;          // 활력 1당 체력 5 증가

    private const float AGI_SPEED_MOD = 0.02f;   // 민첩 1당 이속 0.02 증가

    private const float DEX_ACTION_SPD_MOD = 0.01f;//
    private const float AGI_ACTION_SPD_MOD = 0.01f;
    /// <summary>
    /// Stat 객체를 받아, Primary Stat 기준으로 Derived Stat을 계산하여 덮어씁니다.
    /// </summary>
    /// <param name="baseStats">계산할 Stat 객체 (In/Out)</param>
    public static Stat CalculateDerivedStats(Stat baseStats)
    {
        Stat result = new Stat(baseStats);

        //Strength
        result.PhysicalDmgBonus += result.Strength * STR_DMG_MOD;

        //Dexterity
        result.AttackSpeed += result.Dexterity * DEX_ATK_SPD_MOD;
        result.ActionSpeed += result.Dexterity * DEX_ACTION_SPD_MOD;
        
        //Intelligence
        result.SpellDmgBonus += Mathf.RoundToInt(result.Intelligence * INT_SPELL_MOD);
        result.MaxMana += result.Intelligence * INT_MANA_MOD;

        //Vitality
        result.MaxHp += result.Vitality * VIT_HP_MOD;

        result.MoveSpeed += result.Agility * AGI_SPEED_MOD;
        result.ActionSpeed += result.Agility * AGI_ACTION_SPD_MOD;

        return result;
    }
}
