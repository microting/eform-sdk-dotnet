// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eForm.Dto;

public class Tag
{
    #region con

    public Tag(int id, string name, int? taggingCount)
    {
        Id = id;
        Name = name;
        if (taggingCount == null)
            TaggingCount = 0;
        else
            TaggingCount = taggingCount;
    }

    #endregion

    #region var

    /// <summary>
    /// Id
    /// </summary>
    public int Id { get; }

    /// <summary>
    /// Name
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// TaggingCount
    /// </summary>
    public int? TaggingCount { get; }

    #endregion
}