using UnityEngine;

[CreateAssetMenu(fileName = "AddStrengthModifier", menuName = "Stats/Modifiers/Add Strength Modifier")]
public class AddStrengthModifierSO : CharacterStatModifierSO
{
    public override void AffectStat(Stat stat, float val)
    {
        stat.Strength += Mathf.RoundToInt(val);
    }
}





