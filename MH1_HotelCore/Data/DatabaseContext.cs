using System;
using System.Collections.Generic;
using MH1_HotelCore.Models;
using Microsoft.EntityFrameworkCore;

namespace MH1_HotelCore.Data;

public partial class DatabaseContext : DbContext
{
    public DatabaseContext()
    {
    }

    public DatabaseContext(DbContextOptions<DatabaseContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ActionPlan> ActionPlans { get; set; }

    public virtual DbSet<ActionPlanExecution> ActionPlanExecutions { get; set; }

    public virtual DbSet<AdminEffectiveness> AdminEffectivenesses { get; set; }

    public virtual DbSet<AdminEffectivenessLog> AdminEffectivenessLogs { get; set; }

    public virtual DbSet<ApplicationLog> ApplicationLogs { get; set; }

    public virtual DbSet<Attachment> Attachments { get; set; }

    public virtual DbSet<CafeteriaItem> CafeteriaItems { get; set; }

    public virtual DbSet<CapaLog> CapaLogs { get; set; }

    public virtual DbSet<ComplaintWorkflowLog> ComplaintWorkflowLogs { get; set; }

    public virtual DbSet<CustomReportLayout> CustomReportLayouts { get; set; }

    public virtual DbSet<DailyAssignment> DailyAssignments { get; set; }

    public virtual DbSet<DailySalesSummary> DailySalesSummaries { get; set; }

    public virtual DbSet<DailySummary> DailySummaries { get; set; }

    public virtual DbSet<DataSyncQueue> DataSyncQueues { get; set; }

    public virtual DbSet<DecisionSymbolicLog> DecisionSymbolicLogs { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<DepartmentsBackupDeptType> DepartmentsBackupDeptTypes { get; set; }

    public virtual DbSet<EquipmentFaultReport> EquipmentFaultReports { get; set; }

    public virtual DbSet<EquipmentMaster> EquipmentMasters { get; set; }

    public virtual DbSet<EquipmentQualityReview> EquipmentQualityReviews { get; set; }

    public virtual DbSet<FinDeductionOrder> FinDeductionOrders { get; set; }

    public virtual DbSet<FinUserAccount> FinUserAccounts { get; set; }

    public virtual DbSet<Guest> Guests { get; set; }

    public virtual DbSet<GuestComplaint> GuestComplaints { get; set; }

    public virtual DbSet<GuestFeedback> GuestFeedbacks { get; set; }

    public virtual DbSet<GuestsMeal> GuestsMeals { get; set; }

    public virtual DbSet<Hotel> Hotels { get; set; }

    public virtual DbSet<HotelService> HotelServices { get; set; }

    public virtual DbSet<HousekeepingAssignment> HousekeepingAssignments { get; set; }

    public virtual DbSet<HrAccommodationLogsArchived> HrAccommodationLogsArchiveds { get; set; }

    public virtual DbSet<HrAccommodationLogsBackupArchived> HrAccommodationLogsBackupArchiveds { get; set; }

    public virtual DbSet<HrAccommodationPlace> HrAccommodationPlaces { get; set; }

    public virtual DbSet<HrAtt> HrAtts { get; set; }

    public virtual DbSet<HrAutoLeaveCredit> HrAutoLeaveCredits { get; set; }

    public virtual DbSet<HrDailyAttendanceGap> HrDailyAttendanceGaps { get; set; }

    public virtual DbSet<HrEmp> HrEmps { get; set; }

    public virtual DbSet<HrEmployeeInsuranceView> HrEmployeeInsuranceViews { get; set; }

    public virtual DbSet<HrEmployeeOverview> HrEmployeeOverviews { get; set; }

    public virtual DbSet<HrEmployeeStatusToday> HrEmployeeStatusTodays { get; set; }

    public virtual DbSet<HrEval> HrEvals { get; set; }

    public virtual DbSet<HrEvalBackup> HrEvalBackups { get; set; }

    public virtual DbSet<HrExecutionPlan> HrExecutionPlans { get; set; }

    public virtual DbSet<HrFingerprintBinding> HrFingerprintBindings { get; set; }

    public virtual DbSet<HrFingerprintLog> HrFingerprintLogs { get; set; }

    public virtual DbSet<HrFingerprintLogsBackup> HrFingerprintLogsBackups { get; set; }

    public virtual DbSet<HrFingerprintSetting> HrFingerprintSettings { get; set; }

    public virtual DbSet<HrFingerprintUser> HrFingerprintUsers { get; set; }

    public virtual DbSet<HrLatestLogPerEmp> HrLatestLogPerEmps { get; set; }

    public virtual DbSet<HrLeave> HrLeaves { get; set; }

    public virtual DbSet<HrLeaveBackup> HrLeaveBackups { get; set; }

    public virtual DbSet<HrLeaveType> HrLeaveTypes { get; set; }

    public virtual DbSet<HrOrd> HrOrds { get; set; }

    public virtual DbSet<HrOrdBackup> HrOrdBackups { get; set; }

    public virtual DbSet<HrPayroll> HrPayrolls { get; set; }

    public virtual DbSet<HrPayrollBackup> HrPayrollBackups { get; set; }

    public virtual DbSet<HrSan> HrSans { get; set; }

    public virtual DbSet<HrSanBackup> HrSanBackups { get; set; }

    public virtual DbSet<HrShiftCycle> HrShiftCycles { get; set; }

    public virtual DbSet<HrShiftType> HrShiftTypes { get; set; }

    public virtual DbSet<HrSimpleView> HrSimpleViews { get; set; }

    public virtual DbSet<HrWorkDaySummary> HrWorkDaySummaries { get; set; }

    public virtual DbSet<HrWorkPolicy> HrWorkPolicies { get; set; }

    public virtual DbSet<InternalAudit> InternalAudits { get; set; }

    public virtual DbSet<InventoryAudit> InventoryAudits { get; set; }

    public virtual DbSet<MaintenanceHistory> MaintenanceHistories { get; set; }

    public virtual DbSet<MaintenancePlan> MaintenancePlans { get; set; }

    public virtual DbSet<MaintenanceRequest> MaintenanceRequests { get; set; }

    public virtual DbSet<ManagementReview> ManagementReviews { get; set; }

    public virtual DbSet<MonthlyClosing> MonthlyClosings { get; set; }

    public virtual DbSet<OperationKpi> OperationKpis { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<PosSalesView> PosSalesViews { get; set; }

    public virtual DbSet<PosTransaction> PosTransactions { get; set; }

    public virtual DbSet<PosTransactionDetail> PosTransactionDetails { get; set; }

    public virtual DbSet<PurchaseOrder> PurchaseOrders { get; set; }

    public virtual DbSet<QualityKpi> QualityKpis { get; set; }

    public virtual DbSet<RationTable> RationTables { get; set; }

    public virtual DbSet<Recipe> Recipes { get; set; }

    public virtual DbSet<ReportTemplate> ReportTemplates { get; set; }

    public virtual DbSet<RiskRegister> RiskRegisters { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RolePermission> RolePermissions { get; set; }

    public virtual DbSet<Room> Rooms { get; set; }

    public virtual DbSet<RootCauseEvent> RootCauseEvents { get; set; }

    public virtual DbSet<ScriptExecutionLog> ScriptExecutionLogs { get; set; }

    public virtual DbSet<SmartAlert> SmartAlerts { get; set; }

    public virtual DbSet<SmartAlertRule> SmartAlertRules { get; set; }

    public virtual DbSet<Sop> Sops { get; set; }

    public virtual DbSet<StaffAttendance> StaffAttendances { get; set; }

    public virtual DbSet<StoreConsumption> StoreConsumptions { get; set; }

    public virtual DbSet<StoreItem> StoreItems { get; set; }

    public virtual DbSet<StoreTransaction> StoreTransactions { get; set; }

    public virtual DbSet<StoresMaster> StoresMasters { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<SymbolicAuditTrail> SymbolicAuditTrails { get; set; }

    public virtual DbSet<SysFieldMap> SysFieldMaps { get; set; }

    public virtual DbSet<SysRol> SysRols { get; set; }

    public virtual DbSet<SysRolePermission> SysRolePermissions { get; set; }

    public virtual DbSet<SysUser> SysUsers { get; set; }

    public virtual DbSet<SystemDesignNote> SystemDesignNotes { get; set; }

    public virtual DbSet<SystemEventHistory> SystemEventHistories { get; set; }

    public virtual DbSet<TimeSeriesKpi> TimeSeriesKpis { get; set; }

    public virtual DbSet<TimeSeriesKpiLog> TimeSeriesKpiLogs { get; set; }

    public virtual DbSet<TrainingModule> TrainingModules { get; set; }

    public virtual DbSet<TrainingRecord> TrainingRecords { get; set; }

    public virtual DbSet<UnifiedMealAnalysis> UnifiedMealAnalyses { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserActivityLog> UserActivityLogs { get; set; }

    public virtual DbSet<VConfirmedAbsence> VConfirmedAbsences { get; set; }

    public virtual DbSet<VEmployeeDashboard> VEmployeeDashboards { get; set; }

    public virtual DbSet<VFinancialConfirmedAbsence> VFinancialConfirmedAbsences { get; set; }

    public virtual DbSet<VHrAttendanceSummary> VHrAttendanceSummaries { get; set; }

    public virtual DbSet<VShiftSummary> VShiftSummaries { get; set; }

    public virtual DbSet<VWorkPoliciesReport> VWorkPoliciesReports { get; set; }

    public virtual DbSet<WorkflowAction> WorkflowActions { get; set; }

    public virtual DbSet<WorkflowReview> WorkflowReviews { get; set; }
    public object PosTransaction { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Arabic_CI_AS");

        modelBuilder.Entity<ActionPlan>(entity =>
        {
            entity.HasKey(e => e.PlanId).HasName("PK__ActionPl__755C22D7907D0BA8");

            entity.HasIndex(e => new { e.Status, e.DeptId }, "IX_ActionPlans_Status");

            entity.HasIndex(e => e.PlanCode, "UQ__ActionPl__DDC8069BE60C020E").IsUnique();

            entity.Property(e => e.PlanId).HasColumnName("PlanID");
            entity.Property(e => e.ApprovalDate).HasColumnType("datetime");
            entity.Property(e => e.ApprovalPath)
                .HasMaxLength(20)
                .HasDefaultValue("مدير");
            entity.Property(e => e.ApprovedByEmpId).HasColumnName("ApprovedBy_EmpID");
            entity.Property(e => e.ApproverRoleType).HasMaxLength(50);
            entity.Property(e => e.ArchiveDocumentNumber).HasMaxLength(50);
            entity.Property(e => e.CompletionPercent)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DelegatedApproverId).HasColumnName("DelegatedApproverID");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.DocumentRefCode).HasMaxLength(50);
            entity.Property(e => e.FinancialImpact).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.IsApproved).HasDefaultValue(false);
            entity.Property(e => e.PaperReferenceNumber).HasMaxLength(100);
            entity.Property(e => e.PlanCode).HasMaxLength(20);
            entity.Property(e => e.PlanTitle).HasMaxLength(255);
            entity.Property(e => e.RelatedAuditId).HasColumnName("RelatedAuditID");
            entity.Property(e => e.RelatedRecordId).HasColumnName("RelatedRecordID");
            entity.Property(e => e.RelatedRiskId).HasColumnName("RelatedRiskID");
            entity.Property(e => e.RelatedTable).HasMaxLength(50);
            entity.Property(e => e.Responsible).HasMaxLength(100);
            entity.Property(e => e.Sopid).HasColumnName("SOPID");
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.UrgencyLevel).HasMaxLength(20);

            entity.HasOne(d => d.ApprovedByEmp).WithMany(p => p.ActionPlanApprovedByEmps)
                .HasForeignKey(d => d.ApprovedByEmpId)
                .HasConstraintName("FK__ActionPla__Appro__2DB1C7EE");

            entity.HasOne(d => d.DelegatedApprover).WithMany(p => p.ActionPlanDelegatedApprovers)
                .HasForeignKey(d => d.DelegatedApproverId)
                .HasConstraintName("FK_ActionPlans_DelegatedApprover");

            entity.HasOne(d => d.Sop).WithMany(p => p.ActionPlans)
                .HasForeignKey(d => d.Sopid)
                .HasConstraintName("FK_ActionPlans_SOPs");
        });

        modelBuilder.Entity<ActionPlanExecution>(entity =>
        {
            entity.HasKey(e => e.ExecutionId).HasName("PK__ActionPl__473088E5FED4D8BE");

            entity.ToTable("ActionPlanExecution");

            entity.Property(e => e.ExecutionId).HasColumnName("ExecutionID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ExecutedByEmpId).HasColumnName("ExecutedBy_EmpID");
            entity.Property(e => e.ExecutionDate).HasColumnType("datetime");
            entity.Property(e => e.ExecutionStatus)
                .HasMaxLength(50)
                .HasDefaultValue("قيد التنفيذ");
            entity.Property(e => e.PlanId).HasColumnName("PlanID");

            entity.HasOne(d => d.ExecutedByEmp).WithMany(p => p.ActionPlanExecutions)
                .HasForeignKey(d => d.ExecutedByEmpId)
                .HasConstraintName("FK__ActionPla__Execu__61316BF4");

            entity.HasOne(d => d.Plan).WithMany(p => p.ActionPlanExecutions)
                .HasForeignKey(d => d.PlanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ActionPla__PlanI__603D47BB");
        });

        modelBuilder.Entity<AdminEffectiveness>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("AdminEffectiveness");

            entity.Property(e => e.DeptId).HasColumnName("DeptID");
        });

        modelBuilder.Entity<AdminEffectivenessLog>(entity =>
        {
            entity.HasKey(e => e.EffectivenessId).HasName("PK__AdminEff__F5A88A5B6AA8E780");

            entity.ToTable("AdminEffectivenessLog");

            entity.Property(e => e.EffectivenessId).HasColumnName("EffectivenessID");
            entity.Property(e => e.AlertsHandled).HasDefaultValue(0);
            entity.Property(e => e.AuditFindings).HasDefaultValue(0);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DecisionScore)
                .HasDefaultValue(0.00m)
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Notes).HasMaxLength(250);
            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.TasksAssigned).HasDefaultValue(0);
            entity.Property(e => e.TasksCompleted).HasDefaultValue(0);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.Role).WithMany(p => p.AdminEffectivenessLogs)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AdminEffectivenessLog_Role");

            entity.HasOne(d => d.User).WithMany(p => p.AdminEffectivenessLogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AdminEffectivenessLog_User");
        });

        modelBuilder.Entity<ApplicationLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__SystemLo__5E5499A81DFCB7B5");

            entity.Property(e => e.LogId).HasColumnName("LogID");
            entity.Property(e => e.Action).HasMaxLength(255);
            entity.Property(e => e.HotelId).HasColumnName("HotelID");
            entity.Property(e => e.Timestamp)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.ApplicationLogs)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_SystemLogs_FIN_USERS");
        });

        modelBuilder.Entity<Attachment>(entity =>
        {
            entity.HasKey(e => e.AttachmentId).HasName("PK__Attachme__442C64DEA7677810");

            entity.Property(e => e.AttachmentId).HasColumnName("AttachmentID");
            entity.Property(e => e.FilePath).HasMaxLength(255);
            entity.Property(e => e.FileType).HasMaxLength(20);
            entity.Property(e => e.RelatedRecordId).HasColumnName("RelatedRecordID");
            entity.Property(e => e.RelatedTable).HasMaxLength(100);
            entity.Property(e => e.UploadedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.UploadedByUserId).HasColumnName("UploadedByUserID");
        });

        modelBuilder.Entity<CafeteriaItem>(entity =>
        {
            entity.HasKey(e => e.ItemId).HasName("PK__Cafeteri__727E83EB0692B13A");

            entity.HasIndex(e => e.ItemName, "IX_CafeteriaItems_ItemName").IsUnique();

            entity.Property(e => e.ItemId).HasColumnName("ItemID");
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ItemName).HasMaxLength(100);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<CapaLog>(entity =>
        {
            entity.HasKey(e => e.Capaid).HasName("PK__CAPA_Log__D380207E5CCC2153");

            entity.ToTable("CAPA_Log");

            entity.Property(e => e.Capaid).HasColumnName("CAPAID");
            entity.Property(e => e.ClosedAt).HasColumnType("datetime");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.RelatedActionPlanId).HasColumnName("RelatedActionPlanID");
            entity.Property(e => e.RelatedAuditId).HasColumnName("RelatedAuditID");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Open");

            entity.HasOne(d => d.RelatedActionPlan).WithMany(p => p.CapaLogs)
                .HasForeignKey(d => d.RelatedActionPlanId)
                .HasConstraintName("FK_CAPA_ActionPlans");

            entity.HasOne(d => d.RelatedAudit).WithMany(p => p.CapaLogs)
                .HasForeignKey(d => d.RelatedAuditId)
                .HasConstraintName("FK_CAPA_InternalAudits");
        });

        modelBuilder.Entity<ComplaintWorkflowLog>(entity =>
        {
            entity.HasKey(e => e.FlowId).HasName("PK__Complain__1184B35CD066C61B");

            entity.ToTable("ComplaintWorkflowLog");

            entity.Property(e => e.FlowId).HasColumnName("FlowID");
            entity.Property(e => e.ActionTaken).HasMaxLength(255);
            entity.Property(e => e.ComplaintId).HasColumnName("ComplaintID");
            entity.Property(e => e.DecisionOrderId).HasColumnName("DecisionOrderID");
            entity.Property(e => e.FromDeptId).HasColumnName("FromDeptID");
            entity.Property(e => e.Timestamp)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ToDeptId).HasColumnName("ToDeptID");
        });

        modelBuilder.Entity<CustomReportLayout>(entity =>
        {
            entity.HasKey(e => e.LayoutId).HasName("PK__CustomRe__203586F5BC09BBC1");

            entity.ToTable("CustomReportLayout");

            entity.Property(e => e.LayoutId).HasColumnName("LayoutID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedByUserId).HasColumnName("CreatedByUserID");
            entity.Property(e => e.IsDefault).HasDefaultValue(false);
            entity.Property(e => e.ReportName).HasMaxLength(100);
            entity.Property(e => e.SignatureStyle).HasMaxLength(20);
        });

        modelBuilder.Entity<DailyAssignment>(entity =>
        {
            entity.HasKey(e => e.AssignmentId).HasName("PK__DailyAss__32499E577F4C86B8");

            entity.Property(e => e.AssignmentId).HasColumnName("AssignmentID");
            entity.Property(e => e.AssignedToEmpId).HasColumnName("AssignedTo_EmpID");
            entity.Property(e => e.CompletionStatus)
                .HasMaxLength(20)
                .HasDefaultValue("قيد الانتظار");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.HotelId).HasColumnName("HotelID");
            entity.Property(e => e.TaskType).HasMaxLength(100);

            entity.HasOne(d => d.AssignedToEmp).WithMany(p => p.DailyAssignments)
                .HasForeignKey(d => d.AssignedToEmpId)
                .HasConstraintName("FK__DailyAssi__Assig__38B96646");

            entity.HasOne(d => d.Dept).WithMany(p => p.DailyAssignments)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DailyAssi__DeptI__37C5420D");

            entity.HasOne(d => d.Hotel).WithMany(p => p.DailyAssignments)
                .HasForeignKey(d => d.HotelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DailyAssi__Hotel__36D11DD4");
        });

        modelBuilder.Entity<DailySalesSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("DailySalesSummary");

            entity.Property(e => e.PaymentMethod).HasMaxLength(100);
            entity.Property(e => e.ProductName).HasMaxLength(100);
            entity.Property(e => e.TotalRevenue).HasColumnType("decimal(38, 2)");
        });

        modelBuilder.Entity<DailySummary>(entity =>
        {
            entity.HasKey(e => e.AggDate).HasName("PK__Daily_Ag__0071CB2431350C37");

            entity.ToTable("DailySummary");

            entity.Property(e => e.AbsentCount).HasDefaultValue(0);
            entity.Property(e => e.LastUpdated)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LateCount).HasDefaultValue(0);
            entity.Property(e => e.PendingComplaints).HasDefaultValue(0);
            entity.Property(e => e.PresentCount).HasDefaultValue(0);
            entity.Property(e => e.ResolvedComplaints).HasDefaultValue(0);
            entity.Property(e => e.TotalEmployees).HasDefaultValue(0);
            entity.Property(e => e.TotalRevenue)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(15, 2)");
        });

        modelBuilder.Entity<DataSyncQueue>(entity =>
        {
            entity.HasKey(e => e.SyncId).HasName("PK__Data_Syn__7E50DEA631E0AD83");

            entity.ToTable("Data_Sync_Queue");

            entity.Property(e => e.SyncId).HasColumnName("SyncID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.HotelId).HasColumnName("HotelID");
            entity.Property(e => e.Operation).HasMaxLength(20);
            entity.Property(e => e.RecordId).HasColumnName("RecordID");
            entity.Property(e => e.SyncStatus)
                .HasMaxLength(20)
                .HasDefaultValue("معلق");
            entity.Property(e => e.SyncedAt).HasColumnType("datetime");
            entity.Property(e => e.TableName).HasMaxLength(100);
        });

        modelBuilder.Entity<DecisionSymbolicLog>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("DecisionSymbolicLog");

            entity.Property(e => e.ActionType).HasMaxLength(255);
            entity.Property(e => e.DecisionDay).HasMaxLength(30);
            entity.Property(e => e.DecisionMonth).HasMaxLength(30);
            entity.Property(e => e.DecisionYear).HasMaxLength(30);
            entity.Property(e => e.LogId)
                .ValueGeneratedOnAdd()
                .HasColumnName("LogID");
            entity.Property(e => e.UserId).HasColumnName("UserID");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DeptId).HasName("PK__Departme__0148818E3945B6A7");

            entity.HasIndex(e => e.DeptCode, "UQ__Departme__BB9B955046308BAF").IsUnique();

            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeptCode).HasMaxLength(10);
            entity.Property(e => e.DeptName).HasMaxLength(100);
            entity.Property(e => e.DeptType).HasMaxLength(50);
            entity.Property(e => e.HotelId).HasColumnName("HotelID");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ParentDeptId).HasColumnName("ParentDeptID");

            entity.HasOne(d => d.ParentDept).WithMany(p => p.InverseParentDept)
                .HasForeignKey(d => d.ParentDeptId)
                .HasConstraintName("FK_Departments_Parent");
        });

        modelBuilder.Entity<DepartmentsBackupDeptType>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Departments_Backup_DeptType");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.DeptId)
                .ValueGeneratedOnAdd()
                .HasColumnName("DeptID");
            entity.Property(e => e.DeptName).HasMaxLength(100);
            entity.Property(e => e.DeptType).HasMaxLength(50);
            entity.Property(e => e.ParentDeptId).HasColumnName("ParentDeptID");
        });

        modelBuilder.Entity<EquipmentFaultReport>(entity =>
        {
            entity.HasKey(e => e.FaultId).HasName("PK__Equipmen__2C2940D31175F98F");

            entity.Property(e => e.FaultId).HasColumnName("FaultID");
            entity.Property(e => e.ActionTaken).HasMaxLength(255);
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.EquipmentId).HasColumnName("EquipmentID");
            entity.Property(e => e.FaultDescription).HasMaxLength(255);
            entity.Property(e => e.ReportTime).HasColumnType("datetime");
            entity.Property(e => e.ReporterEmpId).HasColumnName("ReporterEmpID");
            entity.Property(e => e.TechnicianName).HasMaxLength(100);

            entity.HasOne(d => d.Dept).WithMany(p => p.EquipmentFaultReports)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EquipmentFaults_Department");

            entity.HasOne(d => d.Equipment).WithMany(p => p.EquipmentFaultReports)
                .HasForeignKey(d => d.EquipmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EquipmentFaultReports_EquipmentMaster");

            entity.HasOne(d => d.ReporterEmp).WithMany(p => p.EquipmentFaultReports)
                .HasForeignKey(d => d.ReporterEmpId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EquipmentFaults_Reporter");
        });

        modelBuilder.Entity<EquipmentMaster>(entity =>
        {
            entity.HasKey(e => e.EquipmentId).HasName("PK__Equipmen__34474599003B2CEE");

            entity.ToTable("EquipmentMaster");

            entity.Property(e => e.EquipmentId).HasColumnName("EquipmentID");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.EquipmentName).HasMaxLength(100);
            entity.Property(e => e.Instruction).HasMaxLength(255);
            entity.Property(e => e.Notes).HasMaxLength(100);

            entity.HasOne(d => d.Dept).WithMany(p => p.EquipmentMasters)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Equipments_Department");
        });

        modelBuilder.Entity<EquipmentQualityReview>(entity =>
        {
            entity.HasKey(e => e.ReviewId).HasName("PK__QualityR__74BC79AE61884041");

            entity.ToTable("EquipmentQualityReview");

            entity.Property(e => e.ReviewId).HasColumnName("ReviewID");
            entity.Property(e => e.EquipmentId).HasColumnName("EquipmentID");
            entity.Property(e => e.Notes).HasMaxLength(255);
            entity.Property(e => e.ReviewerName).HasMaxLength(100);
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(d => d.Equipment).WithMany(p => p.EquipmentQualityReviews)
                .HasForeignKey(d => d.EquipmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EquipmentQualityReview_EquipmentMaster");
        });

        modelBuilder.Entity<FinDeductionOrder>(entity =>
        {
            entity.HasKey(e => e.DeductionId).HasName("PK__FIN_Dedu__E2604C77CB18168F");

            entity.ToTable("FIN_DeductionOrders");

            entity.Property(e => e.DeductionId).HasColumnName("DeductionID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeductionAmount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.DocumentRefCode).HasMaxLength(50);
            entity.Property(e => e.FinanceApprovalDate).HasColumnType("datetime");
            entity.Property(e => e.FinanceReviewerEmpId).HasColumnName("FinanceReviewer_EmpID");
            entity.Property(e => e.SanctionId).HasColumnName("SanctionID");

            entity.HasOne(d => d.FinanceReviewerEmp).WithMany(p => p.FinDeductionOrders)
                .HasForeignKey(d => d.FinanceReviewerEmpId)
                .HasConstraintName("FK__FIN_Deduc__Finan__57A801BA");

            entity.HasOne(d => d.Sanction).WithMany(p => p.FinDeductionOrders)
                .HasForeignKey(d => d.SanctionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__FIN_Deduc__Sanct__56B3DD81");
        });

        modelBuilder.Entity<FinUserAccount>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__FIN_USER__1788CCACBDA2C136");

            entity.ToTable("FIN_USER_ACCOUNTS");

            entity.HasIndex(e => e.Username, "UQ__FIN_USER__536C85E4B3553FC4").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FullName).HasMaxLength(200);
            entity.Property(e => e.HotelId).HasColumnName("HotelID");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LastLogin).HasColumnType("datetime");
            entity.Property(e => e.PasswordHash).HasMaxLength(256);
            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.Username).HasMaxLength(100);

            entity.HasOne(d => d.Role).WithMany(p => p.FinUserAccounts)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FIN_USER_ACCOUNTS_Role");
        });

        modelBuilder.Entity<Guest>(entity =>
        {
            entity.HasKey(e => e.GuestId).HasName("PK__Guests__0C423C3286BAA150");

            entity.Property(e => e.GuestId).HasColumnName("GuestID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.NationalId)
                .HasMaxLength(20)
                .HasColumnName("NationalID");
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
        });

        modelBuilder.Entity<GuestComplaint>(entity =>
        {
            entity.HasKey(e => e.ComplaintId).HasName("PK__GuestCom__740D89AF00D639AA");

            entity.Property(e => e.ComplaintId).HasColumnName("ComplaintID");
            entity.Property(e => e.ActionPlanId).HasColumnName("ActionPlanID");
            entity.Property(e => e.AssignedToDeptId).HasColumnName("AssignedTo_DeptID");
            entity.Property(e => e.ComplaintDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ComplaintType).HasMaxLength(50);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.GuestName).HasMaxLength(100);
            entity.Property(e => e.HotelId).HasColumnName("HotelID");
            entity.Property(e => e.ReportedByEmpId).HasColumnName("ReportedBy_EmpID");
            entity.Property(e => e.ResolutionDate).HasColumnType("datetime");
            entity.Property(e => e.ResolutionStatus)
                .HasMaxLength(20)
                .HasDefaultValue("قيد المتابعة");
            entity.Property(e => e.RoomId).HasColumnName("RoomID");
            entity.Property(e => e.RoomNumber).HasMaxLength(20);

            entity.HasOne(d => d.ActionPlan).WithMany(p => p.GuestComplaints)
                .HasForeignKey(d => d.ActionPlanId)
                .HasConstraintName("FK__GuestComp__Actio__42ACE4D4");

            entity.HasOne(d => d.AssignedToDept).WithMany(p => p.GuestComplaints)
                .HasForeignKey(d => d.AssignedToDeptId)
                .HasConstraintName("FK__GuestComp__Assig__41B8C09B");

            entity.HasOne(d => d.Hotel).WithMany(p => p.GuestComplaints)
                .HasForeignKey(d => d.HotelId)
                .HasConstraintName("FK__GuestComp__Hotel__3B95D2F1");

            entity.HasOne(d => d.ReportedByEmp).WithMany(p => p.GuestComplaints)
                .HasForeignKey(d => d.ReportedByEmpId)
                .HasConstraintName("FK__GuestComp__Repor__40C49C62");

            entity.HasOne(d => d.Room).WithMany(p => p.GuestComplaints)
                .HasForeignKey(d => d.RoomId)
                .HasConstraintName("FK__GuestComp__RoomI__3C89F72A");
        });

        modelBuilder.Entity<GuestFeedback>(entity =>
        {
            entity.HasKey(e => e.FeedbackId).HasName("PK__GuestFee__6A4BEDF61F533337");

            entity.ToTable("GuestFeedback");

            entity.Property(e => e.FeedbackId).HasColumnName("FeedbackID");
            entity.Property(e => e.ComplaintId).HasColumnName("ComplaintID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EscalationLevel).HasMaxLength(50);
            entity.Property(e => e.GuestId).HasColumnName("GuestID");
            entity.Property(e => e.SlaActualHours).HasColumnName("SLA_ActualHours");
            entity.Property(e => e.SlaTargetHours).HasColumnName("SLA_TargetHours");

            entity.HasOne(d => d.Complaint).WithMany(p => p.GuestFeedbacks)
                .HasForeignKey(d => d.ComplaintId)
                .HasConstraintName("FK_GuestFeedback_Complaints");

            entity.HasOne(d => d.Guest).WithMany(p => p.GuestFeedbacks)
                .HasForeignKey(d => d.GuestId)
                .HasConstraintName("FK_GuestFeedback_Guests");
        });

        modelBuilder.Entity<GuestsMeal>(entity =>
        {
            entity.HasKey(e => new { e.GuestId, e.MealDate }).HasName("PK__GuestsMe__7100D97E84D26F17");

            entity.Property(e => e.GuestId).HasColumnName("GuestID");
            entity.Property(e => e.FullName).HasMaxLength(200);
        });

        modelBuilder.Entity<Hotel>(entity =>
        {
            entity.HasKey(e => e.HotelId).HasName("PK__Hotels__46023BBF6F071939");

            entity.Property(e => e.HotelId).HasColumnName("HotelID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.HotelName).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Location).HasMaxLength(255);
            entity.Property(e => e.LogoPath).HasMaxLength(255);
        });

        modelBuilder.Entity<HotelService>(entity =>
        {
            entity.HasKey(e => e.ServiceId).HasName("PK__Ancillar__C51BB0EA66F9DD3C");

            entity.Property(e => e.ServiceId).HasColumnName("ServiceID");
            entity.Property(e => e.ServiceName).HasMaxLength(100);
            entity.Property(e => e.ServiceType).HasMaxLength(50);
            entity.Property(e => e.UnitCost).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<HousekeepingAssignment>(entity =>
        {
            entity.HasKey(e => e.AssignmentId).HasName("PK__Housekee__32499E575D905260");

            entity.Property(e => e.AssignmentId).HasColumnName("AssignmentID");
            entity.Property(e => e.ActionPlanId).HasColumnName("ActionPlanID");
            entity.Property(e => e.AssignedToEmpId).HasColumnName("AssignedTo_EmpID");
            entity.Property(e => e.AssignmentDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.CompletionDate).HasColumnType("datetime");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.RoomNumber).HasMaxLength(20);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("قيد التنفيذ");
            entity.Property(e => e.TaskDescription).HasMaxLength(255);

            entity.HasOne(d => d.ActionPlan).WithMany(p => p.HousekeepingAssignments)
                .HasForeignKey(d => d.ActionPlanId)
                .HasConstraintName("FK__Housekeep__Actio__52E34C9D");

            entity.HasOne(d => d.AssignedToEmp).WithMany(p => p.HousekeepingAssignments)
                .HasForeignKey(d => d.AssignedToEmpId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Housekeep__Assig__51EF2864");

            entity.HasOne(d => d.Dept).WithMany(p => p.HousekeepingAssignments)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Housekeep__DeptI__50FB042B");
        });

        modelBuilder.Entity<HrAccommodationLogsArchived>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__HR_Accom__5E5499A8515232E6");

            entity.ToTable("HR_AccommodationLogs_ARCHIVED");

            entity.Property(e => e.LogId).HasColumnName("LogID");
            entity.Property(e => e.CheckTime).HasColumnType("datetime");
            entity.Property(e => e.CheckType).HasMaxLength(20);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EmpCode).HasMaxLength(20);
            entity.Property(e => e.Notes).HasMaxLength(200);
            entity.Property(e => e.Source).HasMaxLength(50);

            entity.HasOne(d => d.EmpCodeNavigation).WithMany(p => p.HrAccommodationLogsArchiveds)
                .HasPrincipalKey(p => p.EmpCode)
                .HasForeignKey(d => d.EmpCode)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__HR_Accomm__EmpCo__44CA3770");
        });

        modelBuilder.Entity<HrAccommodationLogsBackupArchived>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("HR_AccommodationLogs_BACKUP_ARCHIVED");

            entity.Property(e => e.CheckTime).HasColumnType("datetime");
            entity.Property(e => e.CheckType).HasMaxLength(20);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.EmpCode).HasMaxLength(20);
            entity.Property(e => e.LogId)
                .ValueGeneratedOnAdd()
                .HasColumnName("LogID");
            entity.Property(e => e.Notes).HasMaxLength(200);
            entity.Property(e => e.Source).HasMaxLength(50);
        });

        modelBuilder.Entity<HrAccommodationPlace>(entity =>
        {
            entity.HasKey(e => e.PlaceId).HasName("PK__HR_Accom__D5222B4ECBFE469C");

            entity.ToTable("HR_AccommodationPlaces");

            entity.HasIndex(e => e.PlaceCode, "UQ__HR_Accom__4742E304A9591ED7").IsUnique();

            entity.Property(e => e.PlaceId).HasColumnName("PlaceID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Location).HasMaxLength(100);
            entity.Property(e => e.PlaceCode).HasMaxLength(20);
            entity.Property(e => e.PlaceName).HasMaxLength(100);
        });

        modelBuilder.Entity<HrAtt>(entity =>
        {
            entity.HasKey(e => e.AttId).HasName("PK__HR_ATT__29E012C0E49283F4");

            entity.ToTable("HR_ATT");

            entity.HasIndex(e => new { e.AttDate, e.EmpId }, "IX_HR_ATT_FastSearch").IsDescending(true, false);

            entity.Property(e => e.AttId).HasColumnName("AttID");
            entity.Property(e => e.AttType).HasMaxLength(20);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.EntryMethod).HasMaxLength(20);
            entity.Property(e => e.HotelId).HasColumnName("HotelID");
            entity.Property(e => e.IsAbsent).HasDefaultValue(false);
            entity.Property(e => e.IsLate).HasDefaultValue(false);
            entity.Property(e => e.OrderCode).HasMaxLength(20);
            entity.Property(e => e.Remarks).HasMaxLength(255);
            entity.Property(e => e.ShiftCode).HasMaxLength(10);

            entity.HasOne(d => d.Emp).WithMany(p => p.HrAtts)
                .HasForeignKey(d => d.EmpId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HR_ATT_EMP");

            entity.HasOne(d => d.Hotel).WithMany(p => p.HrAtts)
                .HasForeignKey(d => d.HotelId)
                .HasConstraintName("FK__HR_ATT__HotelID__39AD8A7F");
        });

        modelBuilder.Entity<HrAutoLeaveCredit>(entity =>
        {
            entity.HasKey(e => e.CreditId).HasName("PK__HR_AutoL__ED5ED09BDF5D485F");

            entity.ToTable("HR_AutoLeaveCredit");

            entity.Property(e => e.CreditId).HasColumnName("CreditID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CycleId).HasColumnName("CycleID");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
        });

        modelBuilder.Entity<HrDailyAttendanceGap>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("HR_DailyAttendanceGap");

            entity.Property(e => e.AttType).HasMaxLength(20);
            entity.Property(e => e.EmpCode).HasMaxLength(20);
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.FingerLogTime).HasColumnType("datetime");
            entity.Property(e => e.FullName).HasMaxLength(100);
        });

        modelBuilder.Entity<HrEmp>(entity =>
        {
            entity.HasKey(e => e.EmpId).HasName("PK__HrEmps__AF2DBA79E215A78F");

            entity.ToTable("HR_EMP");

            entity.HasIndex(e => new { e.DeptId, e.IsResident }, "IX_HrEmps_ActiveDept");

            entity.HasIndex(e => e.EmpCode, "UQ__HrEmps__7DA847CAC6B1780B").IsUnique();

            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.AccommodationPlaceId).HasColumnName("AccommodationPlaceID");
            entity.Property(e => e.AccommodationStatus).HasMaxLength(20);
            entity.Property(e => e.AccommodationType).HasMaxLength(50);
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.Age).HasComputedColumnSql("(datediff(year,[BirthDate],getdate()))", false);
            entity.Property(e => e.AgeGroup).HasMaxLength(50);
            entity.Property(e => e.BaseSalary).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.ContractType).HasMaxLength(50);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.EmergencyContact).HasMaxLength(100);
            entity.Property(e => e.EmpCode).HasMaxLength(20);
            entity.Property(e => e.FingerPrintCode).HasMaxLength(20);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.InsuranceNumber).HasMaxLength(50);
            entity.Property(e => e.InsuranceStatus).HasMaxLength(50);
            entity.Property(e => e.IsResident).HasDefaultValue(false);
            entity.Property(e => e.JobTitle).HasMaxLength(100);
            entity.Property(e => e.LeaveAnnualEntitled)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("LeaveAnnual_Entitled");
            entity.Property(e => e.LeaveAnnualRemaining)
                .HasComputedColumnSql("([LeaveAnnual_Entitled]-[LeaveAnnual_Used])", false)
                .HasColumnType("decimal(6, 2)")
                .HasColumnName("LeaveAnnual_Remaining");
            entity.Property(e => e.LeaveAnnualUsed)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("LeaveAnnual_Used");
            entity.Property(e => e.LeaveCasualEntitled)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("LeaveCasual_Entitled");
            entity.Property(e => e.LeaveCasualRemaining)
                .HasComputedColumnSql("([LeaveCasual_Entitled]-[LeaveCasual_Used])", false)
                .HasColumnType("decimal(6, 2)")
                .HasColumnName("LeaveCasual_Remaining");
            entity.Property(e => e.LeaveCasualUsed)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("LeaveCasual_Used");
            entity.Property(e => e.MaritalStatus).HasMaxLength(20);
            entity.Property(e => e.NationalId)
                .HasMaxLength(20)
                .HasColumnName("NationalID");
            entity.Property(e => e.OrderCode).HasMaxLength(20);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.PhotoPath).HasMaxLength(255);
            entity.Property(e => e.PreviousInsuranceDays).HasDefaultValue(0);
            entity.Property(e => e.PreviousInsuranceMonths).HasDefaultValue(0);
            entity.Property(e => e.PreviousInsuranceYears).HasDefaultValue(0);
            entity.Property(e => e.Qualification).HasMaxLength(100);
            entity.Property(e => e.QualificationType).HasMaxLength(50);
            entity.Property(e => e.Religion).HasMaxLength(50);
            entity.Property(e => e.SanctionCount).HasDefaultValue(0);
            entity.Property(e => e.SanctionType).HasMaxLength(100);
            entity.Property(e => e.ServiceDays).HasDefaultValue(0);
            entity.Property(e => e.ServiceGroup).HasMaxLength(50);
            entity.Property(e => e.ServiceMonths).HasDefaultValue(0);
            entity.Property(e => e.ServiceYears).HasComputedColumnSql("(datediff(year,[HireDate],getdate()))", false);
            entity.Property(e => e.ShiftCode).HasMaxLength(20);
            entity.Property(e => e.ShiftPattern).HasMaxLength(20);

            entity.HasOne(d => d.AccommodationPlace).WithMany(p => p.HrEmps)
                .HasForeignKey(d => d.AccommodationPlaceId)
                .HasConstraintName("FK_HrEmps_AccommodationPlace");

            entity.HasOne(d => d.ShiftCodeNavigation).WithMany(p => p.HrEmps)
                .HasForeignKey(d => d.ShiftCode)
                .HasConstraintName("FK_HrEmps_ShiftCode");
        });

        modelBuilder.Entity<HrEmployeeInsuranceView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("HrEmpsloyeeInsuranceView");

            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.EmpCode).HasMaxLength(20);
            entity.Property(e => e.EmpId)
                .ValueGeneratedOnAdd()
                .HasColumnName("EmpID");
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.InsuranceNumber).HasMaxLength(50);
            entity.Property(e => e.JobTitle).HasMaxLength(100);
        });

        modelBuilder.Entity<HrEmployeeOverview>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("HrEmpsloyeeOverview");

            entity.Property(e => e.AccommodationStatus).HasMaxLength(20);
            entity.Property(e => e.AccommodationType).HasMaxLength(50);
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.EmpCode).HasMaxLength(20);
            entity.Property(e => e.EmpId)
                .ValueGeneratedOnAdd()
                .HasColumnName("EmpID");
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.JobTitle).HasMaxLength(100);
            entity.Property(e => e.ShiftPattern).HasMaxLength(20);
        });

        modelBuilder.Entity<HrEmployeeStatusToday>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("HR_EmployeeStatusToday" +
                "");

            entity.Property(e => e.AttType).HasMaxLength(20);
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.EmpCode).HasMaxLength(20);
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.JobTitle).HasMaxLength(100);
            entity.Property(e => e.LastFingerLog).HasColumnType("datetime");
            entity.Property(e => e.LeaveStatus).HasMaxLength(20);
            entity.Property(e => e.LeaveType).HasMaxLength(50);
            entity.Property(e => e.Result).HasMaxLength(20);
            entity.Property(e => e.Score).HasColumnType("decimal(5, 2)");
        });

        modelBuilder.Entity<HrEval>(entity =>
        {
            entity.HasKey(e => e.EvalId).HasName("PK__HR_EVAL__C1A298ADC52821B2");

            entity.ToTable("HR_EVAL");

            entity.Property(e => e.EvalId).HasColumnName("EvalID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.EvalPeriod).HasMaxLength(20);
            entity.Property(e => e.EvalType).HasMaxLength(50);
            entity.Property(e => e.EvaluatedBy).HasMaxLength(100);
            entity.Property(e => e.Remarks).HasMaxLength(255);
            entity.Property(e => e.Result).HasMaxLength(20);
            entity.Property(e => e.Score).HasColumnType("decimal(5, 2)");
        });

        modelBuilder.Entity<HrEvalBackup>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("HR_EVAL_BACKUP");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.EvalId)
                .ValueGeneratedOnAdd()
                .HasColumnName("EvalID");
            entity.Property(e => e.EvalPeriod).HasMaxLength(20);
            entity.Property(e => e.EvalType).HasMaxLength(50);
            entity.Property(e => e.EvaluatedBy).HasMaxLength(100);
            entity.Property(e => e.Remarks).HasMaxLength(255);
            entity.Property(e => e.Result).HasMaxLength(20);
            entity.Property(e => e.Score).HasColumnType("decimal(5, 2)");
        });

        modelBuilder.Entity<HrExecutionPlan>(entity =>
        {
            entity.HasKey(e => e.StepId).HasName("PK__HR_Execu__243433377D35BF0E");

            entity.ToTable("HR_ExecutionPlan");

            entity.Property(e => e.StepId).HasColumnName("StepID");
            entity.Property(e => e.ResponsibleUserId).HasColumnName("ResponsibleUserID");
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.StepTitle).HasMaxLength(200);

            entity.HasOne(d => d.ResponsibleUser).WithMany(p => p.HrExecutionPlans)
                .HasForeignKey(d => d.ResponsibleUserId)
                .HasConstraintName("FK__HR_Execut__Respo__3DB3258D");
        });

        modelBuilder.Entity<HrFingerprintBinding>(entity =>
        {
            entity.HasKey(e => e.BindingId).HasName("PK__HR_Finge__C9F44A22A0B27634");

            entity.ToTable("HR_FingerprintBinding");

            entity.Property(e => e.BindingId).HasColumnName("BindingID");
            entity.Property(e => e.BoundAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeviceId)
                .HasMaxLength(100)
                .HasColumnName("DeviceID");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");

            entity.HasOne(d => d.Emp).WithMany(p => p.HrFingerprintBindings)
                .HasForeignKey(d => d.EmpId)
                .HasConstraintName("FK__HR_Finger__EmpID__39E294A9");
        });

        modelBuilder.Entity<HrFingerprintLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__HR_Finge__5E5499A848500AD0");

            entity.ToTable("HR_FingerprintLogs");

            entity.Property(e => e.LogId).HasColumnName("LogID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeviceIp)
                .HasMaxLength(20)
                .HasColumnName("DeviceIP");
            entity.Property(e => e.EmpNo).HasMaxLength(20);
            entity.Property(e => e.LogTime).HasColumnType("datetime");
            entity.Property(e => e.Source)
                .HasMaxLength(50)
                .HasDefaultValue("LiveDevice");
        });

        modelBuilder.Entity<HrFingerprintLogsBackup>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("HR_FingerprintLogs_BACKUP");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.DeviceIp)
                .HasMaxLength(20)
                .HasColumnName("DeviceIP");
            entity.Property(e => e.EmpNo).HasMaxLength(20);
            entity.Property(e => e.LogId)
                .ValueGeneratedOnAdd()
                .HasColumnName("LogID");
            entity.Property(e => e.LogTime).HasColumnType("datetime");
            entity.Property(e => e.Source).HasMaxLength(50);
        });

        modelBuilder.Entity<HrFingerprintSetting>(entity =>
        {
            entity.HasKey(e => e.SettingId).HasName("PK__HR_Finge__54372AFDE896C130");

            entity.ToTable("HR_FingerprintSettings");

            entity.Property(e => e.SettingId).HasColumnName("SettingID");
            entity.Property(e => e.DeviceIp)
                .HasMaxLength(50)
                .HasColumnName("DeviceIP");
            entity.Property(e => e.DeviceName).HasMaxLength(100);
            entity.Property(e => e.DevicePort).HasDefaultValue(4370);
            entity.Property(e => e.HotelId).HasColumnName("HotelID");
            entity.Property(e => e.LastUpdated)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<HrFingerprintUser>(entity =>
        {
            entity.HasKey(e => e.FingerUserId).HasName("PK__HR_Finge__1788CCAC74674DDD");

            entity.ToTable("HR_FingerprintUsers");

            entity.Property(e => e.FingerUserId).HasColumnName("FingerUserID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.FingerId).HasColumnName("FingerID");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Emp).WithMany(p => p.HrFingerprintUsers)
                .HasForeignKey(d => d.EmpId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FingerprintUsers_Employee");
        });

        modelBuilder.Entity<HrLatestLogPerEmp>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("HR_LatestLogPerEmp");

            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.DeviceIp)
                .HasMaxLength(20)
                .HasColumnName("DeviceIP");
            entity.Property(e => e.EmpCode).HasMaxLength(20);
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.JobTitle).HasMaxLength(100);
            entity.Property(e => e.LogTime).HasColumnType("datetime");
            entity.Property(e => e.Source).HasMaxLength(50);
        });

        modelBuilder.Entity<HrLeave>(entity =>
        {
            entity.HasKey(e => e.LeaveId).HasName("PK__HR_LEAVE__796DB9793A49A6A9");

            entity.ToTable("HR_LEAVE");

            entity.Property(e => e.LeaveId).HasColumnName("LeaveID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.LeaveType).HasMaxLength(50);
            entity.Property(e => e.OrderCode).HasMaxLength(20);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TotalDays).HasComputedColumnSql("(datediff(day,[StartDate],[EndDate])+(1))", false);

            entity.HasOne(d => d.Emp).WithMany(p => p.HrLeaves)
                .HasForeignKey(d => d.EmpId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HR_LEAVE_EMP");
        });

        modelBuilder.Entity<HrLeaveBackup>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("HR_LEAVE_BACKUP");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.LeaveId)
                .ValueGeneratedOnAdd()
                .HasColumnName("LeaveID");
            entity.Property(e => e.LeaveType).HasMaxLength(50);
            entity.Property(e => e.OrderCode).HasMaxLength(20);
            entity.Property(e => e.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<HrLeaveType>(entity =>
        {
            entity.HasKey(e => e.LeaveTypeId).HasName("PK__HR_Leave__43BE8FF4B2D1EC96");

            entity.ToTable("HR_LeaveTypes");

            entity.Property(e => e.LeaveTypeId)
                .ValueGeneratedNever()
                .HasColumnName("LeaveTypeID");
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.LeaveTypeName).HasMaxLength(50);
        });

        modelBuilder.Entity<HrOrd>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK__HR_ORD__C3905BAFCB10C7B7");

            entity.ToTable("HR_ORD");

            entity.HasIndex(e => e.OrderCode, "UQ__HR_ORD__999B52291DA787ED").IsUnique();

            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.IssuedBy).HasMaxLength(100);
            entity.Property(e => e.OrderCode).HasMaxLength(20);
            entity.Property(e => e.OrderType).HasMaxLength(50);
            entity.Property(e => e.Remarks).HasMaxLength(255);
        });

        modelBuilder.Entity<HrOrdBackup>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("HR_ORD_BACKUP");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.IssuedBy).HasMaxLength(100);
            entity.Property(e => e.OrderCode).HasMaxLength(20);
            entity.Property(e => e.OrderId)
                .ValueGeneratedOnAdd()
                .HasColumnName("OrderID");
            entity.Property(e => e.OrderType).HasMaxLength(50);
            entity.Property(e => e.Remarks).HasMaxLength(255);
        });

        modelBuilder.Entity<HrPayroll>(entity =>
        {
            entity.HasKey(e => e.PayrollId).HasName("PK__HR_PAYRO__99DFC6928476F296");

            entity.ToTable("HR_PAYROLL");

            entity.Property(e => e.PayrollId).HasColumnName("PayrollID");
            entity.Property(e => e.BaseSalary).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeductionAbsence)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)");
            entity.Property(e => e.DeductionSanction)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.NetSalary)
                .HasComputedColumnSql("([BaseSalary]-([DeductionSanction]+[DeductionAbsence]))", false)
                .HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Remarks).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<HrPayrollBackup>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("HR_PAYROLL_BACKUP");

            entity.Property(e => e.BaseSalary).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.DeductionAbsence).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.DeductionSanction).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.NetSalary).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.PayrollId)
                .ValueGeneratedOnAdd()
                .HasColumnName("PayrollID");
            entity.Property(e => e.Remarks).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<HrSan>(entity =>
        {
            entity.HasKey(e => e.SanctionId).HasName("PK__HR_SAN__C21ABC92D1AE05C0");

            entity.ToTable("HR_SAN");

            entity.Property(e => e.SanctionId).HasColumnName("SanctionID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.HotelId).HasColumnName("HotelID");
            entity.Property(e => e.HrReviewEmpId).HasColumnName("HR_Review_EmpID");
            entity.Property(e => e.HrReviewNotes).HasColumnName("HR_Review_Notes");
            entity.Property(e => e.IsConfirmedByGm)
                .HasDefaultValue(false)
                .HasColumnName("IsConfirmedByGM");
            entity.Property(e => e.OrderCode).HasMaxLength(20);
            entity.Property(e => e.Remarks).HasMaxLength(255);
            entity.Property(e => e.SanctionType).HasMaxLength(50);

            entity.HasOne(d => d.Emp).WithMany(p => p.HrSanEmps)
                .HasForeignKey(d => d.EmpId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HR_SAN_EMP");

            entity.HasOne(d => d.Hotel).WithMany(p => p.HrSans)
                .HasForeignKey(d => d.HotelId)
                .HasConstraintName("FK__HR_SAN__HotelID__3AA1AEB8");

            entity.HasOne(d => d.HrReviewEmp).WithMany(p => p.HrSanHrReviewEmps)
                .HasForeignKey(d => d.HrReviewEmpId)
                .HasConstraintName("FK__HR_SAN__HR_Revie__414EAC47");
        });

        modelBuilder.Entity<HrSanBackup>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("HR_SAN_BACKUP");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.OrderCode).HasMaxLength(20);
            entity.Property(e => e.Remarks).HasMaxLength(255);
            entity.Property(e => e.SanctionId)
                .ValueGeneratedOnAdd()
                .HasColumnName("SanctionID");
            entity.Property(e => e.SanctionType).HasMaxLength(50);
        });

        modelBuilder.Entity<HrShiftCycle>(entity =>
        {
            entity.HasKey(e => e.CycleId).HasName("PK__HR_Shift__077B24D9DDD324A1");

            entity.ToTable("HR_ShiftCycle");

            entity.Property(e => e.CycleId).HasColumnName("CycleID");
            entity.Property(e => e.ApprovalDate).HasColumnType("datetime");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.Remarks).HasMaxLength(250);
            entity.Property(e => e.ShiftCloseTime).HasColumnType("datetime");
            entity.Property(e => e.ShiftCode).HasMaxLength(20);
            entity.Property(e => e.ShiftStatus).HasMaxLength(20);

            entity.HasOne(d => d.Emp).WithMany(p => p.HrShiftCycles)
                .HasForeignKey(d => d.EmpId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ShiftCycle_Emp");

            entity.HasOne(d => d.ShiftCodeNavigation).WithMany(p => p.HrShiftCycles)
                .HasForeignKey(d => d.ShiftCode)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ShiftCycle_ShiftType");
        });

        modelBuilder.Entity<HrShiftType>(entity =>
        {
            entity.HasKey(e => e.ShiftCode).HasName("PK__HR_Shift__9377D5633FBDEB56");

            entity.ToTable("HR_ShiftTypes");

            entity.Property(e => e.ShiftCode).HasMaxLength(20);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ShiftName).HasMaxLength(100);
        });

        modelBuilder.Entity<HrSimpleView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("HR_SimpleView");

            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.EmpCode).HasMaxLength(20);
            entity.Property(e => e.EmpId)
                .ValueGeneratedOnAdd()
                .HasColumnName("EmpID");
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.JobTitle).HasMaxLength(100);
        });

        modelBuilder.Entity<HrWorkDaySummary>(entity =>
        {
            entity.HasKey(e => e.SummaryId).HasName("PK__HR_WorkD__DAB10E0F5AA8BD00");

            entity.ToTable("HR_WorkDaySummary");

            entity.Property(e => e.SummaryId).HasColumnName("SummaryID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CycleId).HasColumnName("CycleID");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
        });

        modelBuilder.Entity<HrWorkPolicy>(entity =>
        {
            entity.HasKey(e => e.PolicyId).HasName("PK__HR_WorkP__2E13394432072631");

            entity.ToTable("HR_WorkPolicies");

            entity.Property(e => e.PolicyId)
                .ValueGeneratedNever()
                .HasColumnName("PolicyID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PolicyName).HasMaxLength(100);
            entity.Property(e => e.TargetHours).HasDefaultValue(35);
        });

        modelBuilder.Entity<InternalAudit>(entity =>
        {
            entity.HasKey(e => e.AuditId).HasName("PK__Internal__A17F23B8B75C9801");

            entity.HasIndex(e => e.AuditCode, "UQ__Internal__EAFB17CE47F5C10C").IsUnique();

            entity.Property(e => e.AuditId).HasColumnName("AuditID");
            entity.Property(e => e.AuditCode).HasMaxLength(20);
            entity.Property(e => e.AuditType).HasMaxLength(50);
            entity.Property(e => e.AuditorName).HasMaxLength(100);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.PointId).HasColumnName("PointID");
            entity.Property(e => e.Score).HasColumnType("decimal(4, 2)");
        });

        modelBuilder.Entity<InventoryAudit>(entity =>
        {
            entity.HasKey(e => e.AuditId).HasName("PK__Inventor__A17F23B8385C7DD0");

            entity.Property(e => e.AuditId).HasColumnName("AuditID");
            entity.Property(e => e.ActionPlanId).HasColumnName("ActionPlanID");
            entity.Property(e => e.AuditResult).HasMaxLength(20);
            entity.Property(e => e.AuditType).HasMaxLength(50);
            entity.Property(e => e.AuditorEmpId).HasColumnName("Auditor_EmpID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.VarianceAmount).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.ActionPlan).WithMany(p => p.InventoryAudits)
                .HasForeignKey(d => d.ActionPlanId)
                .HasConstraintName("FK__Inventory__Actio__318258D2");

            entity.HasOne(d => d.AuditorEmp).WithMany(p => p.InventoryAudits)
                .HasForeignKey(d => d.AuditorEmpId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Inventory__Audit__32767D0B");
        });

        modelBuilder.Entity<MaintenanceHistory>(entity =>
        {
            entity.HasKey(e => e.MaintenanceId).HasName("PK__Maintena__E60542B5C23F0627");

            entity.ToTable("MaintenanceHistory");

            entity.Property(e => e.MaintenanceId).HasColumnName("MaintenanceID");
            entity.Property(e => e.ActionTaken).HasMaxLength(255);
            entity.Property(e => e.EquipmentId).HasColumnName("EquipmentID");
            entity.Property(e => e.TechnicianName).HasMaxLength(100);

            entity.HasOne(d => d.Equipment).WithMany(p => p.MaintenanceHistories)
                .HasForeignKey(d => d.EquipmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MaintenanceHistory_EquipmentMaster");
        });

        modelBuilder.Entity<MaintenancePlan>(entity =>
        {
            entity.HasKey(e => e.PlanId).HasName("PK__Maintena__755C22D7E90CBA13");

            entity.Property(e => e.PlanId).HasColumnName("PlanID");
            entity.Property(e => e.EquipmentId).HasColumnName("EquipmentID");
            entity.Property(e => e.Notes).HasMaxLength(255);
            entity.Property(e => e.PlannedAction).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(d => d.Equipment).WithMany(p => p.MaintenancePlans)
                .HasForeignKey(d => d.EquipmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MaintenancePlans_EquipmentMaster");
        });

        modelBuilder.Entity<MaintenanceRequest>(entity =>
        {
            entity.HasKey(e => e.RequestId).HasName("PK__Maintena__33A8519A439B0406");

            entity.Property(e => e.RequestId).HasColumnName("RequestID");
            entity.Property(e => e.ActionPlanId).HasColumnName("ActionPlanID");
            entity.Property(e => e.AssignedToEmpId).HasColumnName("AssignedTo_EmpID");
            entity.Property(e => e.ComplaintId).HasColumnName("ComplaintID");
            entity.Property(e => e.CompletionDate).HasColumnType("datetime");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.HotelId).HasColumnName("HotelID");
            entity.Property(e => e.RequestDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.RequestType).HasMaxLength(50);
            entity.Property(e => e.RoomId).HasColumnName("RoomID");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("قيد التنفيذ");

            entity.HasOne(d => d.ActionPlan).WithMany(p => p.MaintenanceRequests)
                .HasForeignKey(d => d.ActionPlanId)
                .HasConstraintName("FK__Maintenan__Actio__4B422AD5");

            entity.HasOne(d => d.AssignedToEmp).WithMany(p => p.MaintenanceRequests)
                .HasForeignKey(d => d.AssignedToEmpId)
                .HasConstraintName("FK__Maintenan__Assig__4A4E069C");

            entity.HasOne(d => d.Complaint).WithMany(p => p.MaintenanceRequests)
                .HasForeignKey(d => d.ComplaintId)
                .HasConstraintName("FK__Maintenan__Compl__4865BE2A");

            entity.HasOne(d => d.Dept).WithMany(p => p.MaintenanceRequests)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Maintenan__DeptI__4959E263");

            entity.HasOne(d => d.Hotel).WithMany(p => p.MaintenanceRequests)
                .HasForeignKey(d => d.HotelId)
                .HasConstraintName("FK__Maintenan__Hotel__3D7E1B63");

            entity.HasOne(d => d.Room).WithMany(p => p.MaintenanceRequests)
                .HasForeignKey(d => d.RoomId)
                .HasConstraintName("FK__Maintenan__RoomI__3E723F9C");
        });

        modelBuilder.Entity<ManagementReview>(entity =>
        {
            entity.HasKey(e => e.ReviewId).HasName("PK__Manageme__74BC79AE5134060F");

            entity.ToTable("ManagementReview");

            entity.Property(e => e.ReviewId).HasColumnName("ReviewID");
            entity.Property(e => e.ConductedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.ReviewDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Open");

            entity.HasOne(d => d.Dept).WithMany(p => p.ManagementReviews)
                .HasForeignKey(d => d.DeptId)
                .HasConstraintName("FK_ManagementReview_Departments");
        });

        modelBuilder.Entity<MonthlyClosing>(entity =>
        {
            entity.HasKey(e => e.ClosingId).HasName("PK__MonthlyC__3D0B7FFA75F71A86");

            entity.ToTable("MonthlyClosing");

            entity.Property(e => e.ClosingId).HasColumnName("ClosingID");
            entity.Property(e => e.ClosedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Difference).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.TotalConsumed).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.TotalPlanned).HasColumnType("decimal(12, 2)");
        });

        modelBuilder.Entity<OperationKpi>(entity =>
        {
            entity.HasKey(e => e.Kpiid).HasName("PK__Operatio__72E692812F0DCAE2");

            entity.ToTable("OperationKPIs");

            entity.Property(e => e.Kpiid).HasColumnName("KPIID");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.Kpiname)
                .HasMaxLength(100)
                .HasColumnName("KPIName");
            entity.Property(e => e.Kpivalue)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("KPIValue");
            entity.Property(e => e.LastUpdated)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.RelatedRecordId).HasColumnName("RelatedRecordID");
            entity.Property(e => e.RelatedTable).HasMaxLength(100);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Active");
            entity.Property(e => e.TargetValue).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Dept).WithMany(p => p.OperationKpis)
                .HasForeignKey(d => d.DeptId)
                .HasConstraintName("FK_OperationKPIs_Departments");
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasKey(e => e.PermissionId).HasName("PK__Permissi__EFA6FB2FB0D6B092");

            entity.HasIndex(e => e.PermissionCode, "UQ__Permissi__91FE5750CD4B910E").IsUnique();

            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.PermissionCode).HasMaxLength(120);
        });

        modelBuilder.Entity<PosSalesView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("POS_SalesView");

            entity.Property(e => e.Notes).HasMaxLength(400);
            entity.Property(e => e.PaymentMethod).HasMaxLength(100);
            entity.Property(e => e.ProductName).HasMaxLength(100);
            entity.Property(e => e.TotalPrice).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.TransactionDate).HasColumnType("datetime");
            entity.Property(e => e.TransactionId).HasColumnName("TransactionID");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<PosTransaction>(entity =>
        {
            entity.HasKey(e => e.TransactionId).HasName("PK__POS_Tran__55433A4B7D7BFBEF");

            entity.ToTable("POS_Transactions", tb => tb.HasTrigger("trg_PreventSaleOnClosedShift"));

            entity.Property(e => e.TransactionId).HasColumnName("TransactionID");
            entity.Property(e => e.HotelId).HasColumnName("HotelID");
            entity.Property(e => e.ItemId).HasColumnName("ItemID");
            entity.Property(e => e.JournalEntryId).HasColumnName("JournalEntryID");
            entity.Property(e => e.Notes).HasMaxLength(400);
            entity.Property(e => e.PaymentMethod).HasMaxLength(100);
            entity.Property(e => e.ShiftId).HasColumnName("ShiftID");
            entity.Property(e => e.TotalPrice).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.TransactionDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Hotel).WithMany(p => p.PosTransactions)
                .HasForeignKey(d => d.HotelId)
                .HasConstraintName("FK__POS_Trans__Hotel__3F6663D5");

            entity.HasOne(d => d.Shift).WithMany(p => p.PosTransactions)
                .HasForeignKey(d => d.ShiftId)
                .HasConstraintName("FK_POS_Transactions_HR_ShiftCycle");
        });

        modelBuilder.Entity<PosTransactionDetail>(entity =>
        {
            entity.HasKey(e => e.DetailId).HasName("PK__POS_Tran__135C314D7A765955");

            entity.ToTable("POS_TransactionDetails");

            entity.Property(e => e.DetailId).HasColumnName("DetailID");
            entity.Property(e => e.LineTotal).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Quantity).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.SourceItemId).HasColumnName("SourceItemID");
            entity.Property(e => e.SourceType).HasMaxLength(50);
            entity.Property(e => e.TransactionId).HasColumnName("TransactionID");
            entity.Property(e => e.UnitPriceSnapshot)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("UnitPrice_Snapshot");
        });

        modelBuilder.Entity<PurchaseOrder>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK__Purchase__C3905BAF8ABB268E");

            entity.HasIndex(e => e.OrderCode, "UQ__Purchase__999B5229D897BC6A").IsUnique();

            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.AccountantEmpId).HasColumnName("Accountant_EmpID");
            entity.Property(e => e.ActionPlanId).HasColumnName("ActionPlanID");
            entity.Property(e => e.DocumentRefCode).HasMaxLength(50);
            entity.Property(e => e.HotelId).HasColumnName("HotelID");
            entity.Property(e => e.OrderCode).HasMaxLength(50);
            entity.Property(e => e.OrderDate).HasDefaultValueSql("(CONVERT([date],getdate()))");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("قيد المراجعة");
            entity.Property(e => e.StoreKeeperEmpId).HasColumnName("StoreKeeper_EmpID");
            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.AccountantEmp).WithMany(p => p.PurchaseOrderAccountantEmps)
                .HasForeignKey(d => d.AccountantEmpId)
                .HasConstraintName("FK__PurchaseO__Accou__3118447E");

            entity.HasOne(d => d.ActionPlan).WithMany(p => p.PurchaseOrders)
                .HasForeignKey(d => d.ActionPlanId)
                .HasConstraintName("FK__PurchaseO__Actio__30242045");

            entity.HasOne(d => d.Hotel).WithMany(p => p.PurchaseOrders)
                .HasForeignKey(d => d.HotelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PurchaseO__Hotel__2F2FFC0C");

            entity.HasOne(d => d.StoreKeeperEmp).WithMany(p => p.PurchaseOrderStoreKeeperEmps)
                .HasForeignKey(d => d.StoreKeeperEmpId)
                .HasConstraintName("FK__PurchaseO__Store__320C68B7");

            entity.HasOne(d => d.Supplier).WithMany(p => p.PurchaseOrders)
                .HasForeignKey(d => d.SupplierId)
                .HasConstraintName("FK_PurchaseOrders_Suppliers");
        });

        modelBuilder.Entity<QualityKpi>(entity =>
        {
            entity.HasKey(e => e.QualityKpiid).HasName("PK__QualityK__E4C24D63C4FEB457");

            entity.ToTable("QualityKPIs");

            entity.Property(e => e.QualityKpiid).HasColumnName("QualityKPIID");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.Kpiname)
                .HasMaxLength(100)
                .HasColumnName("KPIName");
            entity.Property(e => e.Kpivalue)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("KPIValue");
            entity.Property(e => e.LastUpdated)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SourceRecordId).HasColumnName("SourceRecordID");
            entity.Property(e => e.SourceTable).HasMaxLength(100);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Active");
            entity.Property(e => e.TargetValue).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Dept).WithMany(p => p.QualityKpis)
                .HasForeignKey(d => d.DeptId)
                .HasConstraintName("FK_QualityKPIs_Departments");
        });

        modelBuilder.Entity<RationTable>(entity =>
        {
            entity.HasKey(e => e.RationId).HasName("PK__RationTa__701CFF90917D62C3");

            entity.ToTable("RationTable");

            entity.Property(e => e.RationId).HasColumnName("RationID");
            entity.Property(e => e.GuestRation).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.ItemName).HasMaxLength(100);
            entity.Property(e => e.MealType).HasMaxLength(50);
            entity.Property(e => e.StaffRation).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Unit).HasMaxLength(50);
        });

        modelBuilder.Entity<Recipe>(entity =>
        {
            entity.HasKey(e => e.RecipeId).HasName("PK__Recipes__FDD988D0D6354493");

            entity.Property(e => e.RecipeId).HasColumnName("RecipeID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IngredientName).HasMaxLength(100);
            entity.Property(e => e.ItemId).HasColumnName("ItemID");
            entity.Property(e => e.Quantity).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.RecipeUsageType).HasMaxLength(50);
            entity.Property(e => e.Unit).HasMaxLength(20);

            entity.HasOne(d => d.Item).WithMany(p => p.Recipes)
                .HasForeignKey(d => d.ItemId)
                .HasConstraintName("FK_Recipes_Item");
        });

        modelBuilder.Entity<ReportTemplate>(entity =>
        {
            entity.HasKey(e => e.TemplateId).HasName("PK__ReportTe__F87ADD070F520AB0");

            entity.Property(e => e.TemplateId).HasColumnName("TemplateID");
            entity.Property(e => e.FileExtension).HasMaxLength(10);
            entity.Property(e => e.FilePath).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ReportType).HasMaxLength(50);
            entity.Property(e => e.TemplateName).HasMaxLength(100);
            entity.Property(e => e.UploadedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.UploadedByUserId).HasColumnName("UploadedByUserID");
        });

        modelBuilder.Entity<RiskRegister>(entity =>
        {
            entity.HasKey(e => e.RiskId).HasName("PK__RiskRegi__435363D64AB338A5");

            entity.ToTable("RiskRegister");

            entity.HasIndex(e => e.RiskCode, "UQ__RiskRegi__3296640565E0EB7A").IsUnique();

            entity.Property(e => e.RiskId).HasColumnName("RiskID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.Impact).HasMaxLength(20);
            entity.Property(e => e.Likelihood).HasMaxLength(20);
            entity.Property(e => e.RiskCode).HasMaxLength(20);
            entity.Property(e => e.RiskTitle).HasMaxLength(255);
            entity.Property(e => e.RiskType).HasMaxLength(50);
            entity.Property(e => e.Source).HasMaxLength(100);
            entity.Property(e => e.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Roles");

            entity.Property(e => e.CanAccessHr).HasColumnName("CanAccessHR");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.RoleId).ValueGeneratedOnAdd();
            entity.Property(e => e.RoleName).HasMaxLength(50);
        });

        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("RolePermissions");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.PermissionCode).HasMaxLength(50);
        });

        modelBuilder.Entity<Room>(entity =>
        {
            entity.HasKey(e => e.RoomId).HasName("PK__Rooms__3286391973740461");

            entity.HasIndex(e => e.RoomNumber, "UQ__Rooms__AE10E07AE78348AC").IsUnique();

            entity.Property(e => e.RoomId).HasColumnName("RoomID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.HotelId).HasColumnName("HotelID");
            entity.Property(e => e.RoomNumber).HasMaxLength(20);
            entity.Property(e => e.RoomType).HasMaxLength(50);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("شاغرة نظيفة");

            entity.HasOne(d => d.Hotel).WithMany(p => p.Rooms)
                .HasForeignKey(d => d.HotelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Rooms__HotelID__297722B6");
        });

        modelBuilder.Entity<RootCauseEvent>(entity =>
        {
            entity.HasKey(e => e.RootEventId).HasName("PK__RootEven__60608B82D062B8AD");

            entity.Property(e => e.RootEventId).HasColumnName("RootEventID");
            entity.Property(e => e.ActionType).HasMaxLength(100);
            entity.Property(e => e.AdminUserId).HasColumnName("AdminUserID");
            entity.Property(e => e.EventDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.HotelId).HasColumnName("HotelID");
            entity.Property(e => e.ReasonCode).HasMaxLength(50);
        });

        modelBuilder.Entity<ScriptExecutionLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__ScriptEx__5E5499A83F098F70");

            entity.ToTable("ScriptExecutionLog");

            entity.Property(e => e.LogId).HasColumnName("LogID");
            entity.Property(e => e.StartedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.StepName).HasMaxLength(200);
        });

        modelBuilder.Entity<SmartAlert>(entity =>
        {
            entity.HasKey(e => e.AlertId).HasName("PK__SmartAle__EBB16AEDDC8646A3");

            entity.Property(e => e.AlertId).HasColumnName("AlertID");
            entity.Property(e => e.AlertMessage).HasMaxLength(255);
            entity.Property(e => e.AlertType).HasMaxLength(50);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsResolved).HasDefaultValue(false);
            entity.Property(e => e.RelatedRecordId).HasColumnName("RelatedRecordID");
            entity.Property(e => e.RelatedTable).HasMaxLength(50);
            entity.Property(e => e.Severity).HasMaxLength(20);
        });

        modelBuilder.Entity<SmartAlertRule>(entity =>
        {
            entity.HasKey(e => e.RuleId).HasName("PK__Smart_Al__110458C2E3FE2E44");

            entity.ToTable("Smart_Alert_Rules");

            entity.Property(e => e.RuleId).HasColumnName("RuleID");
            entity.Property(e => e.ConditionSql)
                .HasMaxLength(500)
                .HasColumnName("ConditionSQL");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.NotificationUsers).HasMaxLength(500);
            entity.Property(e => e.RuleName).HasMaxLength(100);
            entity.Property(e => e.Severity).HasMaxLength(20);
        });

        modelBuilder.Entity<Sop>(entity =>
        {
            entity.HasKey(e => e.Sopid).HasName("PK__SOPs__B68C74B49D2EC251");

            entity.ToTable("SOPs");

            entity.Property(e => e.Sopid).HasColumnName("SOPID");
            entity.Property(e => e.ApprovedByEmpId).HasColumnName("ApprovedBy_EmpID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.DocumentRef).HasMaxLength(100);
            entity.Property(e => e.Sopcode)
                .HasMaxLength(50)
                .HasColumnName("SOPCode");
            entity.Property(e => e.Soptitle)
                .HasMaxLength(255)
                .HasColumnName("SOPTitle");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Active");

            entity.HasOne(d => d.Dept).WithMany(p => p.Sops)
                .HasForeignKey(d => d.DeptId)
                .HasConstraintName("FK_SOPs_Departments");
        });

        modelBuilder.Entity<StaffAttendance>(entity =>
        {
            entity.HasKey(e => e.AttDate).HasName("PK__StaffAtt__FF2E7C108D0565B5");

            entity.ToTable("StaffAttendance");
        });

        modelBuilder.Entity<StoreConsumption>(entity =>
        {
            entity.HasKey(e => e.ConsumptionId).HasName("PK__StoreCon__E3A1C4374355A21B");

            entity.ToTable("StoreConsumption");

            entity.Property(e => e.ConsumptionId).HasColumnName("ConsumptionID");
            entity.Property(e => e.ItemName).HasMaxLength(100);
            entity.Property(e => e.MealType).HasMaxLength(50);
            entity.Property(e => e.QuantityConsumed).HasColumnType("decimal(12, 2)");
        });

        modelBuilder.Entity<StoreItem>(entity =>
        {
            entity.HasKey(e => e.ItemId).HasName("PK__StoreIte__727E83EB050DCCD8");

            entity.Property(e => e.ItemId).HasColumnName("ItemID");
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ItemName).HasMaxLength(100);
            entity.Property(e => e.MaxStock).HasDefaultValue(1000);
            entity.Property(e => e.MinStock).HasDefaultValue(0);
            entity.Property(e => e.Unit).HasMaxLength(20);
        });

        modelBuilder.Entity<StoreTransaction>(entity =>
        {
            entity.HasKey(e => e.TransactionId).HasName("PK__StoreTra__55433A4B39BC1E19");

            entity.Property(e => e.TransactionId).HasColumnName("TransactionID");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.ItemId).HasColumnName("ItemID");
            entity.Property(e => e.Notes).HasMaxLength(255);
            entity.Property(e => e.RelatedOrderId).HasColumnName("RelatedOrderID");
            entity.Property(e => e.StoreId).HasColumnName("StoreID");
            entity.Property(e => e.TransactionDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TransactionType).HasMaxLength(20);

            entity.HasOne(d => d.Item).WithMany(p => p.StoreTransactions)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StoreTransactions_StoreItems");

            entity.HasOne(d => d.Store).WithMany(p => p.StoreTransactions)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StoreTransactions_StoresMaster");
        });

        modelBuilder.Entity<StoresMaster>(entity =>
        {
            entity.HasKey(e => e.StoreId).HasName("PK__StoresMa__3B82F0E101823827");

            entity.ToTable("StoresMaster");

            entity.Property(e => e.StoreId).HasColumnName("StoreID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Location).HasMaxLength(255);
            entity.Property(e => e.StoreName).HasMaxLength(100);
            entity.Property(e => e.StoreType).HasMaxLength(50);
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.SupplierId).HasName("PK__Supplier__4BE666941218CE95");

            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.ContactPerson).HasMaxLength(100);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PhoneNumber).HasMaxLength(50);
            entity.Property(e => e.Rating).HasColumnType("decimal(3, 2)");
            entity.Property(e => e.SupplierName).HasMaxLength(200);
        });

        modelBuilder.Entity<SymbolicAuditTrail>(entity =>
        {
            entity.HasKey(e => e.AuditId).HasName("PK__Symbolic__A17F23B8FEF907C3");

            entity.ToTable("SymbolicAuditTrail");

            entity.Property(e => e.AuditId).HasColumnName("AuditID");
            entity.Property(e => e.Action).HasMaxLength(50);
            entity.Property(e => e.ActionTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.RecordId).HasColumnName("RecordID");
            entity.Property(e => e.TableName).HasMaxLength(100);

            entity.HasOne(d => d.PerformedByNavigation).WithMany(p => p.SymbolicAuditTrails)
                .HasForeignKey(d => d.PerformedBy)
                .HasConstraintName("FK__SymbolicA__Perfo__45544755");
        });

        modelBuilder.Entity<SysFieldMap>(entity =>
        {
            entity.HasKey(e => e.FieldId).HasName("PK__SYS_Fiel__C8B6FF27B5C83006");

            entity.ToTable("SYS_FieldMap");

            entity.Property(e => e.FieldId).HasColumnName("FieldID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DisplayName).HasMaxLength(100);
            entity.Property(e => e.FieldName).HasMaxLength(100);
            entity.Property(e => e.FieldType).HasMaxLength(50);
            entity.Property(e => e.TableName).HasMaxLength(100);
            entity.Property(e => e.UsageContext).HasMaxLength(200);
        });

        modelBuilder.Entity<SysRol>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__SysRols__8AFACE3A4B116D33");

            entity.ToTable("SysRols");

            entity.HasIndex(e => e.RoleName, "UQ__SysRols__8A2B61608EDD4B02").IsUnique();

            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.CanAccessFinance).HasDefaultValue(false);
            entity.Property(e => e.CanAccessHr)
                .HasDefaultValue(false)
                .HasColumnName("CanAccessHR");
            entity.Property(e => e.CanModifySettings).HasDefaultValue(false);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.RoleName).HasMaxLength(50);
        });

        modelBuilder.Entity<SysRolePermission>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SysRolsePermissions");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PermissionCode).HasMaxLength(50);
            entity.Property(e => e.PermissionName).HasMaxLength(100);
            entity.Property(e => e.RoleId).HasColumnName("RoleID");

            entity.HasOne(d => d.Role).WithMany()
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RolePermissions_Role");
        });

        modelBuilder.Entity<SysUser>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__SYS_USER__1788CCACD4AF6BE4");

            entity.ToTable("SYS_USERS");

            entity.HasIndex(e => e.Username, "UQ__SYS_USER__536C85E458F2F6CA").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.HotelId).HasColumnName("HotelID");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.Username).HasMaxLength(50);

            entity.HasOne(d => d.Hotel).WithMany(p => p.SysUsers)
                .HasForeignKey(d => d.HotelId)
                .HasConstraintName("FK__SysUsers__Hotel__4242D080");
        });

        modelBuilder.Entity<SystemDesignNote>(entity =>
        {
            entity.HasKey(e => e.NoteId).HasName("PK__HR_Syste__EACE357FE06F4D5F");

            entity.Property(e => e.NoteId).HasColumnName("NoteID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NoteTitle).HasMaxLength(200);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.SystemDesignNotes)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK__HR_System__Creat__361203C5");
        });

        modelBuilder.Entity<SystemEventHistory>(entity =>
        {
            entity.HasKey(e => e.EventId).HasName("PK__SystemEv__7944C87055ED1CCA");

            entity.ToTable("SystemEventHistory");

            entity.Property(e => e.EventId).HasColumnName("EventID");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.EventDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EventType).HasMaxLength(100);
            entity.Property(e => e.HotelId).HasColumnName("HotelID");
            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.VisibleToRoles).HasMaxLength(200);
        });

        modelBuilder.Entity<TimeSeriesKpi>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("TimeSeries_KPIs");

            entity.Property(e => e.DayName).HasMaxLength(30);
            entity.Property(e => e.KpiDate).HasColumnName("KPI_Date");
            entity.Property(e => e.MonthName).HasMaxLength(30);
            entity.Property(e => e.YearValue).HasMaxLength(30);
        });

        modelBuilder.Entity<TimeSeriesKpiLog>(entity =>
        {
            entity.HasKey(e => e.KpiId).HasName("PK__TimeSeri__CEC470B81045578C");

            entity.ToTable("TimeSeries_KPI_Log");

            entity.HasIndex(e => new { e.RoleId, e.KpiCode, e.KpiDate }, "UX_KPI_Uniqueness").IsUnique();

            entity.Property(e => e.KpiId).HasColumnName("KPI_ID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.KpiCode)
                .HasMaxLength(50)
                .HasColumnName("KPI_Code");
            entity.Property(e => e.KpiDate).HasColumnName("KPI_Date");
            entity.Property(e => e.KpiName)
                .HasMaxLength(200)
                .HasColumnName("KPI_Name");
            entity.Property(e => e.KpiTarget)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("KPI_Target");
            entity.Property(e => e.KpiValue)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("KPI_Value");
            entity.Property(e => e.Notes).HasMaxLength(250);
            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.Source).HasMaxLength(100);

            entity.HasOne(d => d.Role).WithMany(p => p.TimeSeriesKpiLogs)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_KPI_Log_Role");
        });

        modelBuilder.Entity<TrainingModule>(entity =>
        {
            entity.HasKey(e => e.TrainingId).HasName("PK__Training__E8D71DE20445397F");

            entity.Property(e => e.TrainingId).HasColumnName("TrainingID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.ModuleName).HasMaxLength(100);
            entity.Property(e => e.TrainerName).HasMaxLength(100);
        });

        modelBuilder.Entity<TrainingRecord>(entity =>
        {
            entity.HasKey(e => e.TrainingId).HasName("PK__Training__E8D71DE2B8F4E609");

            entity.HasIndex(e => e.TrainingCode, "UQ__Training__435EB96842BCC066").IsUnique();

            entity.Property(e => e.TrainingId).HasColumnName("TrainingID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.DurationHours).HasColumnType("decimal(4, 2)");
            entity.Property(e => e.EvaluationScore).HasColumnType("decimal(4, 2)");
            entity.Property(e => e.PointId).HasColumnName("PointID");
            entity.Property(e => e.TargetGroup).HasMaxLength(100);
            entity.Property(e => e.TrainerName).HasMaxLength(100);
            entity.Property(e => e.TrainingCode).HasMaxLength(20);
            entity.Property(e => e.TrainingTitle).HasMaxLength(255);
            entity.Property(e => e.TrainingType).HasMaxLength(50);
        });

        modelBuilder.Entity<UnifiedMealAnalysis>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("UnifiedMealAnalysis");

            entity.Property(e => e.ActualConsumedQty).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.DifferenceQty).HasColumnType("decimal(23, 2)");
            entity.Property(e => e.ItemName).HasMaxLength(100);
            entity.Property(e => e.MealType).HasMaxLength(50);
            entity.Property(e => e.PlannedGuestQty).HasColumnType("decimal(21, 2)");
            entity.Property(e => e.PlannedStaffQty).HasColumnType("decimal(21, 2)");
            entity.Property(e => e.TotalPlannedQty).HasColumnType("decimal(22, 2)");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Users");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.UserId).ValueGeneratedOnAdd();
            entity.Property(e => e.Username).HasMaxLength(50);
        });

        modelBuilder.Entity<UserActivityLog>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__FIN_USER__1788CCAC90CC3443");

            entity.ToTable("UserActivityLog");

            entity.HasIndex(e => e.Username, "UQ__FIN_USER__536C85E436E2A0C2").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FullName).HasMaxLength(200);
            entity.Property(e => e.HotelId).HasColumnName("HotelID");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LastLogin).HasColumnType("datetime");
            entity.Property(e => e.PasswordHash).HasMaxLength(256);
            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.Username).HasMaxLength(100);

            entity.HasOne(d => d.Role).WithMany(p => p.UserActivityLogs)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FIN_User_Role");
        });

        modelBuilder.Entity<VConfirmedAbsence>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_ConfirmedAbsence");

            entity.Property(e => e.AttType).HasMaxLength(20);
            entity.Property(e => e.DeductionAbsence).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.OrderCode).HasMaxLength(20);
            entity.Property(e => e.OrderType).HasMaxLength(50);
            entity.Property(e => e.Status)
                .HasMaxLength(13)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VEmployeeDashboard>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_Employee_Dashboard");

            entity.Property(e => e.CurrentStatus).HasMaxLength(8);
            entity.Property(e => e.DeptId).HasColumnName("DeptID");
            entity.Property(e => e.DeptName).HasMaxLength(100);
            entity.Property(e => e.EmpCode).HasMaxLength(20);
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.JobTitle).HasMaxLength(100);
            entity.Property(e => e.PerformanceStatus).HasMaxLength(12);
            entity.Property(e => e.RemainingLeaveBalance).HasColumnType("decimal(6, 2)");
        });

        modelBuilder.Entity<VFinancialConfirmedAbsence>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_Financial_ConfirmedAbsence");

            entity.Property(e => e.AttType).HasMaxLength(20);
            entity.Property(e => e.DeductionAbsence).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.OrderCode).HasMaxLength(20);
            entity.Property(e => e.OrderType).HasMaxLength(50);
            entity.Property(e => e.Status)
                .HasMaxLength(13)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VHrAttendanceSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_HR_AttendanceSummary");

            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.FullName).HasMaxLength(100);
        });

        modelBuilder.Entity<VShiftSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_ShiftSummary");

            entity.Property(e => e.CycleId).HasColumnName("CycleID");
            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.EligibilityStatus)
                .HasMaxLength(17)
                .IsUnicode(false);
            entity.Property(e => e.EmpId).HasColumnName("EmpID");
            entity.Property(e => e.ShiftCode).HasMaxLength(20);
            entity.Property(e => e.ShiftName).HasMaxLength(100);
        });

        modelBuilder.Entity<VWorkPoliciesReport>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_WorkPoliciesReport");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.PolicyId).HasColumnName("PolicyID");
            entity.Property(e => e.PolicyName).HasMaxLength(100);
        });

        modelBuilder.Entity<WorkflowAction>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__FIN_USER__1788CCAC381597A9");

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FullName).HasMaxLength(200);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.RoleCode).HasMaxLength(50);
            entity.Property(e => e.UserName).HasMaxLength(100);
        });

        modelBuilder.Entity<WorkflowReview>(entity =>
        {
            entity.HasKey(e => e.ReviewId).HasName("PK__Decision__74BC79AEBCE15256");

            entity.Property(e => e.ReviewId).HasColumnName("ReviewID");
            entity.Property(e => e.LogId).HasColumnName("LogID");
            entity.Property(e => e.ReviewDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Log).WithMany(p => p.WorkflowReviews)
                .HasForeignKey(d => d.LogId)
                .HasConstraintName("FK_WorkflowReviews_ApplicationLogs");

            entity.HasOne(d => d.ReviewedByNavigation).WithMany(p => p.WorkflowReviews)
                .HasForeignKey(d => d.ReviewedBy)
                .HasConstraintName("FK__DecisionR__Revie__4183B671");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
