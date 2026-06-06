using System;

namespace Lighting.Models
{
    /// <summary>
    /// Данные, передаваемые подписчикам при поломке прибора.
    /// </summary>
    public class DeviceEventArgs : EventArgs
    {
        public DeviceEventArgs(string deviceName, string message)
        {
            DeviceName = deviceName;
            Message = message;
            Timestamp = DateTime.Now;
        }

        public string DeviceName { get; }

        public string Message { get; }

        public DateTime Timestamp { get; }
    }
}
