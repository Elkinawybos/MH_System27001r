using MH1_HotelCore.Data;
using MH1_HotelCore.Models;
using Microsoft.EntityFrameworkCore;

namespace MH1_HotelCore.Services
{
    public class DeviceService
    {
        private readonly DatabaseContext _dbContext;

        public DeviceService(DatabaseContext dbContext)
        {
            _dbContext = dbContext;
        }

        // ✅ جلب كل الأجهزة
        public async Task<List<HrFingerprintSetting>> GetDevicesAsync()
        {
            return await _dbContext.HrFingerprintSettings
                                   .AsNoTracking()
                                   .ToListAsync();
        }

        // ✅ تحديث جهاز معين
        public async Task UpdateDeviceAsync(HrFingerprintSetting device)
        {
            _dbContext.HrFingerprintSettings.Update(device);
            await _dbContext.SaveChangesAsync();
        }

        // ✅ جلب كل المستخدمين المرتبطين بالبصمة
        public async Task<List<HrFingerprintUser>> GetFingerprintUsersAsync()
        {
            return await _dbContext.HrFingerprintUsers
                                   .AsNoTracking()
                                   .ToListAsync();
        }

        // ✅ جلب كل اللوجات الخاصة بالبصمة
        public async Task<List<HrFingerprintLog>> GetFingerprintLogsAsync()
        {
            return await _dbContext.HrFingerprintLogs
                                   .AsNoTracking()
                                   .ToListAsync();
        }
    }
}
