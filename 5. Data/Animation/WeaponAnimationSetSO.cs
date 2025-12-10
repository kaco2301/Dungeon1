using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Combat/Weapon Animation Set", fileName = "New Weapon Anim Set")]
public class WeaponAnimationSetSO : ScriptableObject
{
    [Header("Combo Clips")]
    public List<AnimationClip> clips;
}
