using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace CarScannerMaui.Coding.DB.MQB;

internal class MIB2LanguageModel : ObservableCollection<LanguageItem>, INotifyPropertyChanged
{
	private int MaxItems = 64;

	private LanguageItem _DefaultLanguage;

	public LanguageItem DefaultLanguage
	{
		get
		{
			return _DefaultLanguage;
		}
		set
		{
			if (value != _DefaultLanguage)
			{
				_DefaultLanguage = value;
				OnPropertyChanged(new PropertyChangedEventArgs("DefaultLanguage"));
			}
		}
	}

	public List<LanguageItem> SelectedItems { get; private set; } = new List<LanguageItem>();

	public MIB2LanguageModel(byte[] dataset280, byte[] dataset2d00)
	{
		Add(new LanguageItem("af_ZA", "Afrikaans (South Africa)"));
		Add(new LanguageItem("ar_AE", "Arabic (U.A.E.)"));
		Add(new LanguageItem("ar_BH", "Arabic (Bahrain)"));
		Add(new LanguageItem("ar_DZ", "Arabic (Algeria)"));
		Add(new LanguageItem("ar_EG", "Arabic (Egypt)"));
		Add(new LanguageItem("ar_IQ", "Arabic (Iraq)"));
		Add(new LanguageItem("ar_JO", "Arabic (Jordan)"));
		Add(new LanguageItem("ar_KW", "Arabic (Kuwait)"));
		Add(new LanguageItem("ar_LB", "Arabic (Lebanon)"));
		Add(new LanguageItem("ar_LY", "Arabic (Libya)"));
		Add(new LanguageItem("ar_MA", "Arabic (Morocco)"));
		Add(new LanguageItem("ar_OM", "Arabic (Oman)"));
		Add(new LanguageItem("ar_QA", "Arabic (Qatar)"));
		Add(new LanguageItem("ar_SA", "Arabic (Saudi Arabia)"));
		Add(new LanguageItem("ar_SY", "Arabic (Syria)"));
		Add(new LanguageItem("ar_TN", "Arabic (Tunisia)"));
		Add(new LanguageItem("ar_YE", "Arabic (Yemen)"));
		Add(new LanguageItem("az_AZ", "Azeri (Latin) (Azerbaijan)"));
		Add(new LanguageItem("az_AZ", "Azeri (Cyrillic) (Azerbaijan)"));
		Add(new LanguageItem("be_BY", "Belarusian (Belarus)"));
		Add(new LanguageItem("bg_BG", "Bulgarian (Bulgaria)"));
		Add(new LanguageItem("bs_BA", "Bosnian (Bosnia and Herzegovina)"));
		Add(new LanguageItem("ca_ES", "Catalan (Spain)"));
		Add(new LanguageItem("cs_CZ", "Czech (Czech Republic)"));
		Add(new LanguageItem("cy_GB", "Welsh (United Kingdom)"));
		Add(new LanguageItem("da_DK", "Danish (Denmark)"));
		Add(new LanguageItem("de_AT", "German (Austria)"));
		Add(new LanguageItem("de_CH", "German (Switzerland)"));
		Add(new LanguageItem("de_DE", "German (Germany)"));
		Add(new LanguageItem("de_LI", "German (Liechtenstein)"));
		Add(new LanguageItem("de_LU", "German (Luxembourg)"));
		Add(new LanguageItem("dv_MV", "Divehi (Maldives)"));
		Add(new LanguageItem("el_GR", "Greek (Greece)"));
		Add(new LanguageItem("en_AU", "English (Australia)"));
		Add(new LanguageItem("en_BZ", "English (Belize)"));
		Add(new LanguageItem("en_CA", "English (Canada)"));
		Add(new LanguageItem("en_CB", "English (Caribbean)"));
		Add(new LanguageItem("en_GB", "English (United Kingdom)"));
		Add(new LanguageItem("en_IE", "English (Ireland)"));
		Add(new LanguageItem("en_JM", "English (Jamaica)"));
		Add(new LanguageItem("en_NZ", "English (New Zealand)"));
		Add(new LanguageItem("en_PH", "English (Republic of the Philippines)"));
		Add(new LanguageItem("en_TT", "English (Trinidad and Tobago)"));
		Add(new LanguageItem("en_US", "English (United States)"));
		Add(new LanguageItem("en_ZA", "English (South Africa)"));
		Add(new LanguageItem("en_ZW", "English (Zimbabwe)"));
		Add(new LanguageItem("es_AR", "Spanish (Argentina)"));
		Add(new LanguageItem("es_BO", "Spanish (Bolivia)"));
		Add(new LanguageItem("es_CL", "Spanish (Chile)"));
		Add(new LanguageItem("es_CO", "Spanish (Colombia)"));
		Add(new LanguageItem("es_CR", "Spanish (Costa Rica)"));
		Add(new LanguageItem("es_DO", "Spanish (Dominican Republic)"));
		Add(new LanguageItem("es_EC", "Spanish (Ecuador)"));
		Add(new LanguageItem("es_ES", "Spanish (Castilian)"));
		Add(new LanguageItem("es_ES", "Spanish (Spain)"));
		Add(new LanguageItem("es_GT", "Spanish (Guatemala)"));
		Add(new LanguageItem("es_HN", "Spanish (Honduras)"));
		Add(new LanguageItem("es_MX", "Spanish (Mexico)"));
		Add(new LanguageItem("es_NI", "Spanish (Nicaragua)"));
		Add(new LanguageItem("es_PA", "Spanish (Panama)"));
		Add(new LanguageItem("es_PE", "Spanish (Peru)"));
		Add(new LanguageItem("es_PR", "Spanish (Puerto Rico)"));
		Add(new LanguageItem("es_PY", "Spanish (Paraguay)"));
		Add(new LanguageItem("es_SV", "Spanish (El Salvador)"));
		Add(new LanguageItem("es_UY", "Spanish (Uruguay)"));
		Add(new LanguageItem("es_VE", "Spanish (Venezuela)"));
		Add(new LanguageItem("et_EE", "Estonian (Estonia)"));
		Add(new LanguageItem("eu_ES", "Basque (Spain)"));
		Add(new LanguageItem("fa_IR", "Farsi (Iran)"));
		Add(new LanguageItem("fi_FI", "Finnish (Finland)"));
		Add(new LanguageItem("fo_FO", "Faroese (Faroe Islands)"));
		Add(new LanguageItem("fr_BE", "French (Belgium)"));
		Add(new LanguageItem("fr_CA", "French (Canada)"));
		Add(new LanguageItem("fr_CH", "French (Switzerland)"));
		Add(new LanguageItem("fr_FR", "French (France)"));
		Add(new LanguageItem("fr_LU", "French (Luxembourg)"));
		Add(new LanguageItem("fr_MC", "French (Principality of Monaco)"));
		Add(new LanguageItem("gl_ES", "Galician (Spain)"));
		Add(new LanguageItem("gu_IN", "Gujarati (India)"));
		Add(new LanguageItem("he_IL", "Hebrew (Israel)"));
		Add(new LanguageItem("hi_IN", "Hindi (India)"));
		Add(new LanguageItem("hr_BA", "Croatian (Bosnia and Herzegovina)"));
		Add(new LanguageItem("hr_HR", "Croatian (Croatia)"));
		Add(new LanguageItem("hu_HU", "Hungarian (Hungary)"));
		Add(new LanguageItem("hy_AM", "Armenian (Armenia)"));
		Add(new LanguageItem("id_ID", "Indonesian (Indonesia)"));
		Add(new LanguageItem("is_IS", "Icelandic (Iceland)"));
		Add(new LanguageItem("it_CH", "Italian (Switzerland)"));
		Add(new LanguageItem("it_IT", "Italian (Italy)"));
		Add(new LanguageItem("ja_JP", "Japanese (Japan)"));
		Add(new LanguageItem("ka_GE", "Georgian (Georgia)"));
		Add(new LanguageItem("kk_KZ", "Kazakh (Kazakhstan)"));
		Add(new LanguageItem("kn_IN", "Kannada (India)"));
		Add(new LanguageItem("ko_KR", "Korean (Korea)"));
		Add(new LanguageItem("kok_IN", "Konkani (India)"));
		Add(new LanguageItem("ky_KG", "Kyrgyz (Kyrgyzstan)"));
		Add(new LanguageItem("lt_LT", "Lithuanian (Lithuania)"));
		Add(new LanguageItem("lv_LV", "Latvian (Latvia)"));
		Add(new LanguageItem("mi_NZ", "Maori (New Zealand)"));
		Add(new LanguageItem("mk_MK", "FYRO Macedonian (Former Yugoslav Republic of Macedonia)"));
		Add(new LanguageItem("mn_MN", "Mongolian (Mongolia)"));
		Add(new LanguageItem("mr_IN", "Marathi (India)"));
		Add(new LanguageItem("ms_BN", "Malay (Brunei Darussalam)"));
		Add(new LanguageItem("ms_MY", "Malay (Malaysia)"));
		Add(new LanguageItem("mt_MT", "Maltese (Malta)"));
		Add(new LanguageItem("nb_NO", "Norwegian (Bokm?l) (Norway)"));
		Add(new LanguageItem("nl_BE", "Dutch (Belgium)"));
		Add(new LanguageItem("nl_NL", "Dutch (Netherlands)"));
		Add(new LanguageItem("nn_NO", "Norwegian (Nynorsk) (Norway)"));
		Add(new LanguageItem("ns_ZA", "Northern Sotho (South Africa)"));
		Add(new LanguageItem("pa_IN", "Punjabi (India)"));
		Add(new LanguageItem("pl_PL", "Polish (Poland)"));
		Add(new LanguageItem("ps_AR", "Pashto (Afghanistan)"));
		Add(new LanguageItem("pt_BR", "Portuguese (Brazil)"));
		Add(new LanguageItem("pt_PT", "Portuguese (Portugal)"));
		Add(new LanguageItem("qu_BO", "Quechua (Bolivia)"));
		Add(new LanguageItem("qu_EC", "Quechua (Ecuador)"));
		Add(new LanguageItem("qu_PE", "Quechua (Peru)"));
		Add(new LanguageItem("ro_RO", "Romanian (Romania)"));
		Add(new LanguageItem("ru_RU", "Russian (Russia)"));
		Add(new LanguageItem("sa_IN", "Sanskrit (India)"));
		Add(new LanguageItem("se_FI", "Sami (Northern) (Finland)"));
		Add(new LanguageItem("se_FI", "Sami (Skolt) (Finland)"));
		Add(new LanguageItem("se_FI", "Sami (Inari) (Finland)"));
		Add(new LanguageItem("se_NO", "Sami (Northern) (Norway)"));
		Add(new LanguageItem("se_NO", "Sami (Lule) (Norway)"));
		Add(new LanguageItem("se_NO", "Sami (Southern) (Norway)"));
		Add(new LanguageItem("se_SE", "Sami (Northern) (Sweden)"));
		Add(new LanguageItem("se_SE", "Sami (Lule) (Sweden)"));
		Add(new LanguageItem("se_SE", "Sami (Southern) (Sweden)"));
		Add(new LanguageItem("sk_SK", "Slovak (Slovakia)"));
		Add(new LanguageItem("sl_SI", "Slovenian (Slovenia)"));
		Add(new LanguageItem("sq_AL", "Albanian (Albania)"));
		Add(new LanguageItem("sr_BA", "Serbian (Latin) (Bosnia and Herzegovina)"));
		Add(new LanguageItem("sr_BA", "Serbian (Cyrillic) (Bosnia and Herzegovina)"));
		Add(new LanguageItem("sr_SP", "Serbian (Latin) (Serbia and Montenegro)"));
		Add(new LanguageItem("sr_SP", "Serbian (Cyrillic) (Serbia and Montenegro)"));
		Add(new LanguageItem("sv_FI", "Swedish (Finland)"));
		Add(new LanguageItem("sv_SE", "Swedish (Sweden)"));
		Add(new LanguageItem("sw_KE", "Swahili (Kenya)"));
		Add(new LanguageItem("syr_SY", "Syriac (Syria)"));
		Add(new LanguageItem("ta_IN", "Tamil (India)"));
		Add(new LanguageItem("te_IN", "Telugu (India)"));
		Add(new LanguageItem("th_TH", "Thai (Thailand)"));
		Add(new LanguageItem("tl_PH", "Tagalog (Philippines)"));
		Add(new LanguageItem("tn_ZA", "Tswana (South Africa)"));
		Add(new LanguageItem("tr_TR", "Turkish (Turkey)"));
		Add(new LanguageItem("tt_RU", "Tatar (Russia)"));
		Add(new LanguageItem("uk_UA", "Ukrainian (Ukraine)"));
		Add(new LanguageItem("ur_PK", "Urdu (Islamic Republic of Pakistan)"));
		Add(new LanguageItem("uz_UZ", "Uzbek (Latin) (Uzbekistan)"));
		Add(new LanguageItem("uz_UZ", "Uzbek (Cyrillic) (Uzbekistan)"));
		Add(new LanguageItem("vi_VN", "Vietnamese (Viet Nam)"));
		Add(new LanguageItem("xh_ZA", "Xhosa (South Africa)"));
		Add(new LanguageItem("zh_CN", "Chinese (S)"));
		Add(new LanguageItem("zh_HK", "Chinese (Hong Kong)"));
		Add(new LanguageItem("zh_MO", "Chinese (Macau)"));
		Add(new LanguageItem("zh_SG", "Chinese (Singapore)"));
		Add(new LanguageItem("zh_TW", "Chinese (T)"));
		Add(new LanguageItem("zu_ZA", "Zulu (South Africa)"));
		string[] array = Parse0x2D00(dataset2d00);
		foreach (string code in array)
		{
			LanguageItem languageItem = this.FirstOrDefault((LanguageItem languageItem2) => languageItem2.Code == code);
			if (languageItem != null)
			{
				languageItem.IsChecked = true;
				continue;
			}
			languageItem = new LanguageItem(code, code)
			{
				IsChecked = true
			};
			Add(languageItem);
		}
		Parse0x280(dataset280);
		using IEnumerator<LanguageItem> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.PropertyChanged += Item_PropertyChanged;
		}
	}

	private string[] Parse0x280(byte[] data)
	{
		string[] array = new string[3];
		for (int num = 0; num < 3; num++)
		{
			int index = num * 6;
			string text = Encoding.ASCII.GetString(data, index, 5);
			array[num] = text;
		}
		return array;
	}

	private string[] Parse0x2D00(byte[] data)
	{
		int num = data[0];
		List<string> list = new List<string>(num);
		for (int num2 = 0; num2 < num; num2++)
		{
			int index = 1 + num2 * 6;
			string item = Encoding.ASCII.GetString(data, index, 5);
			list.Add(item);
		}
		return list.ToArray();
	}

	private void Item_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsChecked")
		{
			List<LanguageItem> list = this.Where((LanguageItem languageItem) => languageItem.IsChecked).ToList();
			if (list.Count > MaxItems)
			{
				(sender as LanguageItem).IsChecked = false;
			}
			SelectedItems = list;
			OnPropertyChanged(new PropertyChangedEventArgs("SelectedItems"));
			if (!SelectedItems.Contains(DefaultLanguage))
			{
				DefaultLanguage = SelectedItems.FirstOrDefault();
			}
		}
	}
}
