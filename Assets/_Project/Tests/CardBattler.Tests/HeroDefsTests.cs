using CardBattler.Core;
using NUnit.Framework;

namespace CardBattler.Tests
{
    public class HeroDefsTests
    {
        [Test]
        public void AllEightHeroesHaveSpecStats()
        {
            Assert.AreEqual(50, HeroDefs.Get(HeroType.Devourer).MaxHp);
            Assert.AreEqual(3,  HeroDefs.Get(HeroType.Devourer).Attack);
            Assert.AreEqual(25, HeroDefs.Get(HeroType.Huntress).MaxHp);
            Assert.AreEqual(10, HeroDefs.Get(HeroType.Huntress).Attack);
            Assert.AreEqual(32, HeroDefs.Get(HeroType.DumbOrc).MaxHp);
            Assert.AreEqual(8,  HeroDefs.Get(HeroType.DumbOrc).Attack);
            Assert.AreEqual(22, HeroDefs.Get(HeroType.LordVamp).MaxHp);
            Assert.AreEqual(6,  HeroDefs.Get(HeroType.LordVamp).Attack);
            Assert.AreEqual(30, HeroDefs.Get(HeroType.Paladin).MaxHp);
            Assert.AreEqual(30, HeroDefs.Get(HeroType.Paladin).Attack);
            Assert.AreEqual(50, HeroDefs.Get(HeroType.IceMage).MaxHp);
            Assert.AreEqual(2,  HeroDefs.Get(HeroType.IceMage).Attack);
            Assert.AreEqual(25, HeroDefs.Get(HeroType.Meditator).MaxHp);
            Assert.AreEqual(4,  HeroDefs.Get(HeroType.Meditator).Attack);
            Assert.AreEqual(35, HeroDefs.Get(HeroType.Electro).MaxHp);
            Assert.AreEqual(7,  HeroDefs.Get(HeroType.Electro).Attack);
        }
    }
}
