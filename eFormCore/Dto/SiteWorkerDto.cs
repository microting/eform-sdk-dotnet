// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eForm.Dto;

public class SiteWorkerDto
{
    #region con

    public SiteWorkerDto()
    {
    }

    public SiteWorkerDto(int microtingUId, int siteUId, int workerUId)
    {
        MicrotingUId = microtingUId;
        SiteUId = siteUId;
        WorkerUId = workerUId;
    }

    #endregion

    #region var

    /// <summary>
    ///...
    /// </summary>
    public int MicrotingUId { get; }

    /// <summary>
    ///...
    /// </summary>
    public int SiteUId { get; }

    /// <summary>
    ///...
    /// </summary>
    public int WorkerUId { get; }

    #endregion

    public override string ToString()
    {
        return "MicrotingUId:" + MicrotingUId + " / SiteUId:" + SiteUId + " / WorkerUId:" + WorkerUId + ".";
    }
}