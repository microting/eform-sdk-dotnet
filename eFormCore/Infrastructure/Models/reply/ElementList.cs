// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Microting.eForm.Infrastructure.Models.reply;

[Serializable]
public class ElementList
{
    internal ElementList()
    {
        DataItemList = new List<DataItemReply>();
        ExtraDataItemList = new List<DataItemReply>();
    }

    #region var

    public string Id { get; set; }
    public string Status { get; set; }

    [XmlArray("DataItemList"), XmlArrayItem(typeof(DataItemReply), ElementName = "DataItem")]
    public List<DataItemReply> DataItemList { get; set; }

    [XmlArray("ExtraDataItemList"), XmlArrayItem(typeof(DataItemReply), ElementName = "DataItem")]
    public List<DataItemReply> ExtraDataItemList { get; set; }

    #endregion
}