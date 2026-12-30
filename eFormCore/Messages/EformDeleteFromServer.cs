// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eForm.Messages;

public class EformDeleteFromServer
{
    public int MicrotringUUID { get; protected set; }

    public EformDeleteFromServer(int microtringUUID)
    {
        MicrotringUUID = microtringUUID;
    }
}