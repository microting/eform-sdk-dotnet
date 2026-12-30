// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Threading.Tasks;
using eFormCore;
using Microsoft.EntityFrameworkCore;
using Microting.eForm.Dto;
using Microting.eForm.Infrastructure;
using Microting.eForm.Infrastructure.Constants;
using Microting.eForm.Messages;
using Rebus.Handlers;

namespace Microting.eForm.Handlers;

public class EformParsedByServerHandler : IHandleMessages<EformParsedByServer>
{
    private readonly SqlController _sqlController;
    private readonly Core _core;
    private readonly Log _log;

    public EformParsedByServerHandler(SqlController sqlController, Core core, Log log)
    {
        _sqlController = sqlController;
        _core = core;
        _log = log;
    }

    public async Task Handle(EformParsedByServer message)
    {
        await using MicrotingDbContext dbContext = _core.DbContextHelper.GetDbContext();
        _log.LogInfo("EformParsedByServer.Handle called", $"NotificationId: {message.NotificationId}, MicrotringUUID: {message.MicrotringUUID}");
        await _sqlController.NotificationCreate(message.NotificationId, message.MicrotringUUID,
            Constants.Notifications.EformParsedByServer);

        CaseDto cDto = await _sqlController.CaseReadByMUId(message.MicrotringUUID);
        var cls = await dbContext.CheckListSites.FirstOrDefaultAsync(x =>
            x.MicrotingUid == message.MicrotringUUID);
        if (cls != null)
        {
            cls.ServerStatus = 66;
            await cls.Update(dbContext);
        }
        else
        {
            var dbCase = await dbContext.Cases.FirstOrDefaultAsync(x => x.MicrotingUid == message.MicrotringUUID);
            if (dbCase != null)
            {
                dbCase.Status = 66;
                await dbCase.Update(dbContext);
            }
        }
        await _core.FireHandleCaseProcessedByServer(cDto);
        // Potentially send new message onto local queue
    }
}