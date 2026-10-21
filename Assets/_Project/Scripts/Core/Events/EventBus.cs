using System;
using System.Collections.Generic;
using UnityEngine;

public static class EventBus
{
    private static readonly List<Action> _clearCallbacks = new List<Action>();

    static EventBus() { }

    private static class EventCache<T> where T : struct
    {
        private static readonly List<Action<T>> _subscribers = new List<Action<T>>();

        static EventCache() { _clearCallbacks.Add(Clear); }

        public static void Register(Action<T> action)
        {
            if (action != null && !_subscribers.Contains(action))
                _subscribers.Add(action);
        }

        public static void Unregister(Action<T> action)
        {
            _subscribers.Remove(action);
        }

        public static void Clear() { _subscribers.Clear(); }

        public static void Publish(T eventData)
        {
            var snapshot = _subscribers.ToArray();
            for (int i = snapshot.Length - 1; i >= 0; i--)
            {
                var handler = snapshot[i];
                if (handler == null)
                {
                    _subscribers.Remove(handler);
                    continue;
                }


                if (handler.Target is UnityEngine.Object target && target == null)
                {
                    _subscribers.Remove(handler);
                    continue;
                }

                try { handler.Invoke(eventData); }
                catch (Exception ex) { Debug.LogException(ex); }
            }
        }
    }



    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetAll()
    {
        foreach (var clear in _clearCallbacks) clear();
    }



    public static void Subscribe<T>(Action<T> action) where T : struct
        => EventCache<T>.Register(action);

    public static void Unsubscribe<T>(Action<T> action) where T : struct
        => EventCache<T>.Unregister(action);

    public static void Broadcast<T>(T eventData) where T : struct
        => EventCache<T>.Publish(eventData);
}
