using Kaco.UI.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public interface IInventoryStorage : IItemStorage
{
    int AddItem(ItemSO item, int quantity, List<ItemParameter> itemState);
}

[Serializable]
public struct InventoryItem : IEquatable<InventoryItem>
{
    public int quantity;
    public ItemSO item;
    public List<ItemParameter> itemState;

    public bool IsEmpty => item == null;

    public InventoryItem ChangeQuantity(int newQuantity)
    {
        return new InventoryItem
        {
            item = this.item,
            quantity = newQuantity,
            itemState = new List<ItemParameter>(this.itemState),
        };
    }

    public static InventoryItem GetEmptyItem()
    {
        return new InventoryItem
        {
            item = null,
            quantity = 0,
            itemState = new List<ItemParameter>(),
        };
    }

    public bool Equals(InventoryItem other)
    {
        // 1. 아이템 종류와 수량이 다르면 바로 False
        if (item != other.item || quantity != other.quantity) return false;

        if (itemState == null && other.itemState == null) return true;
        if (itemState == null || other.itemState == null) return false;
        if (itemState.Count != other.itemState.Count) return false;

        return itemState.SequenceEqual(other.itemState);
    }

    public override bool Equals(object obj)
    {
        return obj is InventoryItem other && Equals(other);
    }

    public override int GetHashCode()
    {
        int hash = HashCode.Combine(item, quantity, itemState.Count);
    
        return hash;
    }

    public static bool operator ==(InventoryItem left, InventoryItem right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(InventoryItem left, InventoryItem right)
    {
        return !(left == right);
    }
}

public class RuntimeInventory : IInventoryStorage
{
    private List<InventoryItem> _inventoryItems;
    public int Capacity { get; private set; }

    public event Action<Dictionary<int, InventoryItem>> OnInventoryUpdated;

    // 생성자에서 초기화 (Config SO를 주입받음)
    public RuntimeInventory(InventoryConfigSO config)
    {
        Capacity = config.Size;
        _inventoryItems = new List<InventoryItem>(Capacity);

        // 빈 슬롯으로 초기화
        for (int i = 0; i < Capacity; i++)
        {
            _inventoryItems.Add(InventoryItem.GetEmptyItem());
        }

        // 초기 아이템 지급 로직
        foreach (var item in config.GetInitialItems())
        {
            if (!item.IsEmpty)
            {
                AddItem(item.item, item.quantity, item.itemState);
            }
        }
    }

    public InventoryItem GetItemAt(int itemIndex) => _inventoryItems[itemIndex];

    public void SetItemAt(int index, InventoryItem item)
    {
        if (!IsValidIndex(index)) return;
        _inventoryItems[index] = item;
        InformAboutChange();
    }

    public bool IsValidIndex(int index) => index >= 0 && index < _inventoryItems.Count;

    public bool CanAccept(InventoryItem item, int index = -1) => true;

    public int AddItem(ItemSO item, int quantity, List<ItemParameter> itemState = null)
    {
        if (item.IsStackable == false)
        {
            while (quantity > 0 && IsInventoryFull() == false)
            {
                quantity -= AddItemToFirstFreeSlot(item, 1, itemState);
            }
            InformAboutChange();
            return quantity;

        }
        quantity = AddStackableItem(item, quantity);
        InformAboutChange();
        return quantity;
    }

    public void AddItem(InventoryItem item)
    {
        AddItem(item.item, item.quantity);
    }

    //비어있는 첫번째 칸에 아이템 추가
    private int AddItemToFirstFreeSlot(ItemSO item, int quantity, List<ItemParameter> itemState = null)
    {
        InventoryItem newItem = new InventoryItem()
        {
            item = item,
            quantity = quantity,
            itemState = new List<ItemParameter>(itemState == null ? item.DefaultParametersList : itemState)
        };
        for (int i = 0; i < _inventoryItems.Count; i++)
        {
            if (_inventoryItems[i].IsEmpty)
            {
                _inventoryItems[i] = newItem;
                return quantity;
            }
        }
        return 0;
    }

    private bool IsInventoryFull() => _inventoryItems.Where(item => item.IsEmpty).Any() == false;

    private int AddStackableItem(ItemSO item, int quantity)
    {
        for (int i = 0; i < _inventoryItems.Count; i++)
        {
            if (_inventoryItems[i].IsEmpty)
                continue;
            if (_inventoryItems[i].item.ID == item.ID)
            {
                int amountPossibleToTake =
                    _inventoryItems[i].item.MaxStackSize - _inventoryItems[i].quantity;

                if (quantity > amountPossibleToTake)
                {
                    _inventoryItems[i] =
                        _inventoryItems[i].ChangeQuantity(_inventoryItems[i].item.MaxStackSize);
                    quantity -= amountPossibleToTake;
                }
                else
                {
                    _inventoryItems[i] =
                        _inventoryItems[i].ChangeQuantity(_inventoryItems[i].quantity + quantity);
                    InformAboutChange();
                    return 0;
                }
            }
        }
        while (quantity > 0 && IsInventoryFull() == false)
        {
            int newQuantity = Mathf.Clamp(quantity, 0, item.MaxStackSize);//0~max 제한
            quantity -= newQuantity;
            AddItemToFirstFreeSlot(item, newQuantity);
        }
        return quantity;

    }

    public void SwapItems(int itemIndex_1, int itemIndex_2)
    {
        if (!IsValidIndex(itemIndex_1) || !IsValidIndex(itemIndex_2))
        {
            Debug.LogWarning($"잘못된 인덱스 접근: {itemIndex_1}, {itemIndex_2}");
            return;
        }
        InventoryItem item1 = _inventoryItems[itemIndex_1];
        _inventoryItems[itemIndex_1] = _inventoryItems[itemIndex_2];
        _inventoryItems[itemIndex_2] = item1;
        InformAboutChange();
    }

    public void RemoveItem(int itemIndex, int amount)
    {
        if (_inventoryItems.Count > itemIndex)
        {
            if (_inventoryItems[itemIndex].IsEmpty)
                return;
            int reminder = _inventoryItems[itemIndex].quantity - amount;
            if (reminder <= 0)
                _inventoryItems[itemIndex] = InventoryItem.GetEmptyItem();
            else
                _inventoryItems[itemIndex] = _inventoryItems[itemIndex].ChangeQuantity(reminder);

            InformAboutChange();
        }
    }

    bool IItemStorage.IsValidIndex(int index)
    {
        return IsValidIndex(index);
    }

    private void InformAboutChange()
    {
        // 현재 상태의 복사본을 전달하여 외부에서 직접 수정 방지
        OnInventoryUpdated?.Invoke(GetCurrentInventoryState());
    }

    //비어있지 않은 슬롯의 아이템 정보들을 Dictionary로 반환
    public Dictionary<int, InventoryItem> GetCurrentInventoryState()
    {
        var returnValue = new Dictionary<int, InventoryItem>();
        for (int i = 0; i < _inventoryItems.Count; i++)
        {
            if (!_inventoryItems[i].IsEmpty)
                returnValue[i] = _inventoryItems[i];
        }
        return returnValue;
    }
}

