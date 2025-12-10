using UnityEngine;

[CreateAssetMenu(menuName = "Game/Game Balance Data")]
public class GameBalanceSO : ScriptableObject
{
    [Header("Stat Formulas")]
    [Tooltip("힘 1당 증가하는 물리 데미지 비율")]
    public float STR_DMG_MOD = 0.01f;

    [Tooltip("민첩 1당 증가하는 공격 속도")]
    public float DEX_ATK_SPD_MOD = 0.01f;
    public float DEX_ACT_SPD_MOD = 0.01f;
    public float DEX_MOVE_SPD_MOD = 0.02f;

    [Tooltip("지능 1당 증가하는 마법 데미지 비율")]
    public float INT_SPELL_DMG_MOD = 0.8f;
    [Tooltip("지능 1당 증가하는 최대 마나")]
    public float INT_MANA_MOD = 10.0f;

    [Tooltip("활력 1당 증가하는 최대 체력")]
    public float VIT_HP_MOD = 5.0f;
}
