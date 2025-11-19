using System;
using UnityEngine;
//영구적
public abstract class CharacterStatModifierSO : ScriptableObject
{
    [Header("UI Display Info")]
    public Sprite Icon; // 툴팁에 표시할 아이콘
    public string StatName; //툴팁에 표시할 이름
    public abstract void AffectStat(Stat stat, float val);
}

[Serializable]
public class ModifierData
{
    public CharacterStatModifierSO statModifier;
    public float value;
}
