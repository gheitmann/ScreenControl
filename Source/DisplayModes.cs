using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace ScreenControl
{
    internal sealed class DisplayMode
    {
        internal int Width { get; set; }
        internal int Height { get; set; }
        internal int RefreshRate { get; set; }
        internal int BitsPerPixel { get; set; }
        internal DEVMODE DeviceMode { get; set; }

        internal string Label
        {
            get { return Width + " x " + Height + "  @ " + RefreshRate + " Hz  (" + BitsPerPixel + " bit)"; }
        }

        internal string Key
        {
            get { return Width + "x" + Height + "@" + RefreshRate + "x" + BitsPerPixel; }
        }
    }

    internal static class DisplayModes
    {
        private const int EnumCurrentSettings = -1;
        private const int DmBitsPerPel = 0x00040000;
        private const int DmPelsWidth = 0x00080000;
        private const int DmPelsHeight = 0x00100000;
        private const int DmDisplayFrequency = 0x00400000;

        [DllImport("user32.dll", CharSet = CharSet.Ansi)]
        private static extern bool EnumDisplaySettings(string deviceName, int modeNum, ref DEVMODE devMode);

        [DllImport("user32.dll", CharSet = CharSet.Ansi)]
        private static extern int ChangeDisplaySettings(ref DEVMODE devMode, int flags);

        [DllImport("user32.dll", CharSet = CharSet.Ansi)]
        private static extern int ChangeDisplaySettings(IntPtr devMode, int flags);

        internal static List<DisplayMode> Enumerate()
        {
            List<DisplayMode> modes = new List<DisplayMode>();
            HashSet<string> seen = new HashSet<string>();
            DEVMODE deviceMode = new DEVMODE();
            deviceMode.dmSize = (short)Marshal.SizeOf(typeof(DEVMODE));

            for (int index = 0; EnumDisplaySettings(null, index, ref deviceMode); index++)
            {
                DisplayMode mode = new DisplayMode();
                mode.Width = deviceMode.dmPelsWidth;
                mode.Height = deviceMode.dmPelsHeight;
                mode.RefreshRate = deviceMode.dmDisplayFrequency;
                mode.BitsPerPixel = deviceMode.dmBitsPerPel;
                mode.DeviceMode = deviceMode;
                if (mode.Width <= 0 || mode.Height <= 0 || mode.RefreshRate <= 1)
                {
                    continue;
                }
                if (seen.Add(mode.Key))
                {
                    modes.Add(mode);
                }
            }

            modes.Sort(delegate(DisplayMode left, DisplayMode right)
            {
                int result = right.Width.CompareTo(left.Width);
                if (result == 0)
                {
                    result = right.Height.CompareTo(left.Height);
                }
                if (result == 0)
                {
                    result = right.RefreshRate.CompareTo(left.RefreshRate);
                }
                return result;
            });
            return modes;
        }

        internal static DisplayMode Current()
        {
            DEVMODE deviceMode = new DEVMODE();
            deviceMode.dmSize = (short)Marshal.SizeOf(typeof(DEVMODE));
            if (!EnumDisplaySettings(null, EnumCurrentSettings, ref deviceMode))
            {
                return null;
            }
            DisplayMode mode = new DisplayMode();
            mode.Width = deviceMode.dmPelsWidth;
            mode.Height = deviceMode.dmPelsHeight;
            mode.RefreshRate = deviceMode.dmDisplayFrequency;
            mode.BitsPerPixel = deviceMode.dmBitsPerPel;
            mode.DeviceMode = deviceMode;
            return mode;
        }

        internal static bool Apply(DisplayMode mode)
        {
            DEVMODE deviceMode = mode.DeviceMode;
            deviceMode.dmSize = (short)Marshal.SizeOf(typeof(DEVMODE));
            deviceMode.dmFields = DmPelsWidth | DmPelsHeight | DmDisplayFrequency | DmBitsPerPel;
            return ChangeDisplaySettings(ref deviceMode, 0) == 0;
        }

        internal static bool RestoreDefault()
        {
            return ChangeDisplaySettings(IntPtr.Zero, 0) == 0;
        }
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
    internal struct DEVMODE
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string dmDeviceName;
        public short dmSpecVersion;
        public short dmDriverVersion;
        public short dmSize;
        public short dmDriverExtra;
        public int dmFields;
        public int dmPositionX;
        public int dmPositionY;
        public int dmDisplayOrientation;
        public int dmDisplayFixedOutput;
        public short dmColor;
        public short dmDuplex;
        public short dmYResolution;
        public short dmTTOption;
        public short dmCollate;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string dmFormName;
        public short dmLogPixels;
        public int dmBitsPerPel;
        public int dmPelsWidth;
        public int dmPelsHeight;
        public int dmDisplayFlags;
        public int dmDisplayFrequency;
        public int dmICMMethod;
        public int dmICMIntent;
        public int dmMediaType;
        public int dmDitherType;
        public int dmReserved1;
        public int dmReserved2;
        public int dmPanningWidth;
        public int dmPanningHeight;
    }
}
