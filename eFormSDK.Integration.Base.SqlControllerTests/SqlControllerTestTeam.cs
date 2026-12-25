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
using Microsoft.EntityFrameworkCore;
using Microting.eForm.Dto;
using Microting.eForm;
using Microting.eForm.Helpers;
using Microting.eForm.Infrastructure;
using Microting.eForm.Infrastructure.Constants;
using Microting.eForm.Infrastructure.Data.Entities;
using Microting.eForm.Infrastructure.Helpers;
using NUnit.Framework;

namespace eFormSDK.Integration.Base.SqlControllerTests;

[Parallelizable(ParallelScope.Fixtures)]
[TestFixture]
public class SqlControllerTestTeam : DbTestFixture
{
    private SqlController sut;
    private TestHelpers testHelpers;

    public override async Task DoSetup()
    {
        DbContextHelper dbContextHelper = new DbContextHelper(ConnectionString);
        SqlController sql = new SqlController(dbContextHelper);
        await sql.SettingUpdate(Settings.token, "abc1234567890abc1234567890abcdef");
        await sql.SettingUpdate(Settings.firstRunDone, "true");
        await sql.SettingUpdate(Settings.knownSitesDone, "true");

        sut = new SqlController(dbContextHelper);
        sut.StartLog(new CoreBase());
        testHelpers = new TestHelpers(ConnectionString);
        await testHelpers.GenerateDefaultLanguages();
    }

    [Test]
    public async Task SQL_Teams_TeamCreate_DoesCreateTeamAndVersion()
    {
        int id = await sut.TeamCreate("Team A", "Morning shift");

        var teams = await DbContext.Teams.AsNoTracking().ToListAsync();
        Assert.That(teams.Count, Is.EqualTo(1));
        Assert.That(teams[0].Id, Is.EqualTo(id));
        Assert.That(teams[0].Name, Is.EqualTo("Team A"));
        Assert.That(teams[0].Description, Is.EqualTo("Morning shift"));
        Assert.That(teams[0].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Created));
        Assert.That(teams[0].Version, Is.EqualTo(1));

        var versions = await DbContext.TeamVersions.AsNoTracking().ToListAsync();
        Assert.That(versions.Count, Is.EqualTo(1));
        Assert.That(versions[0].TeamId, Is.EqualTo(id));
        Assert.That(versions[0].Name, Is.EqualTo("Team A"));
        Assert.That(versions[0].Description, Is.EqualTo("Morning shift"));
    }

    [Test]
    public async Task SQL_Teams_TeamCreate_DoesNotReviveRemovedTeamWithSameName()
    {
        int firstId = await sut.TeamCreate("Team A", null);
        await sut.TeamDelete(firstId);

        int secondId = await sut.TeamCreate("Team A", null);

        Assert.That(secondId, Is.Not.EqualTo(firstId));
        var teams = await DbContext.Teams.AsNoTracking().OrderBy(x => x.Id).ToListAsync();
        Assert.That(teams.Count, Is.EqualTo(2));
        Assert.That(teams[0].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Removed));
        Assert.That(teams[1].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Created));
    }

    [Test]
    public async Task SQL_Teams_TeamCreate_AllowsTwoTeamsWithSameName()
    {
        int firstId = await sut.TeamCreate("Team A", null);
        int secondId = await sut.TeamCreate("Team A", null);

        Assert.That(secondId, Is.Not.EqualTo(firstId));
        Assert.That(await DbContext.Teams.CountAsync(), Is.EqualTo(2));
    }

    [Test]
    public async Task SQL_Teams_TeamRead_ReturnsTeamAndNullForRemovedOrMissing()
    {
        int id = await sut.TeamCreate("Team A", "Desc");
        int removedId = await sut.TeamCreate("Team B", null);
        await sut.TeamDelete(removedId);

        TeamDto team = await sut.TeamRead(id);

        Assert.That(team, Is.Not.Null);
        Assert.That(team.Id, Is.EqualTo(id));
        Assert.That(team.Name, Is.EqualTo("Team A"));
        Assert.That(team.Description, Is.EqualTo("Desc"));
        Assert.That(await sut.TeamRead(removedId), Is.Null);
        Assert.That(await sut.TeamRead(id + removedId + 1000), Is.Null);
    }

    [Test]
    public async Task SQL_Teams_TeamReadAll_LeavesOutRemovedUnlessAsked()
    {
        int a = await sut.TeamCreate("Team A", null);
        int b = await sut.TeamCreate("Team B", null);
        await sut.TeamDelete(b);

        var active = await sut.TeamReadAll(false);
        var all = await sut.TeamReadAll(true);

        Assert.That(active.Select(x => x.Id), Is.EqualTo(new[] { a }));
        Assert.That(all.Select(x => x.Id), Is.EqualTo(new[] { a, b }));
    }

    [Test]
    public async Task SQL_Teams_TeamUpdate_DoesUpdateAndAddVersion()
    {
        int id = await sut.TeamCreate("Team A", "Old");

        bool result = await sut.TeamUpdate(id, "Team A2", "New");

        Assert.That(result, Is.True);
        var team = await DbContext.Teams.AsNoTracking().SingleAsync();
        Assert.That(team.Name, Is.EqualTo("Team A2"));
        Assert.That(team.Description, Is.EqualTo("New"));
        Assert.That(team.Version, Is.EqualTo(2));
        var versions = await DbContext.TeamVersions.AsNoTracking().OrderBy(x => x.Id).ToListAsync();
        Assert.That(versions.Count, Is.EqualTo(2));
        Assert.That(versions[1].Name, Is.EqualTo("Team A2"));
        Assert.That(versions[1].TeamId, Is.EqualTo(id));
    }

    [Test]
    public async Task SQL_Teams_TeamUpdate_ReturnsFalseForRemovedTeam()
    {
        int id = await sut.TeamCreate("Team A", null);
        await sut.TeamDelete(id);

        bool result = await sut.TeamUpdate(id, "Other", null);

        Assert.That(result, Is.False);
        var team = await DbContext.Teams.AsNoTracking().SingleAsync();
        Assert.That(team.Name, Is.EqualTo("Team A"));
    }

    [Test]
    public async Task SQL_Teams_TeamDelete_DoesMarkTeamAndMembersAsRemoved()
    {
        Site site = await testHelpers.CreateSite("Site 1", 11);
        int id = await sut.TeamCreate("Team A", null);
        await sut.TeamMemberAdd(id, site.Id);

        bool result = await sut.TeamDelete(id);

        Assert.That(result, Is.True);
        var team = await DbContext.Teams.AsNoTracking().SingleAsync();
        Assert.That(team.WorkflowState, Is.EqualTo(Constants.WorkflowStates.Removed));
        var member = await DbContext.TeamMembers.AsNoTracking().SingleAsync();
        Assert.That(member.WorkflowState, Is.EqualTo(Constants.WorkflowStates.Removed));
        Assert.That(await sut.TeamDelete(id), Is.False);
    }

    [Test]
    public async Task SQL_Teams_TeamMemberAdd_DoesAddOnceAndCreateVersion()
    {
        Site site = await testHelpers.CreateSite("Site 1", 11);
        int id = await sut.TeamCreate("Team A", null);

        int memberId = await sut.TeamMemberAdd(id, site.Id);
        int againId = await sut.TeamMemberAdd(id, site.Id);

        Assert.That(againId, Is.EqualTo(memberId));
        var member = await DbContext.TeamMembers.AsNoTracking().SingleAsync();
        Assert.That(member.TeamId, Is.EqualTo(id));
        Assert.That(member.SiteId, Is.EqualTo(site.Id));
        var version = await DbContext.TeamMemberVersions.AsNoTracking().SingleAsync();
        Assert.That(version.TeamMemberId, Is.EqualTo(memberId));
        Assert.That(version.TeamId, Is.EqualTo(id));
        Assert.That(version.SiteId, Is.EqualTo(site.Id));
    }

    [Test]
    public async Task SQL_Teams_TeamMemberAdd_SameSiteInTwoTeams()
    {
        Site site = await testHelpers.CreateSite("Site 1", 11);
        int a = await sut.TeamCreate("Team A", null);
        int b = await sut.TeamCreate("Team B", null);

        await sut.TeamMemberAdd(a, site.Id);
        await sut.TeamMemberAdd(b, site.Id);

        Assert.That((await sut.TeamMemberRead(a)).Single().SiteId, Is.EqualTo(site.Id));
        Assert.That((await sut.TeamMemberRead(b)).Single().SiteId, Is.EqualTo(site.Id));
    }

    [Test]
    public async Task SQL_Teams_TeamMemberAdd_ThrowsForMissingTeamOrSite()
    {
        Site site = await testHelpers.CreateSite("Site 1", 11);
        int id = await sut.TeamCreate("Team A", null);
        int removedId = await sut.TeamCreate("Team B", null);
        await sut.TeamDelete(removedId);

        Assert.That(async () => await sut.TeamMemberAdd(removedId, site.Id), Throws.TypeOf<Exception>());
        Assert.That(async () => await sut.TeamMemberAdd(id, site.Id + 1000), Throws.TypeOf<Exception>());
        Assert.That(await DbContext.TeamMembers.CountAsync(), Is.EqualTo(0));
    }

    [Test]
    public async Task SQL_Teams_TeamMemberRemove_DoesMarkMemberAsRemovedAndAllowsReAdd()
    {
        Site site = await testHelpers.CreateSite("Site 1", 11);
        int id = await sut.TeamCreate("Team A", null);
        int memberId = await sut.TeamMemberAdd(id, site.Id);

        bool removed = await sut.TeamMemberRemove(id, site.Id);
        bool removedAgain = await sut.TeamMemberRemove(id, site.Id);
        int newMemberId = await sut.TeamMemberAdd(id, site.Id);

        Assert.That(removed, Is.True);
        Assert.That(removedAgain, Is.False);
        Assert.That(newMemberId, Is.Not.EqualTo(memberId));
        var members = await DbContext.TeamMembers.AsNoTracking().OrderBy(x => x.Id).ToListAsync();
        Assert.That(members.Count, Is.EqualTo(2));
        Assert.That(members[0].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Removed));
        Assert.That(members[1].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Created));
    }

    [Test]
    public async Task SQL_Teams_TeamMemberRead_ReturnsOnlyActiveMembersOfTheTeam()
    {
        Site site1 = await testHelpers.CreateSite("Site 1", 11);
        Site site2 = await testHelpers.CreateSite("Site 2", 12);
        Site site3 = await testHelpers.CreateSite("Site 3", 13);
        int a = await sut.TeamCreate("Team A", null);
        int b = await sut.TeamCreate("Team B", null);
        await sut.TeamMemberAdd(a, site1.Id);
        await sut.TeamMemberAdd(a, site2.Id);
        await sut.TeamMemberAdd(b, site3.Id);
        await sut.TeamMemberRemove(a, site2.Id);

        var members = await sut.TeamMemberRead(a);

        Assert.That(members.Count, Is.EqualTo(1));
        Assert.That(members[0].TeamId, Is.EqualTo(a));
        Assert.That(members[0].SiteId, Is.EqualTo(site1.Id));
        Assert.That(members[0].SiteName, Is.EqualTo("Site 1"));
    }

    [Test]
    public async Task SQL_Teams_TeamApi_LeavesTagsUntouched()
    {
        await sut.TagCreate("Tag1");
        Site site = await testHelpers.CreateSite("Site 1", 11);
        int id = await sut.TeamCreate("Tag1", null);
        await sut.TeamMemberAdd(id, site.Id);
        await sut.TeamDelete(id);

        var tags = await sut.GetAllTags(false);

        Assert.That(tags.Count, Is.EqualTo(1));
        Assert.That(tags[0].Name, Is.EqualTo("Tag1"));
        Assert.That(await DbContext.SiteTags.CountAsync(), Is.EqualTo(0));
    }
}
