// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class CheckListVersion : BaseEntity
{
    public int? CheckListId { get; set; }

    public string Label { get; set; }

    public string Description { get; set; }

    public string Custom { get; set; }

    public int? ParentId { get; set; }

    public int? Repeated { get; set; }

    public int? DisplayIndex { get; set; }

    [StringLength(255)] public string CaseType { get; set; }

    [StringLength(255)] public string FolderName { get; set; }

    public short? ReviewEnabled { get; set; }

    public short? ManualSync { get; set; }

    public short? ExtraFieldsEnabled { get; set; }

    public short? DoneButtonEnabled { get; set; }

    public short? ApprovalEnabled { get; set; }

    public short? MultiApproval { get; set; }

    public short? FastNavigation { get; set; }

    public short? DownloadEntities { get; set; }

    public int? Field1 { get; set; }

    public int? Field2 { get; set; }

    public int? Field3 { get; set; }

    public int? Field4 { get; set; }

    public int? Field5 { get; set; }

    public int? Field6 { get; set; }

    public int? Field7 { get; set; }

    public int? Field8 { get; set; }

    public int? Field9 { get; set; }

    public int? Field10 { get; set; }

    public string Color { get; set; }

    public short? QuickSyncEnabled { get; set; }

    public string OriginalId { get; set; }

    public bool JasperExportEnabled { get; set; }

    public bool DocxExportEnabled { get; set; }

    public bool ExcelExportEnabled { get; set; }

    public string ReportH1 { get; set; }

    public string ReportH2 { get; set; }

    public string ReportH3 { get; set; }

    public string ReportH4 { get; set; }

    public string ReportH5 { get; set; }

    public bool IsLocked { get; set; }

    public bool IsEditable { get; set; }

    public bool IsHidden { get; set; }

    public bool IsAchievable { get; set; }

    public bool IsDoneAtEditable { get; set; }
}