using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using PacketDotNet;
using SharpPcap;
using SharpPcap.LibPcap;

namespace pisniff;

public partial class Form1 : Form
{
    private ICaptureDevice? _activeDevice;

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        try
        {
            var devices = LibPcapLiveDeviceList.Instance;
            cmbInterfaces.DisplayMember = nameof(ICaptureDevice.Description);
            cmbInterfaces.ValueMember = nameof(ICaptureDevice.Name);
            foreach (var device in devices)
            {
                cmbInterfaces.Items.Add(device);
            }

            if (cmbInterfaces.Items.Count > 0)
            {
                cmbInterfaces.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("Hiç ağ arayüzü bulunamadı. SharpPcap'ın libpcap/WinPcap destekli olduğundan emin olun.",
                    "Arayüz bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            HandleError(ex);
        }
    }

    private void btnStart_Click(object? sender, EventArgs e)
    {
        if (_activeDevice != null)
        {
            return;
        }

        if (cmbInterfaces.SelectedItem is not ICaptureDevice selectedDevice)
        {
            MessageBox.Show("Lütfen bir ağ arayüzü seçin.", "Arayüz seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            WarnIfNotRootOnLinux();

            _activeDevice = selectedDevice;
            selectedDevice.OnPacketArrival += Device_OnPacketArrival;
            selectedDevice.Open(DeviceModes.Promiscuous, readTimeoutMilliseconds: 1000);
            selectedDevice.StartCapture();
            btnStart.Enabled = false;
            btnStop.Enabled = true;
        }
        catch (Exception ex)
        {
            HandleError(ex);
            StopCaptureInternal();
        }
    }

    private void btnStop_Click(object? sender, EventArgs e)
    {
        StopCaptureInternal();
    }

    private void Device_OnPacketArrival(object sender, PacketCapture e)
    {
        try
        {
            var rawCapture = e.GetPacket();
            var parsedPacket = Packet.ParsePacket(rawCapture.LinkLayerType, rawCapture.Data);
            var ipPacket = parsedPacket.Extract<IpPacket>();

            string description;
            if (ipPacket is not null)
            {
                var protocol = ipPacket.Protocol.ToString();
                description = $"{rawCapture.Timeval.Date:HH:mm:ss} {ipPacket.SourceAddress} -> {ipPacket.DestinationAddress} ({protocol})";
            }
            else
            {
                description = $"{rawCapture.Timeval.Date:HH:mm:ss} IP olmayan paket";
            }

            AppendPacket(description);
        }
        catch (Exception ex)
        {
            HandleError(ex);
        }
    }

    private void AppendPacket(string text)
    {
        if (InvokeRequired)
        {
            BeginInvoke(new Action<string>(AppendPacket), text);
            return;
        }

        lstPackets.Items.Insert(0, text);
        const int maxItems = 500;
        if (lstPackets.Items.Count > maxItems)
        {
            lstPackets.Items.RemoveAt(lstPackets.Items.Count - 1);
        }
    }

    private void StopCaptureInternal()
    {
        if (_activeDevice is null)
        {
            return;
        }

        try
        {
            _activeDevice.StopCapture();
            _activeDevice.Close();
            _activeDevice.OnPacketArrival -= Device_OnPacketArrival;
        }
        catch (Exception ex)
        {
            HandleError(ex);
        }
        finally
        {
            _activeDevice = null;
            if (IsHandleCreated)
            {
                BeginInvoke(new Action(() =>
                {
                    btnStart.Enabled = true;
                    btnStop.Enabled = false;
                }));
            }
        }
    }

    private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
    {
        StopCaptureInternal();
    }

    private void HandleError(Exception ex)
    {
        Debug.WriteLine(ex);
        try
        {
            if (IsHandleCreated)
            {
                BeginInvoke(new Action(() =>
                {
                    MessageBox.Show(this, ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }));
            }
        }
        catch
        {
            // ignored
        }
    }

    private void WarnIfNotRootOnLinux()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            return;
        }

        try
        {
            if (!IsRunningAsRoot())
            {
                MessageBox.Show(this,
                    "Raspberry Pi üzerinde paket yakalamak için root yetkileri gerekebilir.\n" +
                    "Yakalamada sorun yaşarsanız uygulamayı sudo ile çalıştırın veya README'deki setcap komutunu uygulayın.",
                    "Yetki uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            HandleError(ex);
        }
    }

    private static bool IsRunningAsRoot()
    {
        try
        {
            return GetEuid() == 0;
        }
        catch
        {
            return false;
        }
    }

    [DllImport("libc")]
    private static extern uint geteuid();

    private static uint GetEuid()
    {
        return RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? 0U : geteuid();
    }
}
