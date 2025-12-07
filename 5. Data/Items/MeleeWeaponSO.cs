using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ItemSO/MeleeWeaponSO", fileName = "New Melee Weapon")]
public class MeleeWeaponSO : WeaponSO
{
    public WeaponAnimationSetSO animationSet;
    public GameObject hitEffectPrefab;
    public List<AnimationClip> comboClips => animationSet != null ? animationSet.clips : null;
    public int maxCombo => comboClips != null ? comboClips.Count : 0;
}
