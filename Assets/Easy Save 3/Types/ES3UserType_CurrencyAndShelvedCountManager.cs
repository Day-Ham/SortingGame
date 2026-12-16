using System;
using UnityEngine;

namespace ES3Types
{
	[UnityEngine.Scripting.Preserve]
	[ES3PropertiesAttribute("skillPoints", "upgradePoints", "skillTxt", "upgradeTxt", "shelvedItemText", "isPlayed")]
	public class ES3UserType_CurrencyAndShelvedCountManager : ES3ComponentType
	{
		public static ES3Type Instance = null;

		public ES3UserType_CurrencyAndShelvedCountManager() : base(typeof(CurrencyAndShelvedCountManager)){ Instance = this; priority = 1;}


		protected override void WriteComponent(object obj, ES3Writer writer)
		{
			var instance = (CurrencyAndShelvedCountManager)obj;
			
			writer.WriteProperty("skillPoints", instance.skillPoints, ES3Type_int.Instance);
			writer.WriteProperty("upgradePoints", instance.upgradePoints, ES3Type_int.Instance);
			writer.WritePrivateFieldByRef("skillTxt", instance);
			writer.WritePrivateFieldByRef("upgradeTxt", instance);
			writer.WritePrivateFieldByRef("shelvedItemText", instance);
			writer.WritePrivateField("isPlayed", instance);
		}

		protected override void ReadComponent<T>(ES3Reader reader, object obj)
		{
			var instance = (CurrencyAndShelvedCountManager)obj;
			foreach(string propertyName in reader.Properties)
			{
				switch(propertyName)
				{
					
					case "skillPoints":
						instance.skillPoints = reader.Read<System.Int32>(ES3Type_int.Instance);
						break;
					case "upgradePoints":
						instance.upgradePoints = reader.Read<System.Int32>(ES3Type_int.Instance);
						break;
					case "skillTxt":
					instance = (CurrencyAndShelvedCountManager)reader.SetPrivateField("skillTxt", reader.Read<TMPro.TMP_Text>(), instance);
					break;
					case "upgradeTxt":
					instance = (CurrencyAndShelvedCountManager)reader.SetPrivateField("upgradeTxt", reader.Read<TMPro.TMP_Text>(), instance);
					break;
					case "shelvedItemText":
					instance = (CurrencyAndShelvedCountManager)reader.SetPrivateField("shelvedItemText", reader.Read<TMPro.TMP_Text>(), instance);
					break;
					case "isPlayed":
					instance = (CurrencyAndShelvedCountManager)reader.SetPrivateField("isPlayed", reader.Read<System.Boolean>(), instance);
					break;
					default:
						reader.Skip();
						break;
				}
			}
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		static void ResetStaticVariables()
		{
			Instance = null;
		}
	}


	public class ES3UserType_CurrencyAndShelvedCountManagerArray : ES3ArrayType
	{
		public static ES3Type Instance;

		public ES3UserType_CurrencyAndShelvedCountManagerArray() : base(typeof(CurrencyAndShelvedCountManager[]), ES3UserType_CurrencyAndShelvedCountManager.Instance)
		{
			Instance = this;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		static void ResetStaticVariables()
		{
			Instance = null;
		}
	}
}