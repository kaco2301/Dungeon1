using UnityEngine;

[CreateAssetMenu(fileName = "AddVitalityModifier", menuName = "Stats/Modifiers/Add Vitality Modifier")]
public class AddVitalityModifierSO : CharacterStatModifierSO
{
    public override void AffectStat(Stat stat, float val)
    {
        stat.Vitality += Mathf.RoundToInt(val);
    }
}
