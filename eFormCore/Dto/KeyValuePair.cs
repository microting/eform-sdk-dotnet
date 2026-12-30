// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;

namespace Microting.eForm.Dto;

[Serializable]
public class KeyValuePair
{
    #region con

    internal KeyValuePair()
    {
    }

    public KeyValuePair(string key, string value, bool selected, string displayOrder)
    {
        Key = key;
        Value = value;
        Selected = selected;
        DisplayOrder = displayOrder;
    }

    #endregion

    #region var

    public string Key { get; set; }
    public string Value { get; set; }
    public bool Selected { get; set; }
    public string DisplayOrder { get; set; }

    #endregion
}