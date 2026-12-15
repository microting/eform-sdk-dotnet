using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microting.eForm;
using Microting.eForm.Dto;
using Microting.eForm.Helpers;
using Microting.eForm.Infrastructure;
using Microting.eForm.Infrastructure.Helpers;
using Microting.eForm.Infrastructure.Data.Entities;
using Microting.eForm.Infrastructure.Models;
using Newtonsoft.Json;
using NUnit.Framework;
using Case = Microting.eForm.Infrastructure.Data.Entities.Case;
using CheckList = Microting.eForm.Infrastructure.Data.Entities.CheckList;
using Constants = Microting.eForm.Infrastructure.Constants.Constants;
using Field = Microting.eForm.Infrastructure.Data.Entities.Field;

namespace eFormSDK.Integration.CheckLists.SqlControllerTests;

/// <summary>
/// Fields left out of a case: what SqlController stores, and that CheckRead (both overloads) leaves them out.
/// </summary>
[Parallelizable(ParallelScope.Fixtures)]
[TestFixture]
[SetCulture("")]
public class SqlControllerTestExcludedFields : DbTestFixture
{
    private SqlController sut;
    private Language language;

    public override async Task DoSetup()
    {
        DbContextHelper dbContextHelper = new DbContextHelper(ConnectionString);
        SqlController sql = new SqlController(dbContextHelper);
        await sql.SettingUpdate(Settings.token, "abc1234567890abc1234567890abcdef");
        await sql.SettingUpdate(Settings.firstRunDone, "true");
        await sql.SettingUpdate(Settings.knownSitesDone, "true");

        sut = new SqlController(dbContextHelper);
        sut.StartLog(new CoreBase());
        await new TestHelpers(ConnectionString).GenerateDefaultLanguages();
        language = DbContext.Languages.Single(x => x.LanguageCode == "da");
    }

    // DbTestFixture.ClearDb does not know the two new tables.
    [TearDown]
    public async Task ClearExcludedTables()
    {
        await DbContext.Database.ExecuteSqlRawAsync(
            "TRUNCATE TABLE `CaseExcludedFields`; TRUNCATE TABLE `CaseExcludedFieldVersions`");
    }

    // ---------------------------------------------------------------- Core-level storage

    [Test]
    public async Task CaseExcludeFields_CalledTwice_KeepsExactlyTheLastSet()
    {
        var f = await BuildForm();

        await sut.CaseExcludeFields(f.Case.Id, new[] { f.A.Id, f.B.Id });
        Assert.That(await Excluded(f.Case.Id), Is.EquivalentTo(new[] { f.A.Id, f.B.Id }));

        await sut.CaseExcludeFields(f.Case.Id, new[] { f.B.Id, f.C.Id });
        Assert.That(await Excluded(f.Case.Id), Is.EquivalentTo(new[] { f.B.Id, f.C.Id }));

        await sut.CaseExcludeFields(f.Case.Id, new[] { f.A.Id });
        Assert.That(await Excluded(f.Case.Id), Is.EquivalentTo(new[] { f.A.Id }));

        // A is revived from the removed state, not inserted twice.
        Assert.That(DbContext.CaseExcludedFields.Count(x => x.CaseId == f.Case.Id && x.FieldId == f.A.Id), Is.EqualTo(1));
    }

    [Test]
    public async Task CaseExcludeFields_Group_ExcludesItsChildren()
    {
        var f = await BuildForm();

        await sut.CaseExcludeFields(f.Case.Id, new[] { f.Group.Id });

        Assert.That(await Excluded(f.Case.Id),
            Is.EquivalentTo(new[] { f.Group.Id, f.Child1.Id, f.Child2.Id }));
    }

    [Test]
    public async Task CaseExcludedFieldsRead_OnlyReturnsCasesWithExcludedFields()
    {
        var f = await BuildForm();
        await sut.CaseExcludeFields(f.Case.Id, new[] { f.A.Id });

        var result = await sut.CaseExcludedFieldsRead(new[] { f.Case.Id, f.Case.Id + 1000 });

        Assert.That(result.Keys, Is.EquivalentTo(new[] { f.Case.Id }));
        Assert.That(result[f.Case.Id], Is.EquivalentTo(new[] { f.A.Id }));
    }

    // ---------------------------------------------------------------- CheckRead

    [TestCase(false)]
    [TestCase(true)]
    public async Task CheckRead_WithoutExcludedFields_IsUnchanged(bool byId)
    {
        var f = await BuildForm();
        string before = Serialise(await Read(f.Case, byId));

        // Leaving out nothing, also after leaving something out and taking it back, must read exactly the same.
        await sut.CaseExcludeFields(f.Case.Id, new[] { f.A.Id });
        await sut.CaseExcludeFields(f.Case.Id, Array.Empty<int>());
        string after = Serialise(await Read(f.Case, byId));

        Assert.That(after, Is.EqualTo(before));
        Assert.That(Labels(await Read(f.Case, byId)), Is.EquivalentTo(new[]
            { "A", "B", "C", "Group", "ChildOne", "ChildTwo", "Lonely" }));
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task CheckRead_WithExcludedField_LeavesItOut(bool byId)
    {
        var f = await BuildForm();
        await sut.CaseExcludeFields(f.Case.Id, new[] { f.B.Id });

        var labels = Labels(await Read(f.Case, byId));

        Assert.That(labels, Does.Not.Contain("B"));
        Assert.That(labels, Is.SupersetOf(new[] { "A", "C" }));
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task CheckRead_GroupWithAllChildrenExcluded_LeavesGroupOut(bool byId)
    {
        var f = await BuildForm();
        await sut.CaseExcludeFields(f.Case.Id, new[] { f.Child1.Id, f.Child2.Id });

        var labels = Labels(await Read(f.Case, byId));

        Assert.That(labels, Does.Not.Contain("Group"));
        Assert.That(labels, Does.Not.Contain("ChildOne"));
        Assert.That(labels, Does.Contain("A"));
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task CheckRead_PageEmptiedByExclusion_IsLeftOut(bool byId)
    {
        var f = await BuildForm();
        await sut.CaseExcludeFields(f.Case.Id, new[] { f.Lonely.Id });

        var reply = await Read(f.Case, byId);

        Assert.That(PageLabels(reply), Is.EquivalentTo(new[] { "Page1", "EmptyPage" }));
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task CheckRead_PageAlreadyEmptyInTemplate_IsStillReturned(bool byId)
    {
        var f = await BuildForm();
        await sut.CaseExcludeFields(f.Case.Id, new[] { f.A.Id });

        var reply = await Read(f.Case, byId);

        Assert.That(PageLabels(reply), Does.Contain("EmptyPage"));
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task CheckRead_ExcludedField_CreatesNoFieldValueRow(bool byId)
    {
        var f = await BuildForm();
        await sut.CaseExcludeFields(f.Case.Id, new[] { f.B.Id });

        await Read(f.Case, byId);

        Assert.That(DbContext.FieldValues.Count(x => x.FieldId == f.B.Id), Is.EqualTo(0));
        Assert.That(DbContext.FieldValues.Count(x => x.FieldId == f.A.Id), Is.EqualTo(1));
    }

    // ---------------------------------------------------------------- schema

    // HasPendingModelChanges() cannot be used: the snapshot predates EF 11's datetime(6) mapping, so it reports
    // changes for ~168 existing columns that this migration deliberately leaves alone. Check what the migration
    // promises instead.
    [Test]
    public async Task Migration_AddsNullableFrequencyColumnsAndTheUniqueIndex()
    {
        var columns = await DbContext.Database.SqlQueryRaw<string>(
            "SELECT CONCAT(TABLE_NAME, '.', COLUMN_NAME, ':', IS_NULLABLE) AS `Value` FROM information_schema.COLUMNS " +
            "WHERE TABLE_SCHEMA = DATABASE() AND COLUMN_NAME IN ('FrequencyUnit', 'FrequencyEvery') " +
            "AND TABLE_NAME IN ('Fields', 'FieldVersions')").ToListAsync();
        Assert.That(columns, Is.EquivalentTo(new[]
        {
            "Fields.FrequencyUnit:YES", "Fields.FrequencyEvery:YES",
            "FieldVersions.FrequencyUnit:YES", "FieldVersions.FrequencyEvery:YES"
        }));

        var uniqueIndexes = await DbContext.Database.SqlQueryRaw<string>(
            "SELECT INDEX_NAME AS `Value` FROM information_schema.STATISTICS WHERE TABLE_SCHEMA = DATABASE() " +
            "AND TABLE_NAME = 'CaseExcludedFields' AND NON_UNIQUE = 0 AND INDEX_NAME <> 'PRIMARY' " +
            "GROUP BY INDEX_NAME HAVING COUNT(*) = 2").ToListAsync();
        Assert.That(uniqueIndexes, Is.EquivalentTo(new[] { "IX_CaseExcludedFields_CaseId_FieldId" }));
    }

    // ---------------------------------------------------------------- helpers

    private async Task<HashSet<int>> Excluded(int caseId)
    {
        var all = await sut.CaseExcludedFieldsRead(new[] { caseId });
        return all.TryGetValue(caseId, out var ids) ? ids : new HashSet<int>();
    }

    private Task<ReplyElement> Read(Case aCase, bool byId) =>
        byId
            ? sut.CheckRead(aCase.Id, language)
            : sut.CheckRead((int)aCase.MicrotingUid, (int)aCase.MicrotingCheckUid, language);

    private static string Serialise(ReplyElement reply) => JsonConvert.SerializeObject(reply,
        new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All, Formatting = Formatting.Indented });

    private static List<string> Labels(ReplyElement reply)
    {
        var labels = new List<string>();
        foreach (var element in Pages(reply.ElementList))
        {
            Collect(element.DataItemList, labels);
        }

        return labels;
    }

    private static void Collect(IEnumerable<DataItem> items, List<string> labels)
    {
        foreach (var item in items)
        {
            if (item is FieldContainer container)
            {
                labels.Add(container.Label);
                Collect(container.DataItemList, labels);
            }
            else
            {
                labels.Add(((Microting.eForm.Infrastructure.Models.Field)item).Label);
            }
        }
    }

    private static List<string> PageLabels(ReplyElement reply) => Pages(reply.ElementList).Select(x => x.Label).ToList();

    private static IEnumerable<Microting.eForm.Infrastructure.Models.CheckListValue> Pages(IEnumerable<Element> elements)
    {
        foreach (var element in elements)
        {
            if (element is GroupElement group)
            {
                foreach (var page in Pages(group.ElementList)) yield return page;
            }
            else
            {
                yield return (Microting.eForm.Infrastructure.Models.CheckListValue)element;
            }
        }
    }

    private class Form
    {
        public Case Case;
        public Field A, B, C, Group, Child1, Child2, Lonely;
    }

    // Template -> Page1 (A, B, C, Group{ChildOne, ChildTwo}), LonelyPage (Lonely), EmptyPage (no fields)
    private async Task<Form> BuildForm()
    {
        var template = await NewCheckList("Template", null, 1);
        var page1 = await NewCheckList("Page1", template.Id, 1);
        var lonelyPage = await NewCheckList("LonelyPage", template.Id, 2);
        await NewCheckList("EmptyPage", template.Id, 3);

        var f = new Form
        {
            A = await NewField(page1, Constants.FieldTypes.Text, "A", 1, null),
            B = await NewField(page1, Constants.FieldTypes.Text, "B", 2, null),
            C = await NewField(page1, Constants.FieldTypes.Number, "C", 3, null),
            Group = await NewField(page1, Constants.FieldTypes.FieldGroup, "Group", 4, null)
        };
        f.Child1 = await NewField(page1, Constants.FieldTypes.Text, "ChildOne", 1, f.Group);
        f.Child2 = await NewField(page1, Constants.FieldTypes.Number, "ChildTwo", 2, f.Group);
        f.Lonely = await NewField(lonelyPage, Constants.FieldTypes.Text, "Lonely", 1, null);

        var helpers = new TestHelpers(ConnectionString);
        var worker = await helpers.CreateWorker("worker@example.com", "Arne", "Jensen", 21);
        var site = await helpers.CreateSite("SiteName", 88);
        var unit = await helpers.CreateUnit(48, 49, site, 348);
        f.Case = new Case
        {
            CaseUid = "caseUId", CheckListId = template.Id, Custom = "custom",
            DoneAt = new DateTime(2020, 1, 2), DoneAtUserModifiable = new DateTime(2020, 1, 2),
            WorkerId = worker.Id, MicrotingCheckUid = 111, MicrotingUid = 222, SiteId = site.Id, Status = 66,
            Type = "caseType", UnitId = unit.Id
        };
        await f.Case.Create(DbContext);
        return f;
    }

    private async Task<CheckList> NewCheckList(string label, int? parentId, int displayIndex)
    {
        var cl = new CheckList
        {
            CaseType = "CheckList", DisplayIndex = displayIndex, Repeated = 1, ParentId = parentId,
            FolderName = parentId == null ? "FolderName" : null
        };
        await cl.Create(DbContext);
        await new CheckListTranslation
            { CheckListId = cl.Id, LanguageId = language.Id, Text = label, Description = label + " description" }
            .Create(DbContext);
        return cl;
    }

    private async Task<Field> NewField(CheckList page, string type, string label, int displayIndex, Field parent)
    {
        var fieldType = await DbContext.FieldTypes.AsNoTracking().FirstAsync(x => x.Type == type);
        var field = new Field
        {
            FieldTypeId = fieldType.Id, CheckListId = page.Id, ParentFieldId = parent?.Id,
            DisplayIndex = displayIndex, Label = label, Description = label + " description", Color = "ffffff",
            Mandatory = 0, ReadOnly = 0, DefaultValue = "", Custom = "custom"
        };
        await field.Create(DbContext);
        await new FieldTranslation
            { FieldId = field.Id, LanguageId = language.Id, Text = label, Description = field.Description }
            .Create(DbContext);
        return field;
    }
}
