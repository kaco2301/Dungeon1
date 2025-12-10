using Kaco.UI.Inventory;
using UnityEngine;
[CreateAssetMenu(fileName = "Handler_InvToInv", menuName = "Inventory/Drop Handlers/Inventory To Inventory")]
public class InvtoInvHandlerSO : ItemDropHandlerSO
{
    public override bool CanHandle(UI_SlotBase sourceSlot, UI_SlotBase destinationSlot)
    {
        return sourceSlot is UI_ItemSlot && destinationSlot is UI_ItemSlot;
    }

    public override void HandleDrop(IInventoryService service, UI_SlotBase sourceSlot, UI_SlotBase destinationSlot)
    {
        if (sourceSlot is not UI_ItemSlot sourceItemSlot ||
            destinationSlot is not UI_ItemSlot destItemSlot)
        {
            return;
        }

        var sourceStorage = (sourceSlot.OwnerContainer as IItemContainer<RuntimeInventory>).GetContainerData();
        var destStorage = (destinationSlot.OwnerContainer as IItemContainer<RuntimeInventory>).GetContainerData();

        // IInventoryService¿« MoveItem »£√‚
        service.MoveItem(
            sourceStorage,
            sourceItemSlot.Index,
            destStorage,
            destItemSlot.Index
        );
    }

}
