using System;
using System.Collections.Generic;

public static class EventBus
{
    private static readonly Dictionary<Type, Delegate> _events = new();

    public static void Subscribe<T>(Action<T> listener)
    {
        if (_events.TryGetValue(typeof(T), out var existing))
            _events[typeof(T)] = Delegate.Combine(existing, listener);
        else
            _events[typeof(T)] = listener;
    }

    public static void Unsubscribe<T>(Action<T> listener)
    {
        if (_events.TryGetValue(typeof(T), out var existing))
        {
            var current = Delegate.Remove(existing, listener);
            if (current == null) _events.Remove(typeof(T));
            else _events[typeof(T)] = current;
        }
    }

    public static void Publish<T>(T eventData)
    {
        if (_events.TryGetValue(typeof(T), out var existing))
            (existing as Action<T>)?.Invoke(eventData);
    }
}