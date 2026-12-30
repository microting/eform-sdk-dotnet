// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;

namespace Microting.eForm.Messages;

public class EformParsedByServer
{
    public string NotificationId { get; protected set; }
    public int MicrotringUUID { get; protected set; }

    public EformParsedByServer(string notificationId, int microtringUUID)
    {
        if (string.IsNullOrEmpty(notificationId)) throw new ArgumentNullException(nameof(notificationId));

        NotificationId = notificationId;
        MicrotringUUID = microtringUUID;
    }
}