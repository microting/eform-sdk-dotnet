/*
The MIT License (MIT)

Copyright (c) 2007 - 2025 Microting A/S

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/

using System;
using System.Linq;
using System.Threading.Tasks;
using eFormCore;
using Microsoft.EntityFrameworkCore;
using Microting.eForm.Dto;
using Microting.eForm.Helpers;
using Microting.eForm.Infrastructure;
using Microting.eForm.Infrastructure.Constants;
using Microting.eForm.Infrastructure.Data.Entities;
using Microting.eForm.Infrastructure.Helpers;
using NUnit.Framework;

namespace eFormSDK.Integration.Base.CoreTests;

[Parallelizable(ParallelScope.Fixtures)]
[TestFixture]
public class CoreTestTeam : DbTestFixture
{
    private Core sut;
    private TestHelpers testHelpers;

    public override async Task DoSetup()
    {
        DbContextHelper dbContextHelper = new DbContextHelper(ConnectionString);
        SqlController sql = new SqlController(dbContextHelper);
        await sql.SettingUpdate(Settings.token, "abc1234567890abc1234567890abcdef");
        await sql.SettingUpdate(Settings.firstRunDone, "true");
        await sql.SettingUpdate(Settings.knownSitesDone, "true");
        await sql.SettingUpdate(Settings.comAddressNewApi, "none");

        sut = new Core();
        await sut.StartSqlOnly(ConnectionString);
        testHelpers = new TestHelpers(ConnectionString);
        await testHelpers.GenerateDefaultLanguages();
    }

    [Test]
    public async Task Core_Teams_CreateAddReadRemoveDelete_RoundTrip()
    {
        Site site = await testHelpers.CreateSite("Site 1", 11);

        int teamId = await sut.TeamCreate("Team A", "Desc");
        int memberId = await sut.TeamMemberAdd(teamId, site.Id);
        Assert.That((await sut.TeamRead(teamId)).Name, Is.EqualTo("Team A"));
        Assert.That((await sut.TeamReadAll(false)).Select(x => x.Id), Is.EqualTo(new[] { teamId }));
        Assert.That((await sut.TeamMemberRead(teamId)).Single().Id, Is.EqualTo(memberId));

        Assert.That(await sut.TeamUpdate(teamId, "Team B", null), Is.True);
        Assert.That((await sut.TeamRead(teamId)).Name, Is.EqualTo("Team B"));

        Assert.That(await sut.TeamMemberRemove(teamId, site.Id), Is.True);
        Assert.That(await sut.TeamMemberRead(teamId), Is.Empty);

        Assert.That(await sut.TeamDelete(teamId), Is.True);
        Assert.That(await sut.TeamRead(teamId), Is.Null);
        var team = await DbContext.Teams.AsNoTracking().SingleAsync();
        Assert.That(team.WorkflowState, Is.EqualTo(Constants.WorkflowStates.Removed));
    }

    [Test]
    public void Core_Teams_TeamCreate_ThrowsOnEmptyName()
    {
        Assert.That(async () => await sut.TeamCreate("", null), Throws.TypeOf<ArgumentNullException>());
        Assert.That(async () => await sut.TeamUpdate(1, null, null), Throws.TypeOf<ArgumentNullException>());
    }
}
