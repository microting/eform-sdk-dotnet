// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Threading.Tasks;
using eFormCore;
using Microting.eForm.Dto;
using Microting.eForm.Infrastructure;
using Microting.eForm.Infrastructure.Constants;
using Microting.eForm.Messages;
using Rebus.Handlers;

namespace Microting.eForm.Handlers;

public class UnitActivatedHandler : IHandleMessages<UnitActivated>
{
    private readonly SqlController _sqlController;
    private readonly Log _log;
    private readonly Core _core;

    public UnitActivatedHandler(SqlController sqlController, Log log, Core core)
    {
        _sqlController = sqlController;
        _log = log;
        _core = core;
    }

    public async Task Handle(UnitActivated message)
    {
        try
        {
            UnitDto unitDto = await _sqlController.UnitRead(message.MicrotringUUID);
            await _sqlController.UnitUpdate(unitDto.UnitUId, unitDto.CustomerNo, 0, unitDto.SiteUId);
            await _sqlController.NotificationUpdate(message.notificationUId, message.MicrotringUUID,
                Constants.WorkflowStates.Processed, "", "");

            _log.LogInfo("UnitActivatedHandler.Handle",
                "Unit with id " + message.MicrotringUUID + " has been activated");

            NoteDto noteDto = new NoteDto(message.notificationUId, message.MicrotringUUID,
                Constants.WorkflowStates.Processed);
            await _core.FireHandleSiteActivated(noteDto);
        }
        catch (Exception ex)
        {
            await _sqlController.NotificationUpdate(message.notificationUId, message.MicrotringUUID,
                Constants.WorkflowStates.NotFound, ex.Message, ex.StackTrace);
            NoteDto noteDto = new NoteDto(message.notificationUId, message.MicrotringUUID,
                Constants.WorkflowStates.NotFound);
            await _core.FireHandleNotificationNotFound(noteDto);
        }
    }
}