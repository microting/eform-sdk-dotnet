// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Castle.MicroKernel.Registration;
using Castle.MicroKernel.SubSystems.Configuration;
using Castle.Windsor;
using Microting.eForm.Handlers;
using Microting.eForm.Messages;
using Rebus.Handlers;

namespace Microting.eForm.Installers;

public class RebusHandlerInstaller : IWindsorInstaller
{
    public void Install(IWindsorContainer container, IConfigurationStore store)
    {
        container.Register(
            Component.For<IHandleMessages<EformCompleted>>().ImplementedBy<EformCompletedHandler>()
                .LifestyleTransient(),
            Component.For<IHandleMessages<EformDeleteFromServer>>().ImplementedBy<EformDeleteFromServerHandler>()
                .LifestyleTransient(),
            Component.For<IHandleMessages<EformParsedByServer>>().ImplementedBy<EformParsedByServerHandler>()
                .LifestyleTransient(),
            Component.For<IHandleMessages<EformParsingError>>().ImplementedBy<EformParsingErrorHandler>()
                .LifestyleTransient(),
            Component.For<IHandleMessages<EformRetrieved>>().ImplementedBy<EformRetrievedHandler>()
                .LifestyleTransient(),
            Component.For<IHandleMessages<TranscribeAudioFile>>().ImplementedBy<TranscribeAudioFileHandler>()
                .LifestyleTransient(),
            Component.For<IHandleMessages<TranscriptionCompleted>>().ImplementedBy<TranscriptionCompletedHandler>()
                .LifestyleTransient(),
            Component.For<IHandleMessages<UnitActivated>>().ImplementedBy<UnitActivatedHandler>()
                .LifestyleTransient(),
            Component.For<IHandleMessages<AnswerCompleted>>().ImplementedBy<AnswerCompletedHandler>()
                .LifestyleTransient(),
            Component.For<IHandleMessages<SurveyConfigurationCreated>>()
                .ImplementedBy<SurveyConfigurationCreatedHandler>().LifestyleTransient(),
            Component.For<IHandleMessages<SurveyConfigurationChanged>>()
                .ImplementedBy<SurveyConfigurationChangedHandler>().LifestyleTransient());
    }
}