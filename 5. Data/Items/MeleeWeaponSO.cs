using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ItemSO/MeleeWeaponSO", fileName = "New Melee Weapon")]
public class MeleeWeaponSO : WeaponSO
{
    public GameObject hitEffectPrefab;
    public int maxCombo;
}
