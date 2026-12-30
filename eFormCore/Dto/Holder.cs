// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eForm.Dto;

public class Holder
{
    public Holder(int index, string field_type)
    {
        Index = index;
        FieldType = field_type;
    }

    public int Index { get; }

    public string FieldType { get; }
}