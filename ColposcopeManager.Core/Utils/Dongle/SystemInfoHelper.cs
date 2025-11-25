using System.Diagnostics;
using System.Linq;
using System.Management;

namespace ColposcopeManager.Core.Utils.Dongle
{
	public static class SystemInfoHelper
	{
		//Return a hardware identifier
		private static string Identifier(string wmiClass, string wmiProperty)
		{
			string result = "";
			ManagementClass mc = new ManagementClass(wmiClass);
			ManagementObjectCollection moc = mc.GetInstances();
			foreach (ManagementObject mo in moc.Cast<ManagementObject>())
			{
				//Only get the first one
				if (result == "")
				{
					try
					{
						object v = mo.GetPropertyValue(wmiProperty);
						if (v != null)
						{
							result = v.ToString();
							break;
						}
						break;
					}
					catch { }
					if (result != "")
					{
						break;
					}
					try
					{
						object v = mo.GetQualifierValue(wmiProperty);
						if (v != null)
						{
							result = v.ToString();
							break;
						}
					}
					catch { }
				}
			}
			return result;
		}

		public static string HardwareID()
		{
			//Uses first CPU identifier available in order of preference
			//Don't get all identifiers, as it is very time consuming
			//return Identifier("Win32_Processor", "UUID");

			string result = string.Join("|",
				Identifier("Win32_Processor", "ProcessorId"),
				BaseBoard_UUID()
			);
			return result;
		}

		private static string BaseBoard_UUID()
		{
			try
			{
				ManagementObjectSearcher searcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_ComputerSystemProduct");

				string result = "";
				foreach (ManagementObject queryObj in searcher.Get().Cast<ManagementObject>())
				{
					result = queryObj["UUID"].ToString();
				}
				return result;
			}
			catch (ManagementException ex)
			{
                return "";
			}
		}

	}
}
