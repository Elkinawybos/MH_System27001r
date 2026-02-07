using System;
using System.Collections.Generic;

namespace MH1_HotelCore.Models;

public partial class Hotel
{
    public int HotelId { get; set; }

    public string HotelName { get; set; } = null!;

    public string? Location { get; set; }

    public string? LogoPath { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<DailyAssignment> DailyAssignments { get; set; } = new List<DailyAssignment>();

    public virtual ICollection<GuestComplaint> GuestComplaints { get; set; } = new List<GuestComplaint>();

    public virtual ICollection<HrAtt> HrAtts { get; set; } = new List<HrAtt>();

    public virtual ICollection<HrSan> HrSans { get; set; } = new List<HrSan>();

    public virtual ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();

    public virtual ICollection<PosTransaction> PosTransactions { get; set; } = new List<PosTransaction>();

    public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();

    public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();

    public virtual ICollection<SysUser> SysUsers { get; set; } = new List<SysUser>();
}
