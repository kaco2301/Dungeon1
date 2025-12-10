using Kaco.UI.Inventory;
using System.Collections.Generic;
using UnityEngine;

//인벤토리 설정값
[CreateAssetMenu(menuName = "Inventory/Inventory Configuration")]
public class InventoryConfigSO : ScriptableObject
{
    [field: SerializeField]
    public int Size { get; private set; } = 20;

    [Header("Starting Items")]
    [SerializeField]
    private List<InventoryItem> _initialItems;

    public List<InventoryItem> GetInitialItems()
    {
        return new List<InventoryItem>(_initialItems);
    }
}
