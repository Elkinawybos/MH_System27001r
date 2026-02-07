using System;
using System.Linq;
using MH1_HotelCore.Data;
using MH1_HotelCore.Models;

namespace MH1_HotelCore.Services
{
    /// <summary>
    /// خدمة إدارة الأدوار داخل النظام.
    /// </summary>
    public class RoleService
    {
        private readonly DatabaseContext _context;

        public RoleService(DatabaseContext context)
        {
            _context = context;
        }

        /// الحصول على دور بالـ ID
        public SysRol? GetRoleById(int id)
        {
            return _context.SysRols.FirstOrDefault(r => r.RoleId == id);
        }

        /// الحصول على دور بالاسم
        public SysRol? GetRoleByName(string roleName)
        {
            return _context.SysRols.FirstOrDefault(r => r.RoleName == roleName);
        }

        /// إضافة دور جديد
        public void AddRole(string roleName, bool canAccessHr, bool canAccessFinance, bool canModifySettings)
        {
            var role = new SysRol
            {
                RoleName = roleName,
                CanAccessHr = canAccessHr,
                CanAccessFinance = canAccessFinance,
                CanModifySettings = canModifySettings,
                CreatedAt = DateTime.Now
            };

            _context.SysRols.Add(role);
            _context.SaveChanges();
        }

        /// تعديل دور موجود
        public void UpdateRole(SysRol role)
        {
            _context.SysRols.Update(role);
            _context.SaveChanges();
        }

        /// حذف دور
        public void DeleteRole(int id)
        {
            var role = _context.SysRols.FirstOrDefault(r => r.RoleId == id);
            if (role != null)
            {
                _context.SysRols.Remove(role);
                _context.SaveChanges();
            }
        }

        /// الحصول على كل الأدوار
        public IQueryable<SysRol> GetAllRoles()
        {
            return _context.SysRols.AsQueryable();
        }
    }
}
