using UnityEngine;
using UnityEngine.Events;

public abstract class EventChannelBaseSO : ScriptableObject { }

public abstract class EventChannelSO<T> : EventChannelBaseSO
{
    public UnityAction<T> Listeners;

    public void RaiseEvent(T data)
    {
        Listeners?.Invoke(data);
    }

    public void Register(UnityAction<T> listener)
    {
        Listeners += listener;
    }

    public void Unregister(UnityAction<T> listener)
    {
        Listeners -= listener;
    }
}


