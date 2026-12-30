// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eForm.Dto;

public class SiteDto
{
    #region var

    /// <summary>
    ///...
    /// </summary>
    public int SiteId { get; set; }

    /// <summary>
    ///...
    /// </summary>
    public string SiteName { get; set; }

    /// <summary>
    ///...
    /// </summary>
    public string FirstName { get; set; }

    /// <summary>
    ///...
    /// </summary>
    public string LastName { get; set; }

    /// <summary>
    ///...
    /// </summary>
    public int? CustomerNo { get; set; }

    /// <summary>
    ///...
    /// </summary>
    public int? OtpCode { get; set; }

    /// <summary>
    ///...
    /// </summary>
    public int? UnitId { get; set; }

    /// <summary>
    ///...
    /// </summary>
    public int? WorkerUid { get; set; }

    public string Email { get; set; }

    #endregion

    public override string ToString()
    {
        return "SiteId:" + SiteId + " / SiteName:" + SiteName + " / FirstName:" + FirstName + " / LastName:" +
               LastName + " / CustomerNo:" + CustomerNo + " / OtpCode:" + OtpCode + "UnitId:" + UnitId +
               "WorkerUid:" + WorkerUid + ".";
    }
}