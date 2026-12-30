// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microting.eForm.Infrastructure.Factories;

namespace Microting.eForm.Infrastructure.Helpers;

public class DbContextHelper
{
    private string ConnectionString { get; }

    public DbContextHelper(string connectionString)
    {
        ConnectionString = connectionString;
    }

    public MicrotingDbContext GetDbContext()
    {
        MicrotingDbContextFactory contextFactory = new MicrotingDbContextFactory();

        return contextFactory.CreateDbContext(new[] { ConnectionString });
    }
}