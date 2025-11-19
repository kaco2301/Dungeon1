using Kaco.UI.Inventory;
using System.Collections.Generic;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
    [Header("Player Data (Owned by this Controller)")]
    [SerializeField] private InventorySO inventoryData;
    [SerializeField] private EquipmentSO equipmentData;
    [SerializeField] private AudioSource audioSource;

    [SerializeField] private UI_Character _character;
    [SerializeField] private InventoryMediator _mediator; 
    
    private IInventoryService _inventoryService;

    public List<InventoryItem> initializeItems = new List<InventoryItem>();

    private void Awake()
    {
        _inventoryService = new InventoryService();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        inventoryData.Initialize();
        equipmentData.Initialize();

        _mediator.Initialize(_inventoryService);

        if (_character != null)
        {
            _character.Initialize(inventoryData, equipmentData, _mediator);
        }

        foreach (InventoryItem item in initializeItems)
        {
            if (item.IsEmpty) continue;
            inventoryData.AddItem(item);
        }
    }

    // [신규] Mediator로부터 이동해 온 아이템 사용 로직
    public void PerformAction(InventorySO inventory, int itemIndex)
    {
        InventoryItem inventoryItem = inventory.GetItemAt(itemIndex);
        if (inventoryItem.IsEmpty) return;

        var item = inventoryItem.item;

        if (item is IDestroyableItem)
        {
            inventory.RemoveItem(itemIndex, 1);
        }

        if (item is IItemAction itemAction)
        {
            itemAction.PerformAction(gameObject, inventoryItem.itemState);
            if (audioSource != null && itemAction.actionSFX != null)
            {
                audioSource.PlayOneShot(itemAction.actionSFX);
            }
        }
    }

    public InventorySO GetInventoryData()
    {
        return inventoryData;
    }

    public EquipmentSO GetEquipmentData()
    {
        return equipmentData;
    }
}
