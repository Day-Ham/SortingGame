using System;
using UnityEngine;

namespace ES3Types
{
	[UnityEngine.Scripting.Preserve]
	[ES3PropertiesAttribute("speed")]
	public class ES3UserType_NavMeshAgent : ES3ComponentType
	{
		public static ES3Type Instance = null;

		public ES3UserType_NavMeshAgent() : base(typeof(UnityEngine.AI.NavMeshAgent)){ Instance = this; priority = 1;}


		protected override void WriteComponent(object obj, ES3Writer writer)
		{
			var instance = (UnityEngine.AI.NavMeshAgent)obj;
			
			writer.WriteProperty("speed", instance.speed, ES3Type_float.Instance);
		}

		protected override void ReadComponent<T>(ES3Reader reader, object obj)
		{
			var instance = (UnityEngine.AI.NavMeshAgent)obj;
			foreach(string propertyName in reader.Properties)
			{
				switch(propertyName)
				{
					
					case "speed":
						instance.speed = reader.Read<System.Single>(ES3Type_float.Instance);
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


	public class ES3UserType_NavMeshAgentArray : ES3ArrayType
	{
		public static ES3Type Instance;

		public ES3UserType_NavMeshAgentArray() : base(typeof(UnityEngine.AI.NavMeshAgent[]), ES3UserType_NavMeshAgent.Instance)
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