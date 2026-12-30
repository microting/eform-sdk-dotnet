// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Microting.eForm.Infrastructure.Factories;

public class MicrotingDbContextFactory : IDesignTimeDbContextFactory<MicrotingDbContext>
{
    public MicrotingDbContext CreateDbContext(string[] args)
    {
        var defaultCs =
            "Server = localhost; port = 3306; Database = eform-sdk; user = root; password = secretpassword; Convert Zero Datetime = true;";
        var optionsBuilder = new DbContextOptionsBuilder<MicrotingDbContext>();
        optionsBuilder.UseMySql(args.Any() ? args[0] : defaultCs, new MariaDbServerVersion(
                ServerVersion.AutoDetect(args.Any() ? args[0] : defaultCs)),
            mySqlOptionsAction: builder => { builder.EnableRetryOnFailure();
                builder.UseParameterizedCollectionMode(ParameterTranslationMode.Constant);
            });

        return new MicrotingDbContext(optionsBuilder.Options);
        // dotnet ef migrations add InitialCreate --project eFormCore --startup-project DBMigrator
    }
}