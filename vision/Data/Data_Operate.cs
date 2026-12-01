using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;

namespace vision
{
    class Data_Operate
    {

        private static Data_Operate _instance = null;
        public static Data_Operate GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new Data_Operate();
                }
                return _instance;
            }
        }

        public string StringToHexString(string s, Encoding encode)
        {
            byte[] b = encode.GetBytes(s);//按照指定编码将string编程字节数组
            string result = string.Empty;
            for (int i = 0; i < b.Length; i++)//逐字节变为16进制字符
            {
                result += Convert.ToString(b[i], 16) + " ";
            }
            return result;
        }

        public string StringToHexString1(string s, Encoding encode)
        {
            byte[] b = encode.GetBytes(s);//按照指定编码将string编程字节数组
            string result = string.Empty;
            for (int i = 0; i < b.Length; i++)//逐字节变为16进制字符
            {
                result += Convert.ToString(b[i], 16);
            }
            return result;
        }

        public string HexStringToString(string hs, Encoding encode)
        {
            string strTemp = "";
            byte[] b = new byte[hs.Length / 2];
            for (int i = 0; i < hs.Length / 2; i++)
            {
                strTemp = hs.Substring(i * 2, 2);
                b[i] = Convert.ToByte(strTemp, 16);
            }
            //按照指定编码将字节数组变为字符串
            return encode.GetString(b);
        }

        //将byte[]转为16进制字符串
        public string byteToHexStr(byte[] bytes)
        {
            string returnStr = "";
            if (bytes != null)
            {
                for (int i = 0; i < bytes.Length; i++)
                {
                    returnStr += bytes[i].ToString("X2");
                }
            }
            return returnStr;
        }

        //将16进制的字符串转为byte[]
        public byte[] strToToHexByte(string hexString)
        {
            hexString = hexString.Replace(" ", "");
            if ((hexString.Length % 2) != 0)
                hexString += " ";
            byte[] returnBytes = new byte[hexString.Length / 2];
            for (int i = 0; i < returnBytes.Length; i++)
                returnBytes[i] = Convert.ToByte(hexString.Substring(i * 2, 2), 16);
            return returnBytes;
        }

        public string CheckSum(string SourseData)
        {
            int data = 0;

            string SumData;

            //byte[] ConvertBytes=strToToHexByte(SourseData);

            for (int i = 0; i < SourseData.Length / 2; i++)
            {
                data += Convert.ToInt32(SourseData.Substring(i * 2, 2), 16);
            }

            SumData = StringToHexString1(data.ToString("X2"), Encoding.UTF8);

            return SumData.Substring(SumData.Length - 4, 4);

        }

        //字节数组转换为浮点数
        public float ToFloat(byte[] data)
        {
            float a = 0;
            byte i;
            byte[] x = data;
            unsafe
            {
                void* pf;
                fixed (byte* px = x)
                {
                    pf = &a;
                    for (i = 0; i < data.Length; i++)
                    {
                        *((byte*)pf + i) = *(px + i);
                    }
                }
            }
            return a;
        }

        //浮点数转换为字节数组
        public byte[] ToByte(float data)
        {
            unsafe
            {
                byte* pdata = (byte*)&data;
                byte[] byteArray = new byte[sizeof(float)];
                for (int i = 0; i < sizeof(float); ++i)
                    byteArray[i] = *pdata++;

                return byteArray;
            }
        }

        //浮点数转换为字符串
        public string ToFloatString(float data)
        {
            byte[] ByteData = new byte[4];

            string ss;

            ByteData = ToByte(data);

            string result = string.Empty;

            for (int i = ByteData.Length - 1; i >= 0; i--)//逐字节变为16进制字符
            {
                ss = Convert.ToString(ByteData[i], 16);
                if (ss.Length < 2) ss = "0" + ss;
                ss = ss.ToUpper();

                result += ss;
            }

            return result;
        }


        public void GetNum(string Num, ref string[] strSplit)
        {
            strSplit = Num.Split('.');
        }

        /// <summary>
        /// 将ASCII码转换为字符
        /// </summary>
        /// <param name="asciiCode"></param>
        /// <returns></returns>
        public string AscllToString(int asciiCode)
        {
            if (asciiCode >= 0 && asciiCode <= 255)
            {
                ASCIIEncoding asciiEncoding = new System.Text.ASCIIEncoding();
                byte[] byteArray = new byte[] { (byte)asciiCode };
                string strCharacter = asciiEncoding.GetString(byteArray);
                return (strCharacter);
            }
            else
            {
                throw new Exception("ASCII Code is not valid.");
            }
        }


        public string calculate_crc(string data)
        {
            try
            {
                List<byte> bytedata = new List<byte>();

                string[] datas = data.Split(' ');

                if (datas.Length <= 1)  //说明中间没有分隔符，则需要手动
                {
                    datas = new string[data.Length / 2];

                    for (int i = 0; i < data.Length / 2; i++)
                    {
                        datas[i] = data.Substring(i * 2, 2);
                    }
                }

                foreach (string str in datas)
                {
                    bytedata.Add(byte.Parse(str, System.Globalization.NumberStyles.AllowHexSpecifier));
                }
                byte[] crcbuf = bytedata.ToArray();

                //计算并填写CRC校验码
                int crc = 0xffff;
                int len = crcbuf.Length;
                for (int n = 0; n < len; n++)
                {
                    byte i;
                    crc = crc ^ crcbuf[n];
                    for (i = 0; i < 8; i++)
                    {
                        int TT;
                        TT = crc & 1;
                        crc = crc >> 1;
                        crc = crc & 0x7fff;
                        if (TT == 1)
                        {
                            crc = crc ^ 0xa001;
                        }
                        crc = crc & 0xffff;
                    }

                }
                string[] redata = new string[2];
                redata[1] = Convert.ToString((byte)((crc >> 8) & 0xff), 16);
                redata[0] = Convert.ToString((byte)((crc & 0xff)), 16);

                return redata[0] + " " + redata[1];
            }
            catch (Exception)
            {

                return "";
            }

        }

        /// <summary>
        /// display_bit:显示位数，如果位数不够，则补0
        /// </summary>
        /// <param name="dec"></param>
        /// <param name="display_bit"></param>
        /// <returns></returns>
        public string dec_to_hex(int dec, int display_bit)
        {
            try
            {
                string s_hex = Convert.ToString(dec, 16).PadLeft(display_bit, '0').ToUpper();

                return s_hex.ToString();
            }
            catch (System.Exception ex)
            {
                return "";
            }

        }

        //字符串转二进制
        public string StringToBinary(string str)
        {
            byte[] b_byte = strToToHexByte(str);

            string ss = Convert.ToString(b_byte[0], 2).PadLeft(8, '0');

            return ss;
        }

        //LIST 对象的深度拷贝
        public T Clone<T>(T RealObject)
        {
            using (Stream objectStream = new MemoryStream())
            {
                //利用 System.Runtime.Serialization序列化与反序列化完成引用对象的复制
                IFormatter formatter = new BinaryFormatter();
                formatter.Serialize(objectStream, RealObject);
                objectStream.Seek(0, SeekOrigin.Begin);
                return (T)formatter.Deserialize(objectStream);
            }
        }

        public double AngleToRad(double Angle)
        {
            return Angle * Math.PI / 180;
        }
        public double RadToAngle(double Rad)
        {
            return Rad * 180 / Math.PI;
        }

        public short ushort_to_short(ushort intput_data)
        {
            short out_data = 0;
            if (intput_data > 32768) out_data = (short)(intput_data - (ushort)65535 - 1);
            else out_data = (short)intput_data;

            return out_data;
        }
        public ushort short_to_ushort(short intput_data)
        {
            ushort out_data = 0;

            if (intput_data < 0) out_data = (ushort)(intput_data + 65536);
            else out_data = (ushort)intput_data;

            return out_data;
        }

        //short 转化为布尔数组
        public bool[] ShortToBoolArray(short num, bool msbFirst = false)
        {
            bool[] bits = new bool[16];

            for (int i = 0; i < 16; i++)
            {
                bits[i] = (num & (1 << i)) != 0;
            }

            if (msbFirst) Array.Reverse(bits);

            return bits;
        }

        //计算旋转中心
        public void calculate_rotato_center(double x1, double y1, double a1, double x2, double y2, double a2, out double center_x, out double center_y)
        {
            center_x = center_y = 0;
            try
            {

                double angle = AngleToRad((a2 - a1));

                double m = Math.Cos(angle) - 1;
                double c = Math.Cos(angle);
                double s = Math.Sin(angle);

                center_y = (x1 * s * m + y1 * c * m - y2 * m - x1 * s * c + y1 * s * s + x2 * s) / (s * s + m * m);
                center_x = (x1 * s * s + y1 * c * s - y2 * s + x1 * c * m - y1 * s * m - x2 * m) / (s * s + m * m);
            }
            catch (Exception)
            {


            }
        }

        //根据旋转中心 计算新坐标点
        public void calculate_new_points(double x1, double y1, double a1, double center_x, double center_y, out double new_x1, out double new_y1)
        {

            new_x1 = new_y1 = 0;

            try
            {
                double local_angle = AngleToRad(a1);

                new_x1 = (x1 - center_x) * Math.Cos(local_angle) - (y1 - center_y) * Math.Sin(local_angle) + center_x;
                new_y1 = (x1 - center_x) * Math.Sin(local_angle) + (y1 - center_y) * Math.Cos(local_angle) + center_y;

            }
            catch (Exception)
            {


            }
        }

        public string get_time_bmp()
        {
            DateTime ts = DateTime.Now;
            string RunData = ts.ToString("yyyy-MM-dd");
            string RunTime = ts.ToString("HH_mm_ss");

            return RunData + " " + RunTime+".bmp";
        }
    }
}
