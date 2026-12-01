using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace vision.Data
{
    internal class Super_dog
    {
        private static Super_dog _instance = null;
        public static Super_dog GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new Super_dog();
                }
                return _instance;
            }
        }
        public class JDKEY_DEFINE
        {
            public const uint DONGLE_SUCCESS = 0x00000000;        // 操作成功
            public const uint DONGLE_NOT_FOUND = 0x80000001;        // 未找到指定的加密机
            public const uint DONGLE_NOT_OPEN = 0x80000002;        // 尚未打开加密机
            public const uint DONGLE_INVALID_PARAMETER = 0x80000003;           // 参数错误
            public const uint DONGLE_FAILED = 0x80000004;        // 操作失败
            public const uint DONGLE_NOT_SUPPORT = 0x80000005;        // 操作不支持
            public const uint DONGLE_RUN_APP_ERROR = 0x80000006;        // 运行APP错误
            public const uint DONGLE_SESSIONKEY_FAILED = 0x80000007;        // 协商通信密钥失败
            public const uint DONGLE_SESSIONKEY_NOT_GEN = 0x80000008;        // 尚未协商通信密钥
            public const uint DONGLE_SESSIONKEY_FULL = 0x80000009;        // 会话密钥己满
            public const uint DONGLE_ADMINPIN_NOT_CHECK = 0x8000000A;          // 管理员密码没有验证
            public const uint DONGLE_USERPIN_NOT_CHECK = 0x8000000B;           // 用户密码没有验证
            public const uint DONGLE_PIN_BLOCKED = 0x8000000C;         // PIN码已锁死
            public const uint DONGLE_INCORRECT_PIN = 0x8000000D;           // PIN码错误
            public const uint DONGLE_FILE_EXIST = 0x8000000E;          // 文件已存在
            public const uint DONGLE_FILE_NOT_FOUND = 0x8000000F;          // 未找到指定的文件
            public const uint DONGLE_FILE_READ_ERROR = 0x80000010;        // 读取文件错误
            public const uint DONGLE_FILE_WRITE_ERROR = 0x80000011;        // 写入文件错误
            public const uint DONGLE_COMM_ERROR = 0x80000012;          // 通讯错误	
            public const uint DONGLE_ERROR_UNKNOWN = 0xFFFFFFFF;           // 未知的错误
        }

        //加密锁信息
        [StructLayout(LayoutKind.Sequential)]
        public struct DONGLE_INFO
        {
            public uint m_Ver_Hardware;      //硬件版本 (Bit0指示是否带硬时钟)
            public uint m_Ver_Firmware;      //固件版本
            public uint m_RealTime_UTC;      //UTC实时钟
            public uint m_ProductID;         //产品ID	
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
            public byte[] m_HardSN;            //16字节的硬件SN
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            public byte[] m_BirthDay;          //出厂时间
        }

        //RSA私钥格式(兼容1024,2048)
        [StructLayout(LayoutKind.Sequential)]
        public struct RSA_PRIVATE_KEY
        {
            public uint bits;                   // length in bits of modulus        	
            public uint modulus;                  // modulus  
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
            public byte[] publicExponent;       // public exponent
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
            public byte[] exponent;       // public exponent
        }

        [DllImport("jdkeyarm_x64.dll", EntryPoint = "JDKey_Enum")]
        public static extern uint JDKey_Enum_64(ref DONGLE_INFO pDongleInfo, ref int pCount);

        [DllImport("jdkeyarm_x64.dll", EntryPoint = "JDKey_Open")]
        public static extern uint JDKey_Open_64(ref uint phDongle, string pPID, int index);

        [DllImport("jdkeyarm_x64.dll", EntryPoint = "JDKey_Close")]
        public static extern uint JDKey_Close_64(uint hDongle);

        [DllImport("jdkeyarm_x64.dll", EntryPoint = "JDKey_GetDongleInfo")]
        public static extern uint JDKey_GetDongleInfo_64(uint hDongle, ref DONGLE_INFO pDongleInfo);

        public static bool IsSys64bit()
        {
            if (IntPtr.Size == 8)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool _init(string pPid)
        {
            uint iret = 0;
            int Count = 1;
            DONGLE_INFO pDongleInfo = new DONGLE_INFO();
            uint hDongle = 0;

            iret = JDKey_Enum_64(ref pDongleInfo, ref Count);
            if (iret != 0)
            {
                return false;
            }

            iret = JDKey_Open_64(ref hDongle, pPid, 0);

            if (iret != JDKEY_DEFINE.DONGLE_SUCCESS)
            {
                return false;
            }
            iret = JDKey_GetDongleInfo_64(hDongle, ref pDongleInfo);
            if (iret != JDKEY_DEFINE.DONGLE_SUCCESS)
            {
                return false;
            }
            iret = JDKey_Close_64(hDongle);

            return true;

        }

    }
}
