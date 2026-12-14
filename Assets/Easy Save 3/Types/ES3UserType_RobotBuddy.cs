using System;
using UnityEngine;

namespace ES3Types
{
	[UnityEngine.Scripting.Preserve]
	[ES3PropertiesAttribute("pickupSpeed", "stoppingDistFromShelf", "putDownSpeed", "targetDestination", "targetItem", "heldObject", "roamWaitTime", "roamTimer", "patrolPoints", "enabled")]
	public class ES3UserType_RobotBuddy : ES3ComponentType
	{
		public static ES3Type Instance = null;

		public ES3UserType_RobotBuddy() : base(typeof(RobotBuddy)){ Instance = this; priority = 1;}


		protected override void WriteComponent(object obj, ES3Writer writer)
		{
			var instance = (RobotBuddy)obj;
			
			writer.WritePrivateField("pickupSpeed", instance);
			writer.WritePrivateField("stoppingDistFromShelf", instance);
			writer.WritePrivateField("putDownSpeed", instance);
			writer.WriteProperty("targetDestination", instance.targetDestination, ES3Type_Vector3.Instance);
			writer.WritePropertyByRef("targetItem", instance.targetItem);
			writer.WritePropertyByRef("heldObject", instance.heldObject);
			writer.WritePrivateField("roamWaitTime", instance);
			writer.WritePrivateField("roamTimer", instance);
			writer.WriteProperty("patrolPoints", instance.patrolPoints, ES3Internal.ES3TypeMgr.GetOrCreateES3Type(typeof(System.Collections.Generic.List<UnityEngine.Transform>)));
			writer.WriteProperty("enabled", instance.enabled, ES3Type_bool.Instance);
		}

		protected override void ReadComponent<T>(ES3Reader reader, object obj)
		{
			var instance = (RobotBuddy)obj;
			foreach(string propertyName in reader.Properties)
			{
				switch(propertyName)
				{
					
					case "pickupSpeed":
					instance = (RobotBuddy)reader.SetPrivateField("pickupSpeed", reader.Read<System.Single>(), instance);
					break;
					case "stoppingDistFromShelf":
					instance = (RobotBuddy)reader.SetPrivateField("stoppingDistFromShelf", reader.Read<System.Single>(), instance);
					break;
					case "putDownSpeed":
					instance = (RobotBuddy)reader.SetPrivateField("putDownSpeed", reader.Read<System.Single>(), instance);
					break;
					case "targetDestination":
						instance.targetDestination = reader.Read<UnityEngine.Vector3>(ES3Type_Vector3.Instance);
						break;
					case "targetItem":
						instance.targetItem = reader.Read<Item>(ES3UserType_Item.Instance);
						break;
					case "heldObject":
						instance.heldObject = reader.Read<UnityEngine.GameObject>(ES3Type_GameObject.Instance);
						break;
					case "roamWaitTime":
					instance = (RobotBuddy)reader.SetPrivateField("roamWaitTime", reader.Read<System.Single>(), instance);
					break;
					case "roamTimer":
					instance = (RobotBuddy)reader.SetPrivateField("roamTimer", reader.Read<System.Single>(), instance);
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


	public class ES3UserType_RobotBuddyArray : ES3ArrayType
	{
		public static ES3Type Instance;

		public ES3UserType_RobotBuddyArray() : base(typeof(RobotBuddy[]), ES3UserType_RobotBuddy.Instance)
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