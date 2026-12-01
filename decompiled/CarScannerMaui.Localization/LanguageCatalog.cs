using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;

namespace CarScannerMaui.Localization;

public static class LanguageCatalog
{
	public const int AutoId = 0;

	public const int RussianId = 2;

	private static readonly IReadOnlyDictionary<int, LanguageDefinition> ById = new ReadOnlyDictionary<int, LanguageDefinition>(Items.ToDictionary((LanguageDefinition languageDefinition) => languageDefinition.Id));

	public static IReadOnlyList<LanguageDefinition> Items { get; } = Array.AsReadOnly(new LanguageDefinition[30]
	{
		new LanguageDefinition(0, "Auto", null, 0),
		new LanguageDefinition(1, "English", "en", 10),
		new LanguageDefinition(2, "Русский", "ru", 20),
		new LanguageDefinition(3, "Deutsch", "de", 40),
		new LanguageDefinition(4, "Türkçe", "tr", 190),
		new LanguageDefinition(5, "Español", "es", 50),
		new LanguageDefinition(6, "Italiano", "it", 90),
		new LanguageDefinition(7, "Français", "fr", 60),
		new LanguageDefinition(8, "Português", "pt", 130),
		new LanguageDefinition(9, "Polski", "pl", 120),
		new LanguageDefinition(10, "Český", "cs-CZ", 30),
		new LanguageDefinition(11, "한국어", "ko", 290),
		new LanguageDefinition(12, "简体中文", "zh-Hans", 260),
		new LanguageDefinition(13, "اللغة العربية", "ar", 240),
		new LanguageDefinition(14, "日本語", "ja", 280),
		new LanguageDefinition(15, "Svenska", "sv", 170),
		new LanguageDefinition(16, "Українська", "uk", 210),
		new LanguageDefinition(17, "Magyar", "hu", 100),
		new LanguageDefinition(18, "Български", "bg", 200),
		new LanguageDefinition(19, "Ελληνικά", "el", 220),
		new LanguageDefinition(20, "Hrvatski", "hr", 70),
		new LanguageDefinition(21, "Română", "ro", 140),
		new LanguageDefinition(22, "עברית", "he", 230),
		new LanguageDefinition(23, "ภาษาไทย", "th", 250),
		new LanguageDefinition(24, "suomi", "fi", 160),
		new LanguageDefinition(25, "Indonesia", "id", 80),
		new LanguageDefinition(26, "Tiếng Việt", "vi", 180),
		new LanguageDefinition(27, "Nederlands", "nl", 110),
		new LanguageDefinition(28, "繁體中文", "zh-Hant", 270),
		new LanguageDefinition(29, "Slovenčina", "sk", 150)
	});

	public static IReadOnlyList<LanguageDefinition> DisplayItems { get; } = Array.AsReadOnly((from languageDefinition in Items
		orderby (languageDefinition.Id != 0) ? 1 : 0, languageDefinition.DisplayOrder, languageDefinition.Id
		select languageDefinition).ToArray());

	public static event EventHandler? CultureChanged;

	public static LanguageDefinition GetById(int id)
	{
		if (!ById.TryGetValue(id, out LanguageDefinition value))
		{
			return ById[0];
		}
		return value;
	}

	public static bool IsKnownId(int id)
	{
		return ById.ContainsKey(id);
	}

	public static void NotifyCultureChanged()
	{
		ById[0].NotifyDisplayNameChanged();
		CultureChanged?.Invoke(null, EventArgs.Empty);
	}

	public static CultureInfo GetCulture(int id, CultureInfo defaultCulture)
	{
		ArgumentNullException.ThrowIfNull(defaultCulture, "defaultCulture");
		string cultureName = GetById(id).CultureName;
		if (cultureName != null)
		{
			return CultureInfo.GetCultureInfo(cultureName);
		}
		return defaultCulture;
	}
}
