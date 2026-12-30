// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microting.eForm.Dto;

public class CDataValue
{
    [XmlIgnore] public string InderValue { get; set; }

    [XmlText]
    public XmlNode[] CDataWrapper
    {
        get
        {
            var dummy = new XmlDocument();
            return new XmlNode[] { dummy.CreateCDataSection(InderValue) };
        }
        set
        {
            if (value == null)
            {
                InderValue = null;
                return;
            }

            if (value.Length != 1)
            {
                throw new InvalidOperationException(
                    String.Format(
                        "Invalid array length {0}", value.Length));
            }

            InderValue = value[0].Value;
        }
    }
}