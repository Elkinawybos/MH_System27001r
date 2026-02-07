using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using MH1_HotelCore.Models;

namespace fwpf_users.View
{
    public partial class FingerprintDevicesControl : UserControl
    {
        private HrFingerprintSetting? editingDevice;

        public FingerprintDevicesControl()
        {
            InitializeComponent();
            LoadDevices();
            AddMode();
        }

        // ✅ تحميل الأجهزة من قاعدة البيانات
        private void LoadDevices()
        {
            try
            {
                var db = App.DbContext;

                var list = db.HrFingerprintSettings
                             .OrderBy(d => d.SettingId)
                             .ToList();

                DevicesGrid.ItemsSource = list;
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحميل الأجهزة:\n" + ex.Message);
            }
        }

        // ✅ وضع الإضافة
        private void AddMode()
        {
            editingDevice = null;

            FormTitle.Text = "إضافة جهاز بصمة جديد";
            TxtIP.Text = "";
            TxtPort.Text = "";
            TxtLocation.Text = "";
        }

        // ✅ وضع التعديل
        private void EditMode(HrFingerprintSetting device)
        {
            editingDevice = device;

            FormTitle.Text = "تعديل جهاز بصمة";

            TxtIP.Text = device.DeviceIp;
            TxtPort.Text = device.DevicePort.ToString();
            TxtLocation.Text = device.DeviceName;
        }

        private void AddMode_Click(object sender, RoutedEventArgs e)
        {
            AddMode();
        }

        private void EditMode_Click(object sender, RoutedEventArgs e)
        {
            if (DevicesGrid.SelectedItem is HrFingerprintSetting device)
            {
                EditMode(device);
            }
            else
            {
                MessageBox.Show("من فضلك اختر جهازًا للتعديل");
            }
        }

        private void DeleteDevice_Click(object sender, RoutedEventArgs e)
        {
            if (DevicesGrid.SelectedItem is not HrFingerprintSetting device)
            {
                MessageBox.Show("من فضلك اختر جهازًا للحذف");
                return;
            }

            if (MessageBox.Show("هل تريد حذف هذا الجهاز؟", "تأكيد", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            try
            {
                var db = App.DbContext;

                db.HrFingerprintSettings.Remove(device);
                db.SaveChanges();

                LoadDevices();
                AddMode();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء الحذف:\n" + ex.Message);
            }
        }

        private void SaveDevice_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var db = App.DbContext;

                if (editingDevice == null)
                {
                    var newDevice = new HrFingerprintSetting
                    {
                        DeviceIp = TxtIP.Text,
                        DevicePort = int.Parse(TxtPort.Text),
                        DeviceName = TxtLocation.Text,
                        LastUpdated = DateTime.Now
                    };

                    db.HrFingerprintSettings.Add(newDevice);
                }
                else
                {
                    var device = db.HrFingerprintSettings
                                   .FirstOrDefault(d => d.SettingId == editingDevice.SettingId);

                    if (device != null)
                    {
                        device.DeviceIp = TxtIP.Text;
                        device.DevicePort = int.Parse(TxtPort.Text);
                        device.DeviceName = TxtLocation.Text;
                        device.LastUpdated = DateTime.Now;
                    }
                }

                db.SaveChanges();
                LoadDevices();
                AddMode();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء الحفظ:\n" + ex.Message);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            AddMode();
        }

        private void TestConnection_Click(object sender, RoutedEventArgs e)
        {
            if (DevicesGrid.SelectedItem is not HrFingerprintSetting device)
            {
                MessageBox.Show("من فضلك اختر جهازًا لاختبار الاتصال");
                return;
            }

            MessageBox.Show(
                $"اختبار الاتصال بالجهاز:\n" +
                $"IP: {device.DeviceIp}\n" +
                $"Port: {device.DevicePort}\n" +
                $"Name: {device.DeviceName}"
            );
        }
    }
}
