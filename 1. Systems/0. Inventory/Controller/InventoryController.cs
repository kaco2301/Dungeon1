using Kaco.UI.Inventory;
using System.Collections.Generic;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private InventoryConfigSO _inventoryConfig;
    [SerializeField] private EquipmentConfigSO _equipmentConfig;

    public RuntimeInventory Inventory { get; private set; }
    public RuntimeEquipment Equipment { get; private set; }

    [SerializeField] private UI_Character _character;
    [SerializeField] private InventoryMediator _mediator;
    private IInventoryService _inventoryService;

    [SerializeField] private AudioSource audioSource;
    
    public List<InventoryItem> initializeItems = new List<InventoryItem>();

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        _inventoryService = new InventoryService();

        Inventory = new RuntimeInventory(_inventoryConfig);
        Equipment = new RuntimeEquipment(_equipmentConfig);
        _mediator.Initialize(_inventoryService);

        if (_character != null)
        {
            _character.Initialize(Inventory, Equipment, _mediator);
        }

        foreach (InventoryItem item in initializeItems)
        {
            if (item.IsEmpty) continue;
            Inventory.AddItem(item);
        }
    }

    // 외부에서 인벤토리 데이터가 필요할 때 호출
    public IInventoryStorage GetInventoryStorage()
    {
        return Inventory;
    }

    public RuntimeEquipment GetEquipmentData()
    {
        return Equipment;
    }
}
