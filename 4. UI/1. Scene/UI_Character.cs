using Kaco.UI.Inventory;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public interface IItemContainer<T> : IItemContainer
{
    T GetContainerData();
}

public interface IItemContainer
{
    object GetContainerDataAsObject();
    void HandleSlotBeginDrag(PointerEventData eventData, UI_SlotBase slot);
    void HandleSlotDrop(PointerEventData eventData, UI_SlotBase slot);
    void HandleSlotEndDrag(PointerEventData eventData, UI_SlotBase slot);
    void HandleSlotClick(PointerEventData eventData, UI_SlotBase slot);
}

/// <summary>
/// 인벤토리와 장비창 UI를 모두 포함하고 관리하는 단일 패널
/// IItemContainer<InventorySO>와 IItemContainer<EquipmentSO>를 모두 구현하여
/// Mediator가 슬롯의 출처를 구분할 수 있게 합니다.
/// </summary>
public class UI_Character : UI_Scene, IItemContainer<RuntimeInventory>, IItemContainer<RuntimeEquipment>
{

    [Header("Data References")]
    private RuntimeInventory _inventoryData;
    private RuntimeEquipment _equipmentData;
    private IInventoryMediatorListener _mediator;

    [Header("Slots")]
    [SerializeField] private SlotContainer _slotContainer;
    [SerializeField] private UI_EquipSlot[] _equipmentSlots;

    [Header("Sub Panels")]
    [SerializeField] private UI_Chest _chestPanel;

    private Dictionary<Define.EquipmentType, UI_EquipSlot> _slotDict;

    public override void Init()
    {
        base.Init();

        _slotDict = new Dictionary<Define.EquipmentType, UI_EquipSlot>();

        foreach (var slot in _equipmentSlots)
        {
            if (slot != null && !_slotDict.ContainsKey(slot.EquipmentType))
            {
                _slotDict.Add(slot.EquipmentType, slot);
            }
        }

    }

    private void Start()
    {
        if (_equipmentData != null)
            UpdateAllEquipmentSlots(_equipmentData.GetCurrentEquipmentState());

        if (_inventoryData != null)
            _slotContainer.UpdateSlotsUI(_inventoryData.GetCurrentInventoryState());

        if (_chestPanel != null) _chestPanel.Hide();
    }

    public override void Hide()
    {
        base.Hide(); 

        if (_chestPanel != null)
        {
            _chestPanel.Hide();
        }
    }

    public void OpenWithChest(RuntimeInventory chestData, IInventoryMediatorListener mediator)
    {
        // 1. 내 UI(인벤토리/장비) 켜기
        base.Show();

        // 2. 상자 패널 켜고 데이터 주입
        if (_chestPanel != null)
        {
            _chestPanel.Initialize(chestData, mediator);
        }
    }

    public void Initialize(RuntimeInventory invData, RuntimeEquipment equipData, IInventoryMediatorListener mediator)
    {
        this._inventoryData = invData;
        this._equipmentData = equipData;
        this._mediator = mediator;

        _slotContainer.Initialize(invData, this);

        // --- UI_Equipment의 초기화 로직 ---
        foreach (var slot in _equipmentSlots)
        {
            slot.Initialize(this.GetComponent<IItemContainer>());
        }

        // 이벤트 구독
        _equipmentData.OnEquipmentSlotChanged += UpdateSingleEquipmentSlot; 
        _inventoryData.OnInventoryUpdated += _slotContainer.UpdateSlotsUI;
    }

    

    //장비창 갱신
    private void UpdateSingleEquipmentSlot(Define.EquipmentType type, InventoryItem item)
    {
        if (_slotDict.TryGetValue(type, out UI_EquipSlot slot))
        {
            // 해당 슬롯의 데이터만 갱신
            if (item.IsEmpty)
            {
                slot.ResetData();
            }
            else
            {
                slot.SetData(item);
            }
        }
    }

    //모든 장비창 갱신
    private void UpdateAllEquipmentSlots(IReadOnlyDictionary<Define.EquipmentType, InventoryItem> state)
    {
        foreach (var slotEntry in _slotDict)
        {
            var type = slotEntry.Key;
            var slot = slotEntry.Value;

            if (slot != null)
            {
                if (state.TryGetValue(type, out InventoryItem item) && !item.IsEmpty)
                {
                    slot.SetData(item);
                }
                else
                {
                    slot.ResetData();
                }
            }
        }
    }

    public virtual void HandleSlotBeginDrag(PointerEventData eventData, UI_SlotBase slot)
    {
        if (slot == null) return;
        _mediator?.OnBeginDrag(slot);
    }

    public virtual void HandleSlotDrop(PointerEventData eventData, UI_SlotBase destinationSlot)
    {
        if (destinationSlot == null) return;
        _mediator?.OnDrop(destinationSlot);
    }

    public virtual void HandleSlotEndDrag(PointerEventData eventData, UI_SlotBase slot)
    {
        _mediator?.OnEndDrag();
    }

    public virtual void HandleSlotClick(PointerEventData eventData, UI_SlotBase slot)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
            return;
        if (slot == null) return;

        _mediator?.OnLeftClick(slot);
    }

    public RuntimeInventory GetContainerData()
    {
        return _inventoryData;
    }

    public object GetContainerDataAsObject()
    {
        return _inventoryData; // 기본값
    }

    RuntimeEquipment IItemContainer<RuntimeEquipment>.GetContainerData()
    {
        return _equipmentData;
    }

    private void OnDestroy()
    {
        if (_equipmentData != null)
            _equipmentData.OnEquipmentSlotChanged -= UpdateSingleEquipmentSlot;
        if (_inventoryData != null)
            _inventoryData.OnInventoryUpdated -= _slotContainer.UpdateSlotsUI;
    }
}
