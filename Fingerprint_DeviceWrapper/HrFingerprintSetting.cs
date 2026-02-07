using System;
using System.Collections.Generic;

namespace Fingerprint_DeviceWrapper
{
    /// <summary>
    /// كلاس مسؤول عن التعامل مع جهاز البصمة عبر الـ SDK
    /// </summary>
    public class HrFingerprintSetting
    {
        // مثال: سحب البصمة (Template)
        public string CaptureAndGetTemplateAsString(string ip, int port)
        {
            try
            {
                // هنا الاتصال بالجهاز باستخدام SDK (مثلاً zkemkeeper.dll لو الجهاز ZKTeco)
                // Connect(ip, port) → CaptureTemplate()
                string template = "some_template_from_device"; // Placeholder مؤقت
                return template;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        // مثال: سحب الـ Logs (البصمات الخام)
        public List<FingerprintLogDTO> GetLogs(string ip, int port)
        {
            var logs = new List<FingerprintLogDTO>();

            try
            {
                // هنا الكود اللي يتعامل مع SDK الجهاز ويجيب السجلات
                // مثال توضيحي:
                // logs.Add(new FingerprintLogDTO { EmpId = 123, LogTime = DateTime.Now, DeviceIp = ip });

                return logs;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return logs;
            }
        }
    }

    /// <summary>
    /// DTO للسجلات الخام (ممكن تنقله لمشروع Contracts لو عايز)
    /// </summary>
    public class FingerprintLogDTO
    {
        public int EmpId { get; set; }
        public DateTime LogTime { get; set; }
        public string DeviceIp { get; set; }
    }
}
