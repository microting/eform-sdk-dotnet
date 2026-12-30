// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eForm.Installers;

/// <summary>
/// Queue names for the SDK Core's Rebus endpoint. Every tenant gets its own input
/// queue and its own error queue, so a failed message never lands in a queue
/// shared with other tenants (Rebus' default is a single "error" queue).
/// </summary>
public static class RebusQueueNames
{
    private const string Endpoint = "eformsdk-input";

    public static string InputQueue(string customerNo) => $"{customerNo}-{Endpoint}";

    public static string ErrorQueue(string customerNo) => $"{InputQueue(customerNo)}-error";
}
