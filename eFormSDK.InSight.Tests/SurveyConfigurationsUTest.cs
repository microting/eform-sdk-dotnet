// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microting.eForm.Infrastructure.Constants;
using Microting.eForm.Infrastructure.Data.Entities;
using NUnit.Framework;

namespace eFormSDK.InSight.Tests;

[Parallelizable(ParallelScope.Fixtures)]
[TestFixture]
public class SurveyConfigurationsUTest : DbTestFixture
{
    [Test]
    public async Task SurveyConfigurations_Create_DoesCreate()
    {
        //Arrange
        Random rnd = new Random();

        QuestionSet questionSet = new QuestionSet
        {
            ParentId = 0
        };

        await questionSet.Create(DbContext).ConfigureAwait(false);

        SurveyConfiguration surveyConfiguration = new SurveyConfiguration
        {
            Name = Guid.NewGuid().ToString(),
            Start = DateTime.UtcNow,
            Stop = DateTime.UtcNow,
            TimeOut = rnd.Next(1, 255),
            TimeToLive = rnd.Next(1, 255),
            QuestionSetId = questionSet.Id
        };

        //Act

        await surveyConfiguration.Create(DbContext).ConfigureAwait(false);

        List<SurveyConfiguration> surveyConfigurations = DbContext.SurveyConfigurations.AsNoTracking().ToList();
        List<SurveyConfigurationVersion> surveyConfigurationVersions =
            DbContext.SurveyConfigurationVersions.AsNoTracking().ToList();

        Assert.That(surveyConfigurations, Is.Not.EqualTo(null));
        Assert.That(surveyConfigurationVersions, Is.Not.EqualTo(null));

        Assert.That(surveyConfigurations.Count(), Is.EqualTo(1));
        Assert.That(surveyConfigurationVersions.Count(), Is.EqualTo(1));

        Assert.That(surveyConfigurations[0].CreatedAt.ToString(), Is.EqualTo(surveyConfiguration.CreatedAt.ToString()));
        Assert.That(surveyConfigurations[0].Version, Is.EqualTo(surveyConfiguration.Version));
        //            Assert.AreEqual(surveyConfiguration.UpdatedAt.ToString(), surveyConfigurations[0].UpdatedAt.ToString());
        Assert.That(surveyConfigurations[0].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Created));
        Assert.That(surveyConfigurations[0].Id, Is.EqualTo(surveyConfiguration.Id));
        Assert.That(surveyConfigurations[0].Name, Is.EqualTo(surveyConfiguration.Name));
        Assert.That(surveyConfigurations[0].Start.ToString(), Is.EqualTo(surveyConfiguration.Start.ToString()));
        Assert.That(surveyConfigurations[0].Stop.ToString(), Is.EqualTo(surveyConfiguration.Stop.ToString()));
        Assert.That(surveyConfigurations[0].TimeOut, Is.EqualTo(surveyConfiguration.TimeOut));
        Assert.That(surveyConfigurations[0].TimeToLive, Is.EqualTo(surveyConfiguration.TimeToLive));

        //Versions

        Assert.That(surveyConfigurationVersions[0].CreatedAt.ToString(),
            Is.EqualTo(surveyConfiguration.CreatedAt.ToString()));
        Assert.That(surveyConfigurationVersions[0].Version, Is.EqualTo(1));
        //            Assert.AreEqual(surveyConfiguration.UpdatedAt.ToString(), surveyConfigurationVersions[0].UpdatedAt.ToString());
        Assert.That(surveyConfigurationVersions[0].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Created));
        Assert.That(surveyConfigurationVersions[0].SurveyConfigurationId, Is.EqualTo(surveyConfiguration.Id));
        Assert.That(surveyConfigurationVersions[0].Name, Is.EqualTo(surveyConfiguration.Name));
        Assert.That(surveyConfigurationVersions[0].Start.ToString(), Is.EqualTo(surveyConfiguration.Start.ToString()));
        Assert.That(surveyConfigurationVersions[0].Stop.ToString(), Is.EqualTo(surveyConfiguration.Stop.ToString()));
        Assert.That(surveyConfigurationVersions[0].TimeOut, Is.EqualTo(surveyConfiguration.TimeOut));
        Assert.That(surveyConfigurationVersions[0].TimeToLive, Is.EqualTo(surveyConfiguration.TimeToLive));
    }

    [Test]
    public async Task SurveyConfigurations_Update_DoesUpdate()
    {
        //Arrange
        Random rnd = new Random();

        QuestionSet questionSet = new QuestionSet
        {
            ParentId = 0
        };

        await questionSet.Create(DbContext).ConfigureAwait(false);

        SurveyConfiguration surveyConfiguration = new SurveyConfiguration
        {
            Name = Guid.NewGuid().ToString(),
            Start = DateTime.UtcNow,
            Stop = DateTime.UtcNow,
            TimeOut = rnd.Next(1, 255),
            TimeToLive = rnd.Next(1, 255),
            QuestionSetId = questionSet.Id
        };

        await surveyConfiguration.Create(DbContext).ConfigureAwait(false);

        //Act

        DateTime? oldUpdatedAt = surveyConfiguration.UpdatedAt;
        string oldName = surveyConfiguration.Name;
        DateTime? oldStart = surveyConfiguration.Start;
        DateTime? oldStop = surveyConfiguration.Stop;
        int? oldTimeOut = surveyConfiguration.TimeOut;
        int? oldTimeToLive = surveyConfiguration.TimeToLive;

        surveyConfiguration.Name = Guid.NewGuid().ToString();
        surveyConfiguration.Start = DateTime.UtcNow;
        surveyConfiguration.Stop = DateTime.UtcNow;
        surveyConfiguration.TimeOut = rnd.Next(1, 255);
        surveyConfiguration.TimeToLive = rnd.Next(1, 255);
        await surveyConfiguration.Update(DbContext).ConfigureAwait(false);

        List<SurveyConfiguration> surveyConfigurations = DbContext.SurveyConfigurations.AsNoTracking().ToList();
        List<SurveyConfigurationVersion> surveyConfigurationVersions =
            DbContext.SurveyConfigurationVersions.AsNoTracking().ToList();

        Assert.That(surveyConfigurations, Is.Not.EqualTo(null));
        Assert.That(surveyConfigurationVersions, Is.Not.EqualTo(null));

        Assert.That(surveyConfigurations.Count(), Is.EqualTo(1));
        Assert.That(surveyConfigurationVersions.Count(), Is.EqualTo(2));

        Assert.That(surveyConfigurations[0].CreatedAt.ToString(), Is.EqualTo(surveyConfiguration.CreatedAt.ToString()));
        Assert.That(surveyConfigurations[0].Version, Is.EqualTo(surveyConfiguration.Version));
        //            Assert.AreEqual(surveyConfiguration.UpdatedAt.ToString(), surveyConfigurations[0].UpdatedAt.ToString());
        Assert.That(surveyConfigurations[0].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Created));
        Assert.That(surveyConfigurations[0].Id, Is.EqualTo(surveyConfiguration.Id));
        Assert.That(surveyConfigurations[0].Name, Is.EqualTo(surveyConfiguration.Name));
        Assert.That(surveyConfigurations[0].Start.ToString(), Is.EqualTo(surveyConfiguration.Start.ToString()));
        Assert.That(surveyConfigurations[0].Stop.ToString(), Is.EqualTo(surveyConfiguration.Stop.ToString()));
        Assert.That(surveyConfigurations[0].TimeOut, Is.EqualTo(surveyConfiguration.TimeOut));
        Assert.That(surveyConfigurations[0].TimeToLive, Is.EqualTo(surveyConfiguration.TimeToLive));

        //Old Version

        Assert.That(surveyConfigurationVersions[0].CreatedAt.ToString(),
            Is.EqualTo(surveyConfiguration.CreatedAt.ToString()));
        Assert.That(surveyConfigurationVersions[0].Version, Is.EqualTo(1));
        //            Assert.AreEqual(oldUpdatedAt.ToString(), surveyConfigurationVersions[0].UpdatedAt.ToString());
        Assert.That(surveyConfigurationVersions[0].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Created));
        Assert.That(surveyConfigurationVersions[0].SurveyConfigurationId, Is.EqualTo(surveyConfiguration.Id));
        Assert.That(surveyConfigurationVersions[0].Name, Is.EqualTo(oldName));
        Assert.That(surveyConfigurationVersions[0].Start.ToString(), Is.EqualTo(oldStart.ToString()));
        Assert.That(surveyConfigurationVersions[0].Stop.ToString(), Is.EqualTo(oldStop.ToString()));
        Assert.That(surveyConfigurationVersions[0].TimeOut, Is.EqualTo(oldTimeOut));
        Assert.That(surveyConfigurationVersions[0].TimeToLive, Is.EqualTo(oldTimeToLive));

        //New Version

        Assert.That(surveyConfigurationVersions[1].CreatedAt.ToString(),
            Is.EqualTo(surveyConfiguration.CreatedAt.ToString()));
        Assert.That(surveyConfigurationVersions[1].Version, Is.EqualTo(2));
        //            Assert.AreEqual(surveyConfiguration.UpdatedAt.ToString(), surveyConfigurationVersions[1].UpdatedAt.ToString());
        Assert.That(surveyConfigurationVersions[1].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Created));
        Assert.That(surveyConfigurationVersions[1].SurveyConfigurationId, Is.EqualTo(surveyConfiguration.Id));
        Assert.That(surveyConfigurationVersions[1].Name, Is.EqualTo(surveyConfiguration.Name));
        Assert.That(surveyConfigurationVersions[1].Start.ToString(), Is.EqualTo(surveyConfiguration.Start.ToString()));
        Assert.That(surveyConfigurationVersions[1].Stop.ToString(), Is.EqualTo(surveyConfiguration.Stop.ToString()));
        Assert.That(surveyConfigurationVersions[1].TimeOut, Is.EqualTo(surveyConfiguration.TimeOut));
        Assert.That(surveyConfigurationVersions[1].TimeToLive, Is.EqualTo(surveyConfiguration.TimeToLive));
    }

    [Test]
    public async Task SurveyConfigurations_Delete_DoesSetWorkflowStateToRemoved()
    {
        //Arrange
        Random rnd = new Random();

        QuestionSet questionSet = new QuestionSet
        {
            ParentId = 0
        };

        await questionSet.Create(DbContext).ConfigureAwait(false);

        SurveyConfiguration surveyConfiguration = new SurveyConfiguration
        {
            Name = Guid.NewGuid().ToString(),
            Start = DateTime.UtcNow,
            Stop = DateTime.UtcNow,
            TimeOut = rnd.Next(1, 255),
            TimeToLive = rnd.Next(1, 255),
            QuestionSetId = questionSet.Id
        };
        await surveyConfiguration.Create(DbContext).ConfigureAwait(false);


        //Act

        DateTime? oldUpdatedAt = surveyConfiguration.UpdatedAt;

        await surveyConfiguration.Delete(DbContext);

        List<SurveyConfiguration> surveyConfigurations = DbContext.SurveyConfigurations.AsNoTracking().ToList();
        List<SurveyConfigurationVersion> surveyConfigurationVersions =
            DbContext.SurveyConfigurationVersions.AsNoTracking().ToList();

        Assert.That(surveyConfigurations, Is.Not.EqualTo(null));
        Assert.That(surveyConfigurationVersions, Is.Not.EqualTo(null));

        Assert.That(surveyConfigurations.Count(), Is.EqualTo(1));
        Assert.That(surveyConfigurationVersions.Count(), Is.EqualTo(2));

        Assert.That(surveyConfigurations[0].CreatedAt.ToString(), Is.EqualTo(surveyConfiguration.CreatedAt.ToString()));
        Assert.That(surveyConfigurations[0].Version, Is.EqualTo(surveyConfiguration.Version));
        //            Assert.AreEqual(surveyConfiguration.UpdatedAt.ToString(), surveyConfigurations[0].UpdatedAt.ToString());
        Assert.That(surveyConfigurations[0].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Removed));
        Assert.That(surveyConfigurations[0].Id, Is.EqualTo(surveyConfiguration.Id));
        Assert.That(surveyConfigurations[0].Name, Is.EqualTo(surveyConfiguration.Name));
        Assert.That(surveyConfigurations[0].Start.ToString(), Is.EqualTo(surveyConfiguration.Start.ToString()));
        Assert.That(surveyConfigurations[0].Stop.ToString(), Is.EqualTo(surveyConfiguration.Stop.ToString()));
        Assert.That(surveyConfigurations[0].TimeOut, Is.EqualTo(surveyConfiguration.TimeOut));
        Assert.That(surveyConfigurations[0].TimeToLive, Is.EqualTo(surveyConfiguration.TimeToLive));

        //Old Version

        Assert.That(surveyConfigurationVersions[0].CreatedAt.ToString(),
            Is.EqualTo(surveyConfiguration.CreatedAt.ToString()));
        Assert.That(surveyConfigurationVersions[0].Version, Is.EqualTo(1));
        //            Assert.AreEqual(oldUpdatedAt.ToString(), surveyConfigurationVersions[0].UpdatedAt.ToString());
        Assert.That(surveyConfigurationVersions[0].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Created));
        Assert.That(surveyConfigurationVersions[0].SurveyConfigurationId, Is.EqualTo(surveyConfiguration.Id));
        Assert.That(surveyConfigurationVersions[0].Name, Is.EqualTo(surveyConfiguration.Name));
        Assert.That(surveyConfigurationVersions[0].Start.ToString(), Is.EqualTo(surveyConfiguration.Start.ToString()));
        Assert.That(surveyConfigurationVersions[0].Stop.ToString(), Is.EqualTo(surveyConfiguration.Stop.ToString()));
        Assert.That(surveyConfigurationVersions[0].TimeOut, Is.EqualTo(surveyConfiguration.TimeOut));
        Assert.That(surveyConfigurationVersions[0].TimeToLive, Is.EqualTo(surveyConfiguration.TimeToLive));

        //New Version

        Assert.That(surveyConfigurationVersions[1].CreatedAt.ToString(),
            Is.EqualTo(surveyConfiguration.CreatedAt.ToString()));
        Assert.That(surveyConfigurationVersions[1].Version, Is.EqualTo(2));
        //            Assert.AreEqual(surveyConfiguration.UpdatedAt.ToString(), surveyConfigurationVersions[1].UpdatedAt.ToString());
        Assert.That(surveyConfigurationVersions[1].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Removed));
        Assert.That(surveyConfigurationVersions[1].SurveyConfigurationId, Is.EqualTo(surveyConfiguration.Id));
        Assert.That(surveyConfigurationVersions[1].Name, Is.EqualTo(surveyConfiguration.Name));
        Assert.That(surveyConfigurationVersions[1].Start.ToString(), Is.EqualTo(surveyConfiguration.Start.ToString()));
        Assert.That(surveyConfigurationVersions[1].Stop.ToString(), Is.EqualTo(surveyConfiguration.Stop.ToString()));
        Assert.That(surveyConfigurationVersions[1].TimeOut, Is.EqualTo(surveyConfiguration.TimeOut));
        Assert.That(surveyConfigurationVersions[1].TimeToLive, Is.EqualTo(surveyConfiguration.TimeToLive));
    }
}