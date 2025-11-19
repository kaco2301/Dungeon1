using UnityEngine;

public class AddPhysicalDmgBonusModifierSO : CharacterStatModifierSO
{
    public override void AffectStat(Stat stat, float val)
    {
        stat.PhysicalDmgBonus += val * 0.01f;
    }
}
