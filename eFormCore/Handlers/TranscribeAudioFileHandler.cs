// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Threading.Tasks;
using eFormCore;
using Microting.eForm.Communication;
using Microting.eForm.Infrastructure;
using Microting.eForm.Messages;
using Rebus.Handlers;

namespace Microting.eForm.Handlers;

public class TranscribeAudioFileHandler : IHandleMessages<TranscribeAudioFile>
{
    private readonly SqlController sqlController;
    private readonly Communicator communicator;
    private readonly Log log;
    private readonly Core core;
    Tools t = new Tools();

    public TranscribeAudioFileHandler(SqlController sqlController, Communicator communicator, Log log, Core core)
    {
        this.sqlController = sqlController;
        this.communicator = communicator;
        this.log = log;
        this.core = core;
    }

    public async Task Handle(TranscribeAudioFile message)
    {
        try
        {
            await core.TranscribeUploadedData(message.uploadedDataId);
        }
        catch (Exception ex)
        {
            log.LogFail(t.GetMethodName("TranscribeAudioFileHandler"), 
                "Failed to transcribe audio file with uploadedDataId: " + message.uploadedDataId, ex);
        }
    }
}