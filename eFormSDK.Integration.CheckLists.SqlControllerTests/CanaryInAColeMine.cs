// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Threading.Tasks;
using NUnit.Framework;

namespace eFormSDK.Integration.CheckLists.SqlControllerTests;

[Parallelizable(ParallelScope.Fixtures)]
[TestFixture]
public class CanaryInAColeMine
{
    [Test]
    public async Task CanPeep()
    {
        await Task.Run(() => { Assert.Pass(); });
    }
}