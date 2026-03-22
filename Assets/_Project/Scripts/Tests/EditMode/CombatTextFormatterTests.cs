using NUnit.Framework;
using Empire2.Shared.Utility;

namespace Empire2.Tests.EditMode
{
    public class CombatTextFormatterTests
    {
        [Test]
        public void FormatDamageDealt_ContainsTargetAndAmount()
        {
            var text = CombatTextFormatter.FormatDamageDealt("Giant Rat", 15);
            Assert.AreEqual("You hit Giant Rat for 15 damage.", text);
        }

        [Test]
        public void FormatDamageTaken_ContainsAttackerAndAmount()
        {
            var text = CombatTextFormatter.FormatDamageTaken("Giant Rat", 5);
            Assert.AreEqual("Giant Rat hits YOU for 5 damage.", text);
        }

        [Test]
        public void FormatOtherDamage_ContainsBothNames()
        {
            var text = CombatTextFormatter.FormatOtherDamage("Kayb", "Giant Rat", 20);
            Assert.AreEqual("Kayb hits Giant Rat for 20 damage.", text);
        }

        [Test]
        public void FormatKill_ContainsTarget()
        {
            var text = CombatTextFormatter.FormatKill("Giant Rat");
            Assert.AreEqual("Giant Rat has been slain!", text);
        }

        [Test]
        public void FormatDeath_ContainsBothNames()
        {
            var text = CombatTextFormatter.FormatDeath("Kayb", "Giant Rat");
            Assert.AreEqual("Kayb has been slain by Giant Rat.", text);
        }

        [Test]
        public void FormatDamageDealt_ZeroDamage()
        {
            var text = CombatTextFormatter.FormatDamageDealt("Mob", 0);
            Assert.AreEqual("You hit Mob for 0 damage.", text);
        }
    }
}
