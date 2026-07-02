using System;
using System.Collections.Generic;
using CardBattler.Core;

namespace CardBattler.Application
{
    public sealed class EventBus : IEventBus
    {
        private readonly Dictionary<Type, object> _handlers = new();

        public void Subscribe<T>(Action<T> handler) where T : IEvent
        {
            if (!_handlers.TryGetValue(typeof(T), out var list))
            {
                list = new List<Action<T>>();
                _handlers[typeof(T)] = list;
            }
            ((List<Action<T>>)list).Add(handler);
        }

        public void Unsubscribe<T>(Action<T> handler) where T : IEvent
        {
            if (_handlers.TryGetValue(typeof(T), out var list))
                ((List<Action<T>>)list).Remove(handler);
        }

        public void Publish<T>(T evt) where T : IEvent
        {
            if (!_handlers.TryGetValue(typeof(T), out var list)) return;
            // Snapshot so reactive handlers that publish again (e.g. Electro retaliation)
            // don't break enumeration of the live list.
            var snapshot = ((List<Action<T>>)list).ToArray();
            foreach (var h in snapshot) h(evt);
        }
    }
}
