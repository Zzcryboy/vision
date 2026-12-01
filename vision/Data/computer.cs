using Microsoft.Win32;
using System;
using System.Management;
using System.Windows.Forms;

/// Computer Information 
public class Computer
{

    public struct computer_information
    {
        public string CpuID; //1.cpu序列号
        public string MacAddress; //2.mac序列号
        public string DiskID; //3.硬盘id
        public string IpAddress; //4.ip地址
        public string LoginUserName; //5.登录用户名
        public string ComputerName; //6.计算机名
        public string SystemType; //7.系统类型
        public string TotalPhysicalMemory; //8.内存量 单位：M
    }

    //1.获取CPU序列号代码 

    public string GetCpuID()
    {
        try
        {
            string cpuInfo = "";//cpu序列号 
            ManagementClass mc = new ManagementClass("Win32_Processor");
            ManagementObjectCollection moc = mc.GetInstances();
            foreach (ManagementObject mo in moc)
            {
                cpuInfo = mo.Properties["ProcessorId"].Value.ToString();
            }
            moc = null;
            mc = null;
            return cpuInfo;
        }
        catch
        {
            return "unknow";
        }
        finally
        {
        }

    }

    //2.获取网卡硬件地址 

    public string GetMacAddress()
    {
        try
        {
            string mac = "";
            ManagementClass mc = new ManagementClass("Win32_NetworkAdapterConfiguration");
            ManagementObjectCollection moc = mc.GetInstances();
            foreach (ManagementObject mo in moc)
            {
                if ((bool)mo["IPEnabled"] == true)
                {
                    mac = mo["MacAddress"].ToString();
                    break;
                }
            }
            moc = null;
            mc = null;
            return mac;
        }
        catch
        {
            return "unknow";
        }
        finally
        {
        }

    }

    //3.获取硬盘ID 
    public string GetDiskID()
    {
        try
        {
            String HDid = "";
            ManagementClass mc = new ManagementClass("Win32_DiskDrive");
            ManagementObjectCollection moc = mc.GetInstances();
            foreach (ManagementObject mo in moc)
            {
                HDid = (string)mo.Properties["Model"].Value;
            }
            moc = null;
            mc = null;
            return HDid;
        }
        catch
        {
            return "unknow";
        }
        finally
        {
        }

    }


    //4.获取IP地址 

    public string GetIPAddress()
    {
        try
        {
            string st = "";
            ManagementClass mc = new ManagementClass("Win32_NetworkAdapterConfiguration");
            ManagementObjectCollection moc = mc.GetInstances();
            foreach (ManagementObject mo in moc)
            {
                if ((bool)mo["IPEnabled"] == true)
                {
                    //st=mo["IpAddress"].ToString(); 
                    System.Array ar;
                    ar = (System.Array)(mo.Properties["IpAddress"].Value);
                    st = ar.GetValue(0).ToString();
                    break;
                }
            }
            moc = null;
            mc = null;
            return st;
        }
        catch
        {
            return "unknow";
        }
        finally
        {
        }

    }



    /// 5.操作系统的登录用户名 
    public string GetUserName()
    {
        try
        {
            string un = "";
            un = Environment.UserName;
            return un;
        }
        catch
        {
            return "unknow";
        }
        finally
        {
        }

    }



    //6.获取计算机名
    public string GetComputerName()
    {
        try
        {
            return System.Environment.MachineName;
        }
        catch
        {
            return "unknow";
        }
        finally
        {
        }
    }
    ///7 PC类型 
    public string GetSystemType()
    {
        try
        {
            string st = "";
            ManagementClass mc = new ManagementClass("Win32_ComputerSystem");
            ManagementObjectCollection moc = mc.GetInstances();
            foreach (ManagementObject mo in moc)
            {

                st = mo["SystemType"].ToString();

            }
            moc = null;
            mc = null;
            return st;
        }
        catch
        {
            return "unknow";
        }
        finally
        {
        }
    }

    /// 8.物理内存 

    public string GetTotalPhysicalMemory()
    {
        try
        {

            string st = "";
            ManagementClass mc = new ManagementClass("Win32_ComputerSystem");
            ManagementObjectCollection moc = mc.GetInstances();
            foreach (ManagementObject mo in moc)
            {

                st = mo["TotalPhysicalMemory"].ToString();

            }
            moc = null;
            mc = null;
            return st;
        }
        catch
        {
            return "unknow";
        }
    }

    /// <summary>
    /// 向Windows注册表写入值。
    /// </summary>
    /// <param name="keyPath">注册表键的路径。</param>
    /// <param name="valueName">注册表值的名称。</param>
    /// <param name="value">要写入注册表的值。</param>
    public void WriteRegistryValue(string keyPath, string valueName, object value)
    {
        try
        {
            using (RegistryKey key = Registry.LocalMachine.CreateSubKey(keyPath))
            {
                key?.SetValue(valueName, value);
            }
        }
        catch (Exception ex)
        {
            //这个地方可按照业务自行处理
            MessageBox.Show($"写入注册表值时出错: {ex.Message}");
        }

    }
    /// <summary>
    /// 从Windows注册表中读取值。
    /// </summary>
    /// <param name="keyPath">注册表键的路径。</param>
    /// <param name="valueName">注册表值的名称。</param>
    /// <returns>从注册表中读取的值，如果未找到则为null。</returns>
    public string ReadRegistryValue(string keyPath, string valueName)
    {
        try
        {
            using (RegistryKey key = Registry.LocalMachine.OpenSubKey(keyPath))
            {
                return key?.GetValue(valueName).ToString();
            }
        }
        catch (Exception ex)
        {
            //这个地方可按照业务自行处理
            MessageBox.Show($"读取注册表值时出错: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// 从Windows注册表中删除值。
    /// </summary>
    /// <param name="keyPath">注册表键的路径。</param>
    /// <param name="valueName">注册表值的名称。</param>
    public void DeleteRegistryValue(string keyPath, string valueName)
    {
        try
        {
            using (RegistryKey key = Registry.LocalMachine.OpenSubKey(keyPath, true))
            {
                key?.DeleteValue(valueName);
            }
        }
        catch (Exception ex)
        {
            //这个地方可按照业务自行处理
            MessageBox.Show($"删除注册表值时出错: {ex.Message}");
        }

    }

    /// <summary>
    /// 检查注册表键是否存在。
    /// </summary>
    /// <param name="keyPath">注册表键的路径。</param>
    /// <returns>如果注册表键存在，则为true；否则为false。</returns>
    public static bool RegistryKeyExists(string keyPath)
    {
        return Registry.LocalMachine.OpenSubKey(keyPath) != null;

    }

}


