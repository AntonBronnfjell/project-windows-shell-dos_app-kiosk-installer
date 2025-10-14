using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO.Ports;

namespace MTDScaleMachines
{
    class PortReaderWorker
    {
        public static List<string> _inputDataList = new List<string>();

        public PortReaderWorker()
        {
            _inputDataList = new List<string>();
        }

        public static ApplicationServiceResponse<string> ClosePort(SerialPort port)
        {
            if (port.IsOpen)
            {
                port.Close();
            }
            return new ApplicationServiceResponse<string>(ApplicationServiceResult.Success, "success");
        }

        public static ApplicationServiceResponse<string> ReadPort(SerialPort port)
        {
            try
            {
                _inputDataList = new List<string>();
                string stringData = "0";
                port.Open();
                for (int x = 0; x <= 12; x++)
                {
                    stringData = port.ReadTo("\n").Replace("?", "").Replace("\r", "").Replace(" ", "");
                    if (stringData != "\r" && PortReaderWorker.ValidateString(stringData) == false && stringData.Replace("\r", "").Length >= 5 && PortReaderWorker.RepeatedCharacters(stringData) == 1)
                    {
                        _inputDataList.Add(stringData);
                    }
                }
                port.DiscardInBuffer();
                port.DiscardOutBuffer();
                port.Close();

                if (_inputDataList.Count > 0)
                {
                    int ultimo = _inputDataList.Count - 1;
                    stringData = _inputDataList[ultimo].ToString();
                }
                else
                {
                    stringData = "0";
                }
                return new ApplicationServiceResponse<string>(ApplicationServiceResult.Success,stringData);
            }
            catch (Exception ex)
            {
               // throw;
                port.Close();
               // System.Windows.Forms.Application.Exit();
                return new ApplicationServiceResponse<string>(ApplicationServiceResult.Exception,ex.Message + " " + ex.InnerException);
                //return String.Empty;
            }
        }

        public static int RepeatedCharacters(string value)
        {
            string[] commaSeparatedValues = value.Split('.');
            int count = commaSeparatedValues.Length - 1;
            return count;
        }

        public static bool ValidateString(string value)
        {
            bool isValid = false;
            foreach (char c in value.Replace(".", "").Replace("\r", "").Replace("?", "").Replace("-", ""))
            {
                if (!Char.IsNumber(c))
                {
                    isValid = true;
                }
            }
            return isValid;
        }
    }
}
