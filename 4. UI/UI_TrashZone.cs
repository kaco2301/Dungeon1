using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_TrashZone : UI_Base, IDropHandler
{
    [Header("References")]
    [SerializeField] private InventoryMediator _mediator;

    Image image;
    public override void Init()
    {
        image = GetComponent<Image>();
        SetTrashActive(false);
    }

    private void OnEnable()
    {
        _mediator.OnDragStateChanged += SetTrashActive;
    }

    private void OnDisable()
    {
        _mediator.OnDragStateChanged -= SetTrashActive;
    }

    public void SetTrashActive(bool isActive)
    {
        image.enabled = isActive;
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (_mediator != null)
        {
            _mediator.OnDropToTrash();
        }
    }
}
