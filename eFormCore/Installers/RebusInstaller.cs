// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using Castle.MicroKernel.Registration;
using Castle.MicroKernel.SubSystems.Configuration;
using Castle.Windsor;
using Rebus.Config;
using Rebus.Logging;
using Rebus.Retry.Simple;

namespace Microting.eForm.Installers;

public class RebusInstaller : IWindsorInstaller
{
    private readonly int _maxParallelism;
    private readonly int _numberOfWorkers;
    private readonly string _rabbitMqUser;
    private readonly string _rabbitMqPassword;
    private readonly string _rabbitMqHost;
    private readonly string _customerNo;

    public RebusInstaller(string customerNo, string connectionString, int maxParallelism, int numberOfWorkers,
        string rabbitMqUser, string rabbitMqPassword, string rabbitMqHost)
    {
        if (string.IsNullOrEmpty(connectionString)) throw new ArgumentNullException(nameof(connectionString));
        _maxParallelism = maxParallelism;
        _numberOfWorkers = numberOfWorkers;
        _rabbitMqUser = rabbitMqUser;
        _rabbitMqPassword = rabbitMqPassword;
        _rabbitMqHost = rabbitMqHost;
        _customerNo = customerNo;
    }

    public void Install(IWindsorContainer container, IConfigurationStore store)
    {
        Configure.With(new CastleWindsorContainerAdapter(container))
            .Logging(l => l.ColoredConsole(LogLevel.Info))
            .Transport(t => t.UseRabbitMq($"amqp://{_rabbitMqUser}:{_rabbitMqPassword}@{_rabbitMqHost}",
                RebusQueueNames.InputQueue(_customerNo)))
            .Options(o => ConfigureOptions(o, _customerNo, _maxParallelism, _numberOfWorkers))
            .Start();
    }

    public static void ConfigureOptions(OptionsConfigurer o, string customerNo, int maxParallelism, int numberOfWorkers)
    {
        o.RetryStrategy(errorQueueName: RebusQueueNames.ErrorQueue(customerNo));
        o.SetMaxParallelism(maxParallelism);
        o.SetNumberOfWorkers(numberOfWorkers);
    }
}