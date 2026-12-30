// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eForm.Infrastructure.Constants;

/// <summary>
/// How often a field is due. Null on a field means always. Deliberately not in the Data.Entities namespace:
/// PnBase.MapVersion skips property types from there, so the history would silently miss it.
/// </summary>
public enum FieldFrequencyUnit
{
    Week = 1,
    Month = 2,
    Never = 3,
    Day = 4
}
