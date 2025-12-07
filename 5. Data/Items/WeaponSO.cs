using Kaco.UI.Inventory;
using UnityEngine;

[CreateAssetMenu(fileName = "New Weapon", menuName = "ItemSO/Weapon")]
public class WeaponSO : EquippableItemSO
{
    public Define.WeaponType type;
    public GameObject weaponPrefab;

    [Header("Weapon Stats")]
    public int weaponAttackPower;

    private void OnValidate()
    {
        SetEquipmentType(Define.EquipmentType.Weapon);
    }
}
