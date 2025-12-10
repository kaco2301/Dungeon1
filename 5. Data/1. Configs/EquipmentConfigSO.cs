using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Equipment Configuration")]
public class EquipmentConfigSO : ScriptableObject
{
    [Header("Starting Equipment")]
    [Tooltip("게임 시작 시 자동으로 장착할 아이템들")]
    [SerializeField] private List<InventoryItem> _initialEquipment;

    public List<InventoryItem> GetInitialEquipment()
    {
        return _initialEquipment != null ? new List<InventoryItem>(_initialEquipment) : new List<InventoryItem>();
    }
}
