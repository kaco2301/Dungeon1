using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_StatTooltipTrigger : UI_Base
{
    [SerializeField] private StatDataSO statData;

    private Stat _runtimeStats;
    private CanvasGroup _rootPanelCanvasGroup;

    public override void Init()
    {
        _rootPanelCanvasGroup = GetComponentInParent<UI_Panel>()?.GetComponent<CanvasGroup>();
        BindEvent(gameObject, OnPointerEnter, Define.UIEvent.PointerEnter);
        BindEvent(gameObject, OnPointerExit, Define.UIEvent.PointerExit);
    }

    public void UpdateRuntimeStats(Stat stats)
    {
        _runtimeStats = stats;
    }

    private void OnPointerEnter(PointerEventData eventData)
    {
        if (_rootPanelCanvasGroup != null && _rootPanelCanvasGroup.interactable == false)
        {
            return;
        }
        if (statData == null)
        {
            Debug.LogError("2. [실패] StatDataSO (Definition)가 null입니다!");
            return;
        }

        if (_runtimeStats == null)
        {
            Debug.LogError("2. [실패] _runtimeStats (Runtime)가 null입니다! UI_PlayerStat가 주입에 실패했습니다.");
            return;
        }

        // 6. [CORE FIX] Package them together into the expected data type
        StatTooltipData dataPackage = new StatTooltipData(statData, _runtimeStats);

        // 7. Send the complete package
        TooltipEvents.RequestTooltipShow(new TooltipEventData(dataPackage, transform.position));
    }

    private void OnPointerExit(PointerEventData eventData)
    {
        TooltipEvents.RequestTooltipHide();
    }
    
}
