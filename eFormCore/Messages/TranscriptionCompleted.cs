// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;

namespace Microting.eForm.Messages;

public class TranscriptionCompleted
{
    public string notificationUId { get; protected set; }
    public int MicrotringUUID { get; protected set; }

    public TranscriptionCompleted(string notificationUId, int microtringUUID)
    {
        if (string.IsNullOrEmpty(notificationUId)) throw new ArgumentNullException(nameof(notificationUId));

        this.notificationUId = notificationUId;
        MicrotringUUID = microtringUUID;
    }
}