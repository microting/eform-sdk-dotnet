// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eForm.Infrastructure.Models;

public class CommonTranslationsModel
{
    public int? Id { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public int LanguageId { get; set; }
}