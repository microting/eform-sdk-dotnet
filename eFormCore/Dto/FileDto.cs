// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eForm.Dto;

public class FileDto
{
    #region con

    public FileDto(int siteUId, string caseType, string caseUId, string microtingUId, string checkUId,
        string fileLocation)
    {
        if (caseType == null)
            caseType = "";
        if (caseUId == null)
            caseUId = "";
        if (microtingUId == null)
            microtingUId = "";
        if (checkUId == null)
            checkUId = "";
        if (fileLocation == null)
            fileLocation = "";

        SiteUId = siteUId;
        CaseType = caseType;
        CaseUId = caseUId;
        MicrotingUId = microtingUId;
        CheckUId = checkUId;
        FileLocation = fileLocation;
    }

    #endregion

    #region var

    /// <summary>
    /// Unique identifier of device
    /// </summary>
    public int SiteUId { get; }

    /// <summary>
    /// Identifier of a collection of cases in your system
    /// </summary>
    public string CaseType { get; }

    /// <summary>
    /// Unique identifier of a group of case(s) in your system
    /// </summary>
    public string CaseUId { get; }

    /// <summary>
    ///Unique identifier of that specific eForm in Microting system
    /// </summary>
    public string MicrotingUId { get; }

    /// <summary>
    /// Unique identifier of that check of the eForm. Only used if repeat
    /// </summary>
    public string CheckUId { get; }

    /// <summary>
    /// Location of the fil
    /// </summary>
    public string FileLocation { get; set; }

    #endregion

    public override string ToString()
    {
        return "SiteUId:" + SiteUId + " / CaseType:" + CaseType + " / CaseUId:" + CaseUId + " / MicrotingUId:" +
               MicrotingUId + " / CheckId:" + CheckUId + " / FileLocation:" + FileLocation;
    }
}