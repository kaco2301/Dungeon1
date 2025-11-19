using UnityEngine;

[CreateAssetMenu(fileName = "AddIntelligenceModifier", menuName = "Stats/Modifiers/Add Intelligence Modifier")]
public class AddIntelligenceModifierSO : CharacterStatModifierSO
{
    public override void AffectStat(Stat stat, float val)
    {
        stat.Intelligence += Mathf.RoundToInt(val);
    }
}
