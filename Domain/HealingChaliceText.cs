using System.Globalization;

namespace CharmGoblet.Domain
{
	/// <summary>The sentence the player reads while holding the valuable, built from the settings in force.</summary>
	internal static class HealingChaliceText
	{
		internal static string? Describe(float healPercent, float radiusMetres)
		{
			return healPercent <= 0f
				? null
				: $"Charges over time. On extraction, heals you and allies within {Number(radiusMetres)} m, up to {Number(healPercent)}% health.";
		}

		private static string Number(float value) => value.ToString("0.##", CultureInfo.InvariantCulture);
	}
}
