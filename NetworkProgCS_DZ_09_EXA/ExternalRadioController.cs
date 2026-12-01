using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace NetworkProgCS_DZ_09_EXA
{
    internal class ExternalRadioController : IDisposable
    {
        private const int WmInput = 0x00FF;
        private const int WmInputDeviceChange = 0x00FE;
        private const uint RidInput = 0x10000003;
        private const uint RidiDeviceName = 0x20000007;
        private const uint KeyboardType = 1;
        private const uint InputSink = 0x00000100;
        private const uint DeviceNotify = 0x00002000;
        private const uint Remove = 0x00000001;
        private readonly IntPtr window;
        private static readonly string settingsFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "App_511_Radio", "controller.json");
        private int buttons;
        private int combination;
        private string selectedDevice = string.Empty;
        private IntPtr selectedHandle;

        public event Action<int>? CombinationDetected;
        public event Action? Changed;
        public int Buttons => buttons;
        public int ActiveCombination => combination;
        public int LastCombination { get; private set; }
        public string SelectedDevice => selectedDevice;

        public ExternalRadioController(IntPtr windowHandle)
        {
            window = windowHandle;
            selectedDevice = LoadSelectedDevice();
            RawInputDevice device = new RawInputDevice 
            { 
                UsagePage = 1, Usage = 6, Flags = InputSink | DeviceNotify, Target = window 
            };
            if (!RegisterRawInputDevices(new[] { device }, 1, (uint)Marshal.SizeOf<RawInputDevice>()))
                throw new Win32Exception(Marshal.GetLastWin32Error());
        }

        public void SelectDevice(string name)
        {
            selectedDevice = name;
            SaveSelectedDevice();
            selectedHandle = IntPtr.Zero;
            Reset();
        }

        private static string LoadSelectedDevice()
        {
            try
            {
                if (!File.Exists(settingsFile))
                    return string.Empty;
                return JsonSerializer.Deserialize<string>(File.ReadAllText(settingsFile)) ?? string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load controller selection: " + ex.Message);
                return string.Empty;
            }
        }

        private void SaveSelectedDevice()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(settingsFile)!);
                File.WriteAllText(settingsFile + ".tmp", JsonSerializer.Serialize(selectedDevice));
                File.Move(settingsFile + ".tmp", settingsFile, true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save controller selection: " + ex.Message);
            }
        }

        public List<string> GetDevices()
        {
            uint count = 0;
            uint size = (uint)Marshal.SizeOf<RawInputDeviceList>();
            if (GetRawInputDeviceList(null, ref count, size) == uint.MaxValue || count == 0)
                return new List<string>();
            RawInputDeviceList[] devices = new RawInputDeviceList[count];
            if (GetRawInputDeviceList(devices, ref count, size) == uint.MaxValue)
                return new List<string>();
            return devices.Take((int)count).Where(device => device.Type == KeyboardType)
                .Select(device => GetDeviceName(device.Device)).Where(name => name.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }

        public void ProcessMessage(ref Message message)
        {
            if (message.Msg == WmInputDeviceChange)
            {
                if (message.WParam.ToInt64() == 2 && selectedHandle != IntPtr.Zero && message.LParam == selectedHandle)
                    Reset();
                else if (selectedDevice.Length > 0 && !GetDevices().Contains(selectedDevice, StringComparer.OrdinalIgnoreCase))
                    Reset();
                Changed?.Invoke();
                return;
            }
            if (message.Msg != WmInput || selectedDevice.Length == 0)
                return;
            uint size = 0;
            uint headerSize = (uint)Marshal.SizeOf<RawInputHeader>();
            if (GetRawInputData(message.LParam, RidInput, IntPtr.Zero, ref size, headerSize) != 0 || size < headerSize + (uint)Marshal.SizeOf<RawKeyboard>())
                return;
            IntPtr buffer = Marshal.AllocHGlobal((int)size);
            try
            {
                if (GetRawInputData(message.LParam, RidInput, buffer, ref size, headerSize) != size)
                    return;
                RawInputHeader header = Marshal.PtrToStructure<RawInputHeader>(buffer);
                if (header.Type != KeyboardType || !string.Equals(GetDeviceName(header.Device), selectedDevice, StringComparison.OrdinalIgnoreCase))
                    return;
                selectedHandle = header.Device;
                RawKeyboard keyboard = Marshal.PtrToStructure<RawKeyboard>(IntPtr.Add(buffer, (int)headerSize));
                int button = keyboard.VKey switch { 0x11 or 0xA2 or 0xA3 => 1, 0x4D => 2, 0x4E => 4, 0x50 => 8, _ => 0 };
                if (button == 0)
                    return;
                UpdateButton(button, (keyboard.Flags & 1) == 0);
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }

        internal void UpdateButton(int button, bool pressed)
        {
            if (pressed)
            {
                if ((buttons & button) != 0)
                    return;
                buttons |= button;
                combination |= button;
            }
            else
            {
                if ((buttons & button) == 0)
                    return;
                buttons &= ~button;
            }
            if (buttons == 0 && combination != 0)
            {
                int completed = combination;
                combination = 0;
                LastCombination = completed;
                Changed?.Invoke();
                CombinationDetected?.Invoke(completed);
                return;
            }
            Changed?.Invoke();
        }

        private void Reset()
        {
            buttons = 0;
            combination = 0;
            selectedHandle = IntPtr.Zero;
            Changed?.Invoke();
        }

        private static string GetDeviceName(IntPtr device)
        {
            uint size = 0;
            if (GetRawInputDeviceInfo(device, RidiDeviceName, IntPtr.Zero, ref size) == uint.MaxValue || size == 0)
                return string.Empty;
            IntPtr buffer = Marshal.AllocHGlobal(checked((int)size * 2));
            try
            {
                return GetRawInputDeviceInfo(device, RidiDeviceName, buffer, ref size) == uint.MaxValue
                    ? string.Empty : Marshal.PtrToStringUni(buffer) ?? string.Empty;
            }
            finally { Marshal.FreeHGlobal(buffer); }
        }

        public void Dispose()
        {
            Reset();
            RawInputDevice device = new RawInputDevice { UsagePage = 1, Usage = 6, Flags = Remove, Target = IntPtr.Zero };
            RegisterRawInputDevices(new[] { device }, 1, (uint)Marshal.SizeOf<RawInputDevice>());
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RawInputDevice { public ushort UsagePage; public ushort Usage; public uint Flags; public IntPtr Target; }
        [StructLayout(LayoutKind.Sequential)]
        private struct RawInputDeviceList { public IntPtr Device; public uint Type; }
        [StructLayout(LayoutKind.Sequential)]
        private struct RawInputHeader { public uint Type; public uint Size; public IntPtr Device; public IntPtr WParam; }
        [StructLayout(LayoutKind.Sequential)]
        private struct RawKeyboard { public ushort MakeCode; public ushort Flags; public ushort Reserved; public ushort VKey; public uint Message; public uint ExtraInformation; }
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterRawInputDevices(RawInputDevice[] devices, uint count, uint size);
        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint GetRawInputDeviceList([Out] RawInputDeviceList[]? devices, ref uint count, uint size);
        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "GetRawInputDeviceInfoW")]
        private static extern uint GetRawInputDeviceInfo(IntPtr device, uint command, IntPtr data, ref uint size);
        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint GetRawInputData(IntPtr input, uint command, IntPtr data, ref uint size, uint headerSize);
    }
}
