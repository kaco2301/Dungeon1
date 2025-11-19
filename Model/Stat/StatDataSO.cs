using UnityEngine;
using static Define;

public class StatTooltipData
{
    public StatDataSO Definition { get; } // SO (아이콘, 이름, 설명용)
    public Stat RuntimeStats { get; }   // 현재 스탯 (계산된 보너스 값 포함)

    public StatTooltipData(StatDataSO def, Stat stats)
    {
        Definition = def;
        RuntimeStats = stats;
    }
}

[CreateAssetMenu(fileName = "new StatData", menuName = "Stats/StatData/new StatData")]
public class StatDataSO : ScriptableObject
{
    [Header("스탯 타입")]
    public PrimaryStats statType; // (예: Strength)

    [Header("UI 표시 정보")]
    public string statName; // (예: "힘")
    public Sprite icon;
    [TextArea(3, 10)]
    public string description;
}
