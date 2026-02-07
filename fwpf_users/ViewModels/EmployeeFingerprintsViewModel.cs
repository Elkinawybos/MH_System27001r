using fwpf_users;
using MH1_HotelCore.Data;
using MH1_HotelCore.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

public class EmployeeFingerprintsViewModel
{
    // ✅ استخدم النسخة الجاهزة من App
    private DatabaseContext Db => App.DbContext;

    // ✅ الموظفين
    public ObservableCollection<HrEmp> Employees { get; set; } = new();

    private HrEmp? _selectedEmployee;
    public HrEmp? SelectedEmployee
    {
        get => _selectedEmployee;
        set
        {
            _selectedEmployee = value;
            _ = LoadFingerprintsAsync();
        }
    }

    // ✅ الأجهزة
    public ObservableCollection<HrFingerprintSetting> Devices { get; set; } = new();

    public HrFingerprintSetting? SelectedDevice { get; set; }

    // ✅ بصمات الموظف
    public ObservableCollection<HrFingerprintUser> Fingerprints { get; set; } = new();

    public EmployeeFingerprintsViewModel()
    {
        LoadEmployees();
        LoadDevices();
    }

    private void LoadEmployees()
    {
        Employees.Clear();
        foreach (var emp in Db.HrEmps.AsNoTracking().OrderBy(x => x.FullName))
            Employees.Add(emp);
    }

    public void FilterEmployees(string text)
    {
        Employees.Clear();

        var query = Db.HrEmps.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(text))
            query = query.Where(x => x.FullName.Contains(text) || x.EmpCode.Contains(text));

        foreach (var emp in query.OrderBy(x => x.FullName))
            Employees.Add(emp);
    }

    // ✅ تحميل الأجهزة
    private void LoadDevices()
    {
        Devices.Clear();
        foreach (var d in Db.HrFingerprintSettings.AsNoTracking())
            Devices.Add(d);
    }

    // ✅ تحميل بصمات الموظف
    private async Task LoadFingerprintsAsync()
    {
        Fingerprints.Clear();

        if (SelectedEmployee == null)
            return;

        var list = await Db.HrFingerprintUsers
            .Where(x => x.EmpId == SelectedEmployee.EmpId)
            .AsNoTracking()
            .ToListAsync();

        foreach (var f in list)
            Fingerprints.Add(f);
    }

    // ✅ إضافة بصمة جديدة
    public async Task AddFingerprintAsync()
    {
        if (SelectedEmployee == null)
            return;

        var template = "FAKE_TEMPLATE_DATA";

        var fp = new HrFingerprintUser
        {
            EmpId = SelectedEmployee.EmpId,
            FingerId = new Random().Next(1, 10),
            TemplateData = System.Text.Encoding.UTF8.GetBytes(template),
            CreatedAt = DateTime.Now,
            IsActive = true
        };

        Db.HrFingerprintUsers.Add(fp);
        await Db.SaveChangesAsync();

        await LoadFingerprintsAsync();
    }

    // ✅ حذف أول بصمة
    public async Task DeleteFingerprintAsync()
    {
        if (SelectedEmployee == null || Fingerprints.Count == 0)
            return;

        var fp = Fingerprints.First();

        Db.HrFingerprintUsers.Remove(fp);
        await Db.SaveChangesAsync();

        await LoadFingerprintsAsync();
    }

    // ✅ استبدال أول بصمة
    public async Task ReplaceFingerprintAsync()
    {
        if (SelectedEmployee == null || Fingerprints.Count == 0)
            return;

        var fp = Fingerprints.First();

        fp.TemplateData = System.Text.Encoding.UTF8.GetBytes("NEW_FAKE_TEMPLATE");
        fp.UpdatedAt = DateTime.Now;

        Db.HrFingerprintUsers.Update(fp);
        await Db.SaveChangesAsync();

        await LoadFingerprintsAsync();
    }
}
