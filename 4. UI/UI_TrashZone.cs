using UnityEngine;
using UnityEngine.EventSystems;

public class UI_TrashZone : MonoBehaviour, IDropHandler
{
    [Header("References")]
    [SerializeField] private InventoryMediator _mediator;

    // 드래그 중인 아이템을 놓았을 때 실행됨
    public void OnDrop(PointerEventData eventData)
    {
        // Mediator에게 "나(쓰레기통)한테 버렸어!"라고 알림
        if (_mediator != null)
        {
            _mediator.OnDropToTrash();
        }
    }
}
