using UnityEngine;

[CreateAssetMenu(fileName = "AddDexterityModifier", menuName = "Stats/Modifiers/Add Dexterity Modifier")]
public class AddDexterityModifierSO : CharacterStatModifierSO
{
    public override void AffectStat(Stat stat, float val)
    {
        stat.Dexterity += Mathf.RoundToInt(val);
    }
}