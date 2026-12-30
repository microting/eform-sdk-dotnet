// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;

namespace Microting.eForm.Infrastructure.Models.reply;

[Serializable]
public class GeolocationData
{
    internal GeolocationData()
    {
    }

    #region var

    public string Latitude { get; set; }
    public string Longitude { get; set; }
    public string Altitude { get; set; }
    public string Heading { get; set; }
    public string Accuracy { get; set; }
    public string Date { get; set; }

    #endregion
}