using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Microting.eForm;
using Microting.eForm.Dto;
using Microting.eForm.Helpers;
using Microting.eForm.Infrastructure;

using Microting.eForm.Infrastructure.Data.Entities;
using Microting.eForm.Infrastructure.Helpers;
using Microting.eForm.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using NUnit.Framework;
using Case = Microting.eForm.Infrastructure.Data.Entities.Case;
using Constants = Microting.eForm.Infrastructure.Constants.Constants;
using CheckList = Microting.eForm.Infrastructure.Data.Entities.CheckList;
using Field = Microting.eForm.Infrastructure.Data.Entities.Field;
using FieldValue = Microting.eForm.Infrastructure.Data.Entities.FieldValue;
using UploadedData = Microting.eForm.Infrastructure.Data.Entities.UploadedData;

namespace eFormSDK.Integration.CheckLists.SqlControllerTests;

/// <summary>
/// Records what SqlController.CheckRead returns today, for both overloads, so that a later change to how a
/// form is read can prove it changed nothing for forms that do not use the new behaviour.
/// Every test asserts what the code does today, also where that looks wrong (such cases carry a "SUSPECT" comment).
///
/// Already pinned elsewhere and therefore not repeated here:
///  - SqlControllerTestReplyElementy.SQL_Check_CheckRead_ReturnsReplyElement pins the field mapping of the
///    by-uids overload for comment/number fields (colour, display index, description, barcode, ...).
///
/// The two whole-form tests compare the full returned object, serialised with runtime type names, against the JSON
/// files in Recordings/. Database ids are replaced by stable names. To rewrite a recording after an intended
/// change run with the environment variable SDK_REWRITE_RECORDINGS=1 and review the diff.
/// </summary>
[Parallelizable(ParallelScope.Fixtures)]
[TestFixture]
[SetCulture("")]
public class SqlControllerTestCheckReadRecorded : DbTestFixture
{
    private SqlController sut;
    private Language language;

    // Fixed instants, so nothing depends on the clock, weekday or time zone of the machine. The language of the
    // machine matters too: StartDateString/EndDateString use ':' in their format, which the current culture turns
    // into its own time separator (da-DK gives "00.00.00"). [SetCulture("")] on the class pins the invariant
    // culture, and the current culture flows through async code, so the reads see it as well.
    private static readonly DateTime FixedTime = new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Unspecified);
    private static readonly DateTime OtherTime = new DateTime(2019, 6, 7, 8, 9, 10, DateTimeKind.Unspecified);

    public override async Task DoSetup()
    {
        DbContextHelper dbContextHelper = new DbContextHelper(ConnectionString);
        SqlController sql = new SqlController(dbContextHelper);
        await sql.SettingUpdate(Settings.token, "abc1234567890abc1234567890abcdef");
        await sql.SettingUpdate(Settings.firstRunDone, "true");
        await sql.SettingUpdate(Settings.knownSitesDone, "true");

        sut = new SqlController(dbContextHelper);
        sut.StartLog(new CoreBase());
        var testHelpers = new TestHelpers(ConnectionString);
        await testHelpers.GenerateDefaultLanguages();
        language = DbContext.Languages.Single(x => x.LanguageCode == "da");
    }

    // ---------------------------------------------------------------- whole form

    // The by-uids and by-id recordings (here and for the extra values) are identical today but kept as separate
    // files: each one proves its own overload, so a change that makes only one of them differ shows up in that one.

    [Test]
    public async Task CheckRead_ByUids_WholeForm_MatchesTheRecording()
    {
        var b = await BuildWholeForm();
        var result = await sut.CheckRead((int)b.TheCase.MicrotingUid, (int)b.TheCase.MicrotingCheckUid, language);
        await AssertMatchesRecording(result, b, "CheckRead_ByUids_WholeForm.json");
    }

    [Test]
    public async Task CheckRead_ById_WholeForm_MatchesTheRecording()
    {
        var b = await BuildWholeForm();
        var result = await sut.CheckRead(b.TheCase.Id, language);
        await AssertMatchesRecording(result, b, "CheckRead_ById_WholeForm.json");
    }

    // ---------------------------------------------------------------- removed page

    [Test]
    public async Task CheckRead_RemovedPage_ByUidsReturnsIt_ByIdLeavesItOut()
    {
        var b = new FormBuilder(DbContext, language);
        var template = await b.Template("T");
        var page1 = await b.Page(template, "Page1", 1);
        var page2 = await b.Page(template, "Page2", 2);
        await b.Field(page1, Constants.FieldTypes.Text, "Text1", 1);
        await b.Field(page2, Constants.FieldTypes.Text, "Text2", 1);
        var aCase = await b.Case(template);
        await b.Remove(page2);

        var byUids = await sut.CheckRead((int)aCase.MicrotingUid, (int)aCase.MicrotingCheckUid, language);
        var byId = await sut.CheckRead(aCase.Id, language);

        // SUSPECT: the by-uids overload has no WorkflowState filter on the pages, the by-id overload has.
        // A removed page is therefore still shown (with its fields) when read by uids.
        Assert.That(Outline(byUids), Is.EqualTo(new[]
        {
            "Page Page1", "  Field Text1 values=1", "Page Page2", "  Field Text2 values=1"
        }));
        Assert.That(Outline(byId), Is.EqualTo(new[] { "Page Page1", "  Field Text1 values=1" }));
    }

    // ---------------------------------------------------------------- page without fields

    [TestCase(false)]
    [TestCase(true)]
    public async Task CheckRead_PageWithoutFields_IsReturned(bool byId)
    {
        var b = new FormBuilder(DbContext, language);
        var template = await b.Template("T");
        var page1 = await b.Page(template, "Page1", 1);
        await b.Page(template, "EmptyPage", 2);
        await b.Field(page1, Constants.FieldTypes.Text, "Text1", 1);
        var aCase = await b.Case(template);

        var result = await Read(aCase, byId);

        Assert.That(Outline(result), Is.EqualTo(new[] { "Page Page1", "  Field Text1 values=1", "Page EmptyPage" }));
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task CheckRead_PageWhoseFieldsAreAllRemoved_IsReturnedEmpty(bool byId)
    {
        var b = new FormBuilder(DbContext, language);
        var template = await b.Template("T");
        var page1 = await b.Page(template, "Page1", 1);
        var page2 = await b.Page(template, "AllRemoved", 2);
        await b.Field(page1, Constants.FieldTypes.Text, "Text1", 1);
        var removed = await b.Field(page2, Constants.FieldTypes.Text, "RemovedOnly", 1);
        var aCase = await b.Case(template);
        await b.Remove(removed);

        var result = await Read(aCase, byId);

        // NOTE: same result as a page that never had fields. No value row is made for the removed field either.
        Assert.That(Outline(result), Is.EqualTo(new[] { "Page Page1", "  Field Text1 values=1", "Page AllRemoved" }));
        Assert.That(await DbContext.FieldValues.CountAsync(x => x.FieldId == removed.Id), Is.EqualTo(0));
    }

    // ---------------------------------------------------------------- removed field

    [TestCase(false)]
    [TestCase(true)]
    public async Task CheckRead_RemovedField_IsLeftOut(bool byId)
    {
        var b = new FormBuilder(DbContext, language);
        var template = await b.Template("T");
        var page1 = await b.Page(template, "Page1", 1);
        await b.Field(page1, Constants.FieldTypes.Text, "Kept", 1);
        var removed = await b.Field(page1, Constants.FieldTypes.Text, "RemovedTop", 2);
        var group = await b.Field(page1, Constants.FieldTypes.FieldGroup, "Group", 3);
        await b.Field(page1, Constants.FieldTypes.Text, "ChildKept", 1, group);
        var removedChild = await b.Field(page1, Constants.FieldTypes.Text, "RemovedChild", 2, group);
        var aCase = await b.Case(template);
        await b.Remove(removed);
        await b.Remove(removedChild);

        var result = await Read(aCase, byId);

        Assert.That(Outline(result), Is.EqualTo(new[]
        {
            "Page Page1", "  Field Kept values=1", "  Group Group", "    Field ChildKept values=1"
        }));
    }

    // ---------------------------------------------------------------- unanswered field

    [TestCase(false)]
    [TestCase(true)]
    public async Task CheckRead_UnansweredField_CreatesOneEmptyValueRow(bool byId)
    {
        var b = new FormBuilder(DbContext, language);
        var template = await b.Template("T");
        var page1 = await b.Page(template, "Page1", 1);
        var text = await b.Field(page1, Constants.FieldTypes.Text, "Unanswered", 1);
        var aCase = await b.Case(template);
        Assert.That(await DbContext.FieldValues.CountAsync(x => x.FieldId == text.Id), Is.EqualTo(0));

        var first = await Read(aCase, byId);
        var rowsAfterFirst = await DbContext.FieldValues.AsNoTracking().Where(x => x.FieldId == text.Id).ToListAsync();
        var second = await Read(aCase, byId);
        var rowsAfterSecond = await DbContext.FieldValues.AsNoTracking().Where(x => x.FieldId == text.Id).ToListAsync();

        Assert.That(rowsAfterFirst, Has.Count.EqualTo(1));
        Assert.That(rowsAfterFirst[0].Value, Is.Null);
        Assert.That(rowsAfterFirst[0].CaseId, Is.EqualTo(aCase.Id));
        Assert.That(rowsAfterFirst[0].DoneAt, Is.EqualTo(FixedTime));
        Assert.That(rowsAfterFirst[0].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Created));
        Assert.That(rowsAfterSecond.Select(x => x.Id), Is.EqualTo(rowsAfterFirst.Select(x => x.Id)));
        Assert.That(Outline(first), Is.EqualTo(new[] { "Page Page1", "  Field Unanswered values=1" }));
        Assert.That(Outline(second), Is.EqualTo(Outline(first)));
    }

    // ---------------------------------------------------------------- removed value row

    [TestCase(false)]
    [TestCase(true)]
    public async Task CheckRead_FieldWhoseOnlyValueRowIsRemoved_ReadingRevivesTheRow(bool byId)
    {
        var b = new FormBuilder(DbContext, language);
        var template = await b.Template("T");
        var page1 = await b.Page(template, "Page1", 1);
        var text = await b.Field(page1, Constants.FieldTypes.Text, "Text1", 1);
        var aCase = await b.Case(template);
        // The row has its own date, different from the case's, so "kept" can be told from "overwritten".
        var row = await b.Answer(aCase, page1, text, "kept", OtherTime);
        await b.Remove(row);

        var result = await Read(aCase, byId);

        // NOTE: a read does not create a second row, it flips the removed row back to created and keeps its value
        // and its own DoneAt (not the case's).
        var rows = await DbContext.FieldValues.AsNoTracking().Where(x => x.FieldId == text.Id).ToListAsync();
        Assert.That(rows, Has.Count.EqualTo(1));
        Assert.That(rows[0].Id, Is.EqualTo(row.Id));
        Assert.That(rows[0].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Created));
        Assert.That(rows[0].Value, Is.EqualTo("kept"));
        Assert.That(rows[0].DoneAt, Is.EqualTo(OtherTime));
        Assert.That(rows[0].Date, Is.EqualTo(OtherTime));
        var field = (Microting.eForm.Infrastructure.Models.Field)
            ((Microting.eForm.Infrastructure.Models.CheckListValue)result.ElementList.Single()).DataItemList.Single();
        Assert.That(field.FieldValues.Select(x => x.Value), Is.EqualTo(new[] { "kept" }));
        Assert.That(field.FieldValues.Select(x => x.DateOfDoing), Is.EqualTo(new[] { OtherTime }));
    }

    // ---------------------------------------------------------------- group with only removed children

    [TestCase(false)]
    [TestCase(true)]
    public async Task CheckRead_GroupWithOnlyRemovedChildren_IsReturnedEmpty(bool byId)
    {
        var b = new FormBuilder(DbContext, language);
        var template = await b.Template("T");
        var page1 = await b.Page(template, "Page1", 1);
        var group = await b.Field(page1, Constants.FieldTypes.FieldGroup, "Group", 1);
        var child1 = await b.Field(page1, Constants.FieldTypes.Text, "Child1", 1, group);
        var child2 = await b.Field(page1, Constants.FieldTypes.Text, "Child2", 2, group);
        var aCase = await b.Case(template);
        await b.Remove(child1);
        await b.Remove(child2);

        var result = await Read(aCase, byId);

        Assert.That(Outline(result), Is.EqualTo(new[] { "Page Page1", "  Group Group" }));
    }

    // ---------------------------------------------------------------- display index

    [TestCase(false)]
    [TestCase(true)]
    public async Task CheckRead_FieldsAndPages_FollowDisplayIndex(bool byId)
    {
        // Everything is inserted in the opposite order of its DisplayIndex.
        var b = new FormBuilder(DbContext, language);
        var template = await b.Template("T");
        var pageB = await b.Page(template, "PageB", 2);
        var pageA = await b.Page(template, "PageA", 1);
        await b.Field(pageA, Constants.FieldTypes.Text, "A3", 3);
        var group = await b.Field(pageA, Constants.FieldTypes.FieldGroup, "A2", 2);
        await b.Field(pageA, Constants.FieldTypes.Text, "A2b", 2, group);
        await b.Field(pageA, Constants.FieldTypes.Text, "A2a", 1, group);
        await b.Field(pageA, Constants.FieldTypes.Text, "A1", 1);
        await b.Field(pageB, Constants.FieldTypes.Text, "B2", 2);
        await b.Field(pageB, Constants.FieldTypes.Text, "B1", 1);
        var aCase = await b.Case(template);

        var result = await Read(aCase, byId);

        Assert.That(Outline(result), Is.EqualTo(new[]
        {
            "Page PageA", "  Field A1 values=1", "  Group A2", "    Field A2a values=1", "    Field A2b values=1",
            "  Field A3 values=1", "Page PageB", "  Field B1 values=1", "  Field B2 values=1"
        }));
    }

    // ---------------------------------------------------------------- pages with child pages

    [TestCase(false)]
    [TestCase(true)]
    public async Task CheckRead_PageWithChildPages_IsAGroupElementOfItsLiveChildren(bool byId)
    {
        var b = new FormBuilder(DbContext, language);
        var template = await b.Template("T");
        var group = await b.Page(template, "Group", 1);
        var childA = await b.Page(group, "ChildA", 1);
        var childRemoved = await b.Page(group, "ChildRemoved", 2);
        var childB = await b.Page(group, "ChildB", 3);
        var plain = await b.Page(template, "Plain", 2);
        var onlyRemoved = await b.Page(template, "OnlyRemovedChild", 3);
        var gone = await b.Page(onlyRemoved, "Gone", 1);
        await b.Field(childA, Constants.FieldTypes.Text, "A1", 1);
        await b.Field(childRemoved, Constants.FieldTypes.Text, "R1", 1);
        await b.Field(childB, Constants.FieldTypes.Text, "B1", 1);
        await b.Field(plain, Constants.FieldTypes.Text, "P1", 1);
        var aCase = await b.Case(template);
        await b.Remove(childRemoved);
        await b.Remove(gone);

        var result = await Read(aCase, byId);

        // NOTE: whether a page is a group is decided by "has any child page", removed ones included, so a page whose
        // only child page is removed is still returned as an (empty) GroupElement. The removed child page of
        // "Group" is left out by both overloads (the filter inside SubChecks), also by-uids.
        Assert.That(Outline(result), Is.EqualTo(new[]
        {
            "PageGroup Group", "  Page ChildA", "    Field A1 values=1", "  Page ChildB", "    Field B1 values=1",
            "Page Plain", "  Field P1 values=1", "PageGroup OnlyRemovedChild"
        }));
    }

    // ---------------------------------------------------------------- extra values

    [TestCase(false, "CheckRead_ByUids_ExtraFieldValues.json")]
    [TestCase(true, "CheckRead_ById_ExtraFieldValues.json")]
    public async Task CheckRead_ExtraFieldValues_MatchTheRecording(bool byId, string recording)
    {
        var b = new FormBuilder(DbContext, language);
        var template = await b.Template("Template");
        var page1 = await b.Page(template, "Page1", 1);
        var text = await b.Field(page1, Constants.FieldTypes.Text, "Text", 1);
        var aCase = await b.Case(template);
        await b.Answer(aCase, page1, text, "hello");
        var picture = await b.Upload("Upload of picture", "picture.jpg");
        var recordingUpload = await b.Upload("Upload of audio", "audio.mp3");
        await b.Extra(aCase, page1, "comment", "A comment", null);
        await b.Extra(aCase, page1, "picture", "", picture);
        await b.Extra(aCase, page1, "audio", "", recordingUpload);

        var result = await Read(aCase, byId);

        // NOTE: the extra values are rebuilt from the ExtraFieldValue rows with only the position, text and file
        // set, so in the recording they have Id 0, FieldId 0 and null FieldType, Label and ValueReadable (the 0s are
        // "never set", not database ids). A picture and an audio file are told apart only by the list they land in.
        await AssertMatchesRecording(result, b, recording);
    }

    // ---------------------------------------------------------------- helpers

    private Task<ReplyElement> Read(Case aCase, bool byId) =>
        byId
            ? sut.CheckRead(aCase.Id, language)
            : sut.CheckRead((int)aCase.MicrotingUid, (int)aCase.MicrotingCheckUid, language);

    /// <summary>A short, order-preserving outline of the returned tree (labels and value counts only).</summary>
    private static List<string> Outline(ReplyElement reply)
    {
        var lines = new List<string>();
        OutlineElements(reply.ElementList, "", lines);
        return lines;
    }

    private static void OutlineElements(IEnumerable<Element> elements, string indent, List<string> lines)
    {
        foreach (var element in elements)
        {
            if (element is GroupElement group)
            {
                lines.Add(indent + "PageGroup " + group.Label);
                OutlineElements(group.ElementList, indent + "  ", lines);
            }
            else
            {
                var page = (Microting.eForm.Infrastructure.Models.CheckListValue)element;
                lines.Add(indent + "Page " + page.Label);
                OutlineItems(page.DataItemList, indent + "  ", lines);
            }
        }
    }

    private static void OutlineItems(IEnumerable<DataItem> items, string indent, List<string> lines)
    {
        foreach (var item in items)
        {
            if (item is FieldContainer container)
            {
                lines.Add(indent + "Group " + container.Label);
                OutlineItems(container.DataItemList, indent + "  ", lines);
            }
            else
            {
                var field = (Microting.eForm.Infrastructure.Models.Field)item;
                lines.Add(indent + "Field " + field.Label + " values=" + field.FieldValues.Count);
            }
        }
    }

    private async Task<FormBuilder> BuildWholeForm()
    {
        // SUSPECT: every Field in the recording has "DisplayOrder": 0 although the fields are created with
        // DisplayIndex 1, 2, 3. DbFieldToField never sets it; only the FieldValue rows carry the field's DisplayIndex.
        // The FieldContainer (the group) is different: it is built in SubChecks with the real DisplayIndex, so it
        // has 3. The order of the items is right, the number on the plain fields is not.
        var b = new FormBuilder(DbContext, language);
        var template = await b.Template("Template");
        var page1 = await b.Page(template, "Page1", 1);
        var page2 = await b.Page(template, "Page2", 2);

        // Page1: text, number (unit, min, max), field group with two children
        var text = await b.Field(page1, Constants.FieldTypes.Text, "Text", 1, null, f =>
        {
            f.Mandatory = 1;
            f.MaxLength = 50;
            f.DefaultValue = "default text";
            f.Color = "e2f4fb";
            f.Description = "Text description";
        });
        // NOTE: UnitName, MinValue, MaxValue and DecimalCount are set here but are NOT pinned: DbFieldToField never
        // copies them to the Field model, so they are not in the recording and changing them changes nothing.
        var number = await b.Field(page1, Constants.FieldTypes.Number, "Number", 2, null, f =>
        {
            f.UnitName = "kg";
            f.MinValue = "1";
            f.MaxValue = "99";
            f.DecimalCount = 2;
            f.Description = "Number description";
        });
        var group = await b.Field(page1, Constants.FieldTypes.FieldGroup, "Group", 3, null, f =>
        {
            f.Color = "f0f8db";
            f.Description = "Group description";
        });
        var childText = await b.Field(page1, Constants.FieldTypes.Text, "ChildText", 1, group);
        var childNumber = await b.Field(page1, Constants.FieldTypes.Number, "ChildNumber", 2, group,
            f => f.UnitName = "m");

        // Page2: checkbox, single select with two options
        var checkbox = await b.Field(page2, Constants.FieldTypes.CheckBox, "Checkbox", 1, null,
            f => f.DefaultValue = "false");
        // SUSPECT: both options come back with "Selected": false although "2" is answered. The field-level list is
        // built in DbFieldToField without ever setting Selected, and the per-answer list in ReadFieldValue passes the
        // literal false to the KeyValuePair constructor. The answer is only in the FieldValue's Value ("2") and
        // ValueReadable ("Option two"), never in Selected.
        var select = await b.Field(page2, Constants.FieldTypes.SingleSelect, "Select", 2);
        // NOTE: the options are read without an ORDER BY (DbFieldToField and ReadFieldValue), so their order in the
        // recording is the order the database happens to return them, which for these two rows is insertion order.
        await b.Option(select, "1", "Option one");
        await b.Option(select, "2", "Option two");

        var aCase = await b.Case(template);
        await b.Answer(aCase, page1, text, "hello");
        await b.Answer(aCase, page1, number, "12,5");
        await b.Answer(aCase, page1, childNumber, "3");
        // childText is left unanswered on purpose: reading creates its empty value row
        await b.Answer(aCase, page2, checkbox, "true");
        await b.Answer(aCase, page2, select, "2");
        await b.CheckListStatus(aCase, page1, "completed");
        return b;
    }

    private async Task AssertMatchesRecording(ReplyElement result, FormBuilder b, string fileName)
    {
        await b.NameFieldValues();
        var actual = Recording.Serialise(result, b.Names);
        var path = Path.Combine(Path.GetDirectoryName(SourceFile())!, "Recordings", fileName);
        if (Environment.GetEnvironmentVariable("SDK_REWRITE_RECORDINGS") == "1")
        {
            File.WriteAllText(path, actual);
        }

        Assert.That(File.Exists(path), Is.True, "Recording missing: " + path);
        Assert.That(actual, Is.EqualTo(File.ReadAllText(path)));
    }

    private static string SourceFile([CallerFilePath] string path = "") => path;

    // ---------------------------------------------------------------- recording support

    private class Names
    {
        public readonly Dictionary<int, string> CheckLists = new();
        public readonly Dictionary<int, string> Fields = new();
        public readonly Dictionary<int, string> FieldValues = new();
        public readonly Dictionary<int, string> Units = new();
        public readonly Dictionary<int, string> Workers = new();
        public readonly Dictionary<int, string> Uploads = new();
    }

    private static class Recording
    {
        private class SimpleNameBinder : ISerializationBinder
        {
            public Type BindToType(string assemblyName, string typeName) => throw new NotSupportedException();

            public void BindToName(Type serializedType, out string assemblyName, out string typeName)
            {
                assemblyName = null;
                typeName = serializedType.Name;
            }
        }

        public static string Serialise(ReplyElement reply, Names names)
        {
            var settings = new JsonSerializerSettings
            {
                // "$type" on every object: the runtime type of each Element and DataItem is part of the recording.
                TypeNameHandling = TypeNameHandling.Objects,
                SerializationBinder = new SimpleNameBinder(),
                DateTimeZoneHandling = DateTimeZoneHandling.Unspecified,
                Formatting = Formatting.Indented,
                NullValueHandling = NullValueHandling.Include
            };
            var json = JToken.Parse(JsonConvert.SerializeObject(reply, settings));
            Rename(json, names);
            return json.ToString(Formatting.Indented) + "\n";
        }

        // Which property holds which kind of database id, by runtime type name. An unlisted id fails loudly.
        private static void Rename(JToken node, Names names)
        {
            if (node is JObject obj)
            {
                var type = (string)obj["$type"];
                foreach (var prop in obj.Properties().ToList())
                {
                    var key = type + "." + prop.Name;
                    switch (key)
                    {
                        case "ReplyElement.Id":
                        case "CheckListValue.Id":
                        case "DataElement.Id":
                        case "GroupElement.Id":
                            prop.Value = Lookup(names.CheckLists, prop.Value, key);
                            continue;
                        case "Field.Id":
                        case "FieldContainer.Id":
                        case "FieldValue.FieldId":
                            prop.Value = Lookup(names.Fields, prop.Value, key);
                            continue;
                        case "FieldValue.Id":
                            prop.Value = Lookup(names.FieldValues, prop.Value, key);
                            continue;
                        case "UploadedData.Id":
                            prop.Value = Lookup(names.Uploads, prop.Value, key);
                            continue;
                        case "ReplyElement.UnitId":
                            prop.Value = Lookup(names.Units, prop.Value, key);
                            continue;
                        case "ReplyElement.DoneById":
                            prop.Value = Lookup(names.Workers, prop.Value, key);
                            continue;
                    }

                    Rename(prop.Value, names);
                }
            }
            else if (node is JArray arr)
            {
                foreach (var item in arr) Rename(item, names);
            }
        }

        private static JToken Lookup(Dictionary<int, string> map, JToken value, string key)
        {
            var id = (int)value;
            // 0 is "never set", not a database id: the extra values (comment, picture, audio) are built without
            // an Id or FieldId, so they carry the default 0.
            if (id == 0) return 0;
            if (!map.TryGetValue(id, out var name))
                throw new InvalidOperationException($"No stable name for {key} = {id}");
            return name;
        }
    }

    /// <summary>
    /// Creates forms straight in the database, with fixed values, without the sleeps of TestHelpers.CreateField,
    /// and names every id it hands out so recordings never contain a database id.
    /// </summary>
    private class FormBuilder
    {
        private readonly MicrotingDbContext _db;
        private readonly Language _language;

        public readonly Names Names = new();
        public Case TheCase { get; private set; }

        public FormBuilder(MicrotingDbContext db, Language language)
        {
            _db = db;
            _language = language;
        }

        public Task<CheckList> Template(string label) => NewCheckList(label, null, 1);

        public Task<CheckList> Page(CheckList parent, string label, int displayIndex) =>
            NewCheckList(label, parent.Id, displayIndex);

        private async Task<CheckList> NewCheckList(string label, int? parentId, int displayIndex)
        {
            var cl = new CheckList
            {
                CaseType = "CheckList", DisplayIndex = displayIndex, Repeated = 1, ParentId = parentId,
                FolderName = parentId == null ? "FolderName" : null
            };
            await cl.Create(_db);
            await new CheckListTranslation
                { CheckListId = cl.Id, LanguageId = _language.Id, Text = label, Description = label + " description" }
                .Create(_db);
            Names.CheckLists[cl.Id] = label;
            return cl;
        }

        public async Task<Field> Field(CheckList page, string type, string label, int displayIndex,
            Field parent = null, Action<Field> configure = null)
        {
            var fieldType = await _db.FieldTypes.AsNoTracking().FirstAsync(x => x.Type == type);
            var field = new Field
            {
                FieldTypeId = fieldType.Id, CheckListId = page.Id, ParentFieldId = parent?.Id,
                DisplayIndex = displayIndex, Label = label, Description = label + " description", Color = "ffffff",
                Mandatory = 0, ReadOnly = 0, DefaultValue = "", Custom = "custom"
            };
            configure?.Invoke(field);
            await field.Create(_db);
            await new FieldTranslation
                { FieldId = field.Id, LanguageId = _language.Id, Text = label, Description = field.Description }
                .Create(_db);
            Names.Fields[field.Id] = label;
            return field;
        }

        /// <summary>The option's display order is its key.</summary>
        public async Task Option(Field field, string key, string text)
        {
            var option = new FieldOption { FieldId = field.Id, Key = key, DisplayOrder = key };
            await option.Create(_db);
            await new FieldOptionTranslation { FieldOptionId = option.Id, LanguageId = _language.Id, Text = text }
                .Create(_db);
        }

        public async Task<Case> Case(CheckList template)
        {
            var helpers = new TestHelpers(_db.Database.GetConnectionString());
            var worker = await helpers.CreateWorker("worker@example.com", "Arne", "Jensen", 21);
            var site = await helpers.CreateSite("SiteName", 88);
            var unit = await helpers.CreateUnit(48, 49, site, 348);
            var aCase = new Case
            {
                CaseUid = "caseUId", CheckListId = template.Id, Custom = "custom", DoneAt = FixedTime,
                DoneAtUserModifiable = FixedTime, WorkerId = worker.Id, MicrotingCheckUid = 111, MicrotingUid = 222,
                SiteId = site.Id, Status = 66, Type = "caseType", UnitId = unit.Id
            };
            await aCase.Create(_db);
            Names.Units[unit.Id] = "Unit";
            Names.Workers[worker.Id] = "Worker";
            TheCase = aCase;
            return aCase;
        }

        public async Task<FieldValue> Answer(Case aCase, CheckList page, Field field, string value,
            DateTime? doneAt = null)
        {
            var row = new FieldValue
            {
                CaseId = aCase.Id, CheckListId = page.Id, FieldId = field.Id, Value = value,
                DoneAt = doneAt ?? FixedTime, Date = doneAt ?? FixedTime, WorkerId = aCase.WorkerId
            };
            await row.Create(_db);
            return row;
        }

        public async Task CheckListStatus(Case aCase, CheckList page, string status)
        {
            await new Microting.eForm.Infrastructure.Data.Entities.CheckListValue
                { CaseId = aCase.Id, CheckListId = page.Id, Status = status }.Create(_db);
        }

        public async Task<UploadedData> Upload(string name, string fileName)
        {
            var upload = new UploadedData
            {
                Checksum = "checksum-" + fileName, CurrentFile = fileName, Extension = Path.GetExtension(fileName),
                FileLocation = "/data/" + fileName, FileName = fileName, UploaderId = 7, UploaderType = "app"
            };
            await upload.Create(_db);
            Names.Uploads[upload.Id] = name;
            return upload;
        }

        /// <param name="fieldType">"comment", "picture" or "audio"; names the extra value kind SubChecks switches on.</param>
        public async Task Extra(Case aCase, CheckList page, string fieldType, string value, UploadedData upload)
        {
            var type = await _db.FieldTypes.AsNoTracking()
                .FirstAsync(x => x.Type == char.ToUpper(fieldType[0]) + fieldType.Substring(1));
            await new ExtraFieldValue
            {
                CaseId = aCase.Id, CheckListId = page.Id, FieldType = fieldType, FieldTypeId = type.Id, Value = value,
                UploadedDataId = upload?.Id, DoneAt = FixedTime, Date = FixedTime, WorkerId = aCase.WorkerId,
                Latitude = "55.1", Longitude = "10.2", Altitude = "5", Heading = "90", Accuracy = "3"
            }.Create(_db);
        }

        /// <summary>Soft-removes a row, the way the SDK does.</summary>
        public async Task Remove(PnBase entity)
        {
            entity.WorkflowState = Constants.WorkflowStates.Removed;
            await entity.Update(_db);
        }

        /// <summary>Names the value rows after their field; call after the read, which may have created some.</summary>
        public async Task NameFieldValues()
        {
            foreach (var fv in await _db.FieldValues.AsNoTracking().ToListAsync())
            {
                Names.FieldValues[fv.Id] = "FieldValue of " + Names.Fields[fv.FieldId.Value];
            }
        }
    }
}
