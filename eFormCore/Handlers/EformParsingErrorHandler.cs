// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Threading.Tasks;
using eFormCore;
using Microting.eForm.Dto;
using Microting.eForm.Infrastructure;
using Microting.eForm.Infrastructure.Constants;
using Microting.eForm.Messages;
using Rebus.Handlers;

namespace Microting.eForm.Handlers;

public class EformParsingErrorHandler : IHandleMessages<EformParsingError>
{
    private readonly SqlController _sqlController;
    private readonly Core _core;

    public EformParsingErrorHandler(SqlController sqlController, Core core)
    {
        _sqlController = sqlController;
        _core = core;
    }

    public async Task Handle(EformParsingError message)
    {
        await _sqlController.NotificationCreate(message.NotificationId, message.MicrotringUUID,
            Constants.Notifications.EformParsingError);

        CaseDto cDto = await _sqlController.CaseReadByMUId(message.MicrotringUUID);
        await _core.FireHandleCaseProcessingError(cDto);
        // Potentially send new message onto local queue
    }
}