// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;

namespace Microting.eForm.Dto;

public class WorkerDto
{
    #region var

    /// <summary>
    ///...
    /// </summary>
    public int WorkerUId { get; set; }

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
    public string Email { get; set; }

    /// <summary>
    ///...
    /// </summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>
    ///...
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    public bool IsLocked { get; set; }

    #endregion

    public override string ToString()
    {
        return "WorkerUId:" + WorkerUId + " / FirstName:" + FirstName + " / LastName:" + LastName + " / Email:" +
               Email + " / CreatedAt:" + CreatedAt + " / UpdatedAt:" + UpdatedAt + ".";
    }
}