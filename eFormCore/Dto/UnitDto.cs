// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;

namespace Microting.eForm.Dto;

public class UnitDto
{
    #region var

    /// <summary>
    ///...
    /// </summary>
    public int UnitUId { get; set; }

    /// <summary>
    ///...
    /// </summary>
    public int CustomerNo { get; set; }

    /// <summary>
    ///...
    /// </summary>
    public int? OtpCode { get; set; }

    /// <summary>
    ///...
    /// </summary>
    public int SiteUId { get; set; }

    /// <summary>
    ///...
    /// </summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>
    ///...
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    public string WorkflowState { get; set; }

    #endregion
}