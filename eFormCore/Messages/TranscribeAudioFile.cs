// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eForm.Messages;

public class TranscribeAudioFile
{
    public int uploadedDataId { get; protected set; }

    public TranscribeAudioFile(int uploadedDataId)
    {
        this.uploadedDataId = uploadedDataId;
    }
}