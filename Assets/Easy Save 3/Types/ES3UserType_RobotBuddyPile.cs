using System;
using UnityEngine;

namespace ES3Types
{
	[UnityEngine.Scripting.Preserve]
	[ES3PropertiesAttribute("pileFound", "targetItem", "heldItem", "destinationType", "targetDestination", "roamWaitTime", "roamTimer", "patrolPoints", "enabled")]
	public class ES3UserType_RobotBuddyPile : ES3ComponentType
	{
		public static ES3Type Instance = null;

		public ES3UserType_RobotBuddyPile() : base(typeof(RobotBuddyPile)){ Instance = this; priority = 1;}


		protected override void WriteComponent(object obj, ES3Writer writer)
		{
			var instance = (RobotBuddyPile)obj;
			
			writer.WritePrivateField("pileFound", instance);
			writer.WritePropertyByRef("targetItem", instance.targetItem);
			writer.WritePrivateFieldByRef("heldItem", instance);
			writer.WritePrivateField("destinationType", instance);
			writer.WriteProperty("targetDestination", instance.targetDestination, ES3Type_Vector3.Instance);
			writer.WritePrivateField("roamWaitTime", instance);
			writer.WritePrivateField("roamTimer", instance);
			writer.WriteProperty("patrolPoints", instance.patrolPoints, ES3Internal.ES3TypeMgr.GetOrCreateES3Type(typeof(System.Collections.Generic.List<UnityEngine.Transform>)));
			writer.WriteProperty("enabled", instance.enabled, ES3Type_bool.Instance);
		}

		protected override void ReadComponent<T>(ES3Reader reader, object obj)
		{
			var instance = (RobotBuddyPile)obj;
			foreach(string propertyName in reader.Properties)
			{
				switch(propertyName)
				{
					
					case "pileFound":
					instance = (RobotBuddyPile)reader.SetPrivateField("pileFound", reader.Read<System.Boolean>(), instance);
					break;
					case "targetItem":
						instance.targetItem = reader.Read<Item>(ES3UserType_Item.Instance);
						break;
					case "heldItem":
					instance = (RobotBuddyPile)reader.SetPrivateField("heldItem", reader.Read<Item>(), instance);
					break;
					case "destinationType":
					instance = (RobotBuddyPile)reader.SetPrivateField("destinationType", reader.Read<RobotBuddyPile.DestinationType>(), instance);
					break;
					case "targetDestination":
						instance.targetDestination = reader.Read<UnityEngine.Vector3>(ES3Type_Vector3.Instance);
						break;
					case "roamWaitTime":
					instance = (RobotBuddyPile)reader.SetPrivateField("roamWaitTime", reader.Read<System.Single>(), instance);
					break;
					case "roamTimer":
					instance = (RobotBuddyPile)reader.SetPrivateField("roamTimer", reader.Read<System.Single>(), instance);
					break;
					case "patrolPoints":
						instance.patrolPoints = reader.Read<System.Collections.Generic.List<UnityEngine.Transform>>();
						break;
					case "enabled":
						instance.enabled = reader.Read<System.Boolean>(ES3Type_bool.Instance);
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


	public class ES3UserType_RobotBuddyPileArray : ES3ArrayType
	{
		public static ES3Type Instance;

		public ES3UserType_RobotBuddyPileArray() : base(typeof(RobotBuddyPile[]), ES3UserType_RobotBuddyPile.Instance)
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