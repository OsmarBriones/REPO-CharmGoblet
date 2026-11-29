using CharmGoblet.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CharmGoblet.Tests
{
	[TestClass]
	public class HealingChaliceTextTests
	{
		[TestMethod]
		public void Describe_UsesTheSettingsInForce1()
		{
			Assert.AreEqual(
				"Charges over time. On extraction, heals you and allies within 10 m, up to 100% health.",
				HealingChaliceText.Describe(100f, 10f));
		}

		[TestMethod]
		public void Describe_ShowsNothingWhenThePowerIsOff()
		{
			Assert.IsNull(HealingChaliceText.Describe(0f, 10f));
		}
	}
}
