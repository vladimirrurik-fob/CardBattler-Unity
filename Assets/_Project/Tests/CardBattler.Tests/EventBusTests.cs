using System.Collections.Generic;
using CardBattler.Application;
using CardBattler.Core;
using NUnit.Framework;

namespace CardBattler.Tests
{
    public class EventBusTests
    {
        [Test]
        public void PublishDeliversToSubscribers()
        {
            var bus = new EventBus();
            var got = new List<int>();
            bus.Subscribe<DamageTakenEvent>(e => got.Add(e.Amount));
            bus.Publish(new DamageTakenEvent { Amount = 7, NewHp = 3 });
            Assert.AreEqual(new[] { 7 }, got);
        }

        [Test]
        public void UnsubscribeStopsDelivery()
        {
            var bus = new EventBus();
            int count = 0;
            void H(DamageTakenEvent e) => count++;
            bus.Subscribe<DamageTakenEvent>(H);
            bus.Unsubscribe<DamageTakenEvent>(H);
            bus.Publish(new DamageTakenEvent());
            Assert.AreEqual(0, count);
        }

        [Test]
        public void ReentrantPublishIsSafe()
        {
            // Electro-style: a handler publishes again while the bus is mid-dispatch.
            var bus = new EventBus();
            int depth = 0, max = 0;
            bus.Subscribe<DamageTakenEvent>(e =>
            {
                depth++;
                max = System.Math.Max(max, depth);
                if (depth < 3) bus.Publish(new DamageTakenEvent());
                depth--;
            });
            bus.Publish(new DamageTakenEvent());
            Assert.AreEqual(3, max);
        }
    }
}
