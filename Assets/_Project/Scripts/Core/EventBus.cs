using System;
using System.Collections.Generic;

namespace ProjectSurvivor.Core
{
    public sealed class EventBus
    {
        private static EventBus instance;

        public static EventBus Instance => instance ??= new EventBus();

        private readonly Dictionary<Type, Delegate> handlers = new();

        private EventBus()
        {
        }

        public void Subscribe<T>(Action<T> handler)
        {
            var type = typeof(T);
            if (handlers.TryGetValue(type, out var existing))
            {
                handlers[type] = Delegate.Combine(existing, handler);
                return;
            }

            handlers[type] = handler;
        }

        public void Unsubscribe<T>(Action<T> handler)
        {
            var type = typeof(T);
            if (!handlers.TryGetValue(type, out var existing))
            {
                return;
            }

            var updated = Delegate.Remove(existing, handler);
            if (updated == null)
            {
                handlers.Remove(type);
                return;
            }

            handlers[type] = updated;
        }

        public void Publish<T>(T evt)
        {
            var type = typeof(T);
            if (!handlers.TryGetValue(type, out var existing))
            {
                return;
            }

            if (existing is Action<T> callback)
            {
                callback.Invoke(evt);
            }
        }
    }
}
