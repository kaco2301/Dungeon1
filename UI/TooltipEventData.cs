using System;
using UnityEngine;

public class TooltipEventData
{
    public object Data { get; }
    public Vector2 ScreenPosition { get; }

    public TooltipEventData(object data, Vector2 screenPosition)
    {
        Data = data;
        ScreenPosition = screenPosition;
    }
}

public static class TooltipEvents
{
    public static event Action<TooltipEventData> OnRequestTooltipShow;
    public static event Action OnRequestTooltipHide;

    // 이벤트 호출 메서드들
    public static void RequestTooltipShow(TooltipEventData data)
    {
        OnRequestTooltipShow?.Invoke(data);
    }

    public static void RequestTooltipHide()
    {
        OnRequestTooltipHide?.Invoke();
    }
}


