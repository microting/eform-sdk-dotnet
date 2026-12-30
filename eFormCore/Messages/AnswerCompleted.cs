// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eForm.Messages;

public class AnswerCompleted
{
    public string NotificationUId { get; protected set; }
    public int MicrotringUUID { get; protected set; }

    public AnswerCompleted(string notificationUId, int microtringUuid)
    {
        NotificationUId = notificationUId;
        MicrotringUUID = microtringUuid;
    }
}