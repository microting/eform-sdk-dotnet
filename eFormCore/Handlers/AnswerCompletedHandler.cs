// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Threading.Tasks;
using eFormCore;
using Microting.eForm.Infrastructure;
using Microting.eForm.Infrastructure.Constants;
using Microting.eForm.Messages;
using Rebus.Handlers;

namespace Microting.eForm.Handlers;

public class AnswerCompletedHandler : IHandleMessages<AnswerCompleted>
{
    private readonly SqlController sqlController;
    private readonly Log log;
    private readonly Core core;

    public AnswerCompletedHandler(SqlController sqlController, Log log, Core core)
    {
        this.sqlController = sqlController;
        this.log = log;
        this.core = core;
    }

    public async Task Handle(AnswerCompleted message)
    {
        try
        {
            log.LogDebug("AnswerCompletedHandler.Handle", $"Parsing answer for id {message.MicrotringUUID}");
            await core.GetAllSurveyConfigurations().ConfigureAwait(false);
            await core.GetAnswersForQuestionSet(message.MicrotringUUID).ConfigureAwait(false);
            await sqlController.NotificationUpdate(message.NotificationUId,
                message.MicrotringUUID,
                Constants.WorkflowStates.Processed,
                "",
                "").ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            log.LogFail("AnswerCompletedHandler.Handle",
                $"Could not parse answer for id {message.MicrotringUUID}, got exception {ex.Message}", ex);
            await sqlController.NotificationUpdate(message.NotificationUId,
                message.MicrotringUUID,
                Constants.WorkflowStates.NotFound,
                ex.Message,
                ex.StackTrace).ConfigureAwait(false);
        }
    }
}