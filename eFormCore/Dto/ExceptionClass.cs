// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;

namespace Microting.eForm.Dto;

public class ExceptionClass
{
    private ExceptionClass()
    {
        Description = "";
        Time = DateTime.UtcNow;
        Occurrence = 1;
    }

    public ExceptionClass(string description, DateTime time)
    {
        Description = description;
        Time = time;
        Occurrence = 1;
    }

    public string Description { get; set; }
    public DateTime Time { get; set; }
    public int Occurrence { get; set; }
}