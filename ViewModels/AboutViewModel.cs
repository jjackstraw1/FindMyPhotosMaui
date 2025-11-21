using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindMyPhotosMaui.ViewModels
{
    internal class AboutViewModel :BaseViewModel
    {
        public string VersionNumber { get; } = DeviceInfo.VersionString;
        public string AppName { get; } = AppInfo.Name;
        public string Platform { get; } = DeviceInfo.Platform.ToString();
        public string DeviceName { get; } = DeviceInfo.Name;
        public string DeviceType { get; } = DeviceInfo.DeviceType.ToString();

        public AboutViewModel()
        {
            Title = "About";
        }
    }
}
