// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class Language : PnBase
{
    public string Name { get; set; }

    public string LanguageCode { get; set; }

    public bool IsActive { get; set; } = true;

    public static async Task AddDefaultLanguages(MicrotingDbContext dbContext)
    {
        var languages = new List<KeyValuePair<string, string>>
        {
            new("Dansk", "da"),
            new("English", "en-US"),
            new("Deutsch", "de-DE"),
            new("українська", "uk-UA"),
            new("Polski", "pl-PL"),
            new("Norsk", "no-NO"),
            new("Svenska", "sv-SE"),
            new("Española", "es-ES"),
            new("Français", "fr-FR"),
            new("Italiana", "it-IT"),
            new("Neerlandais", "nl-NL"),
            new("Portugues do Brasil", "pt-BR"),
            new("Português", "pt-PT"),
            new("Suomalainen", "fi-FI"),
            new("Türkçe", "tr-TR"),
            new("Eesti", "et-ET"),
            new("Latviski", "lv-LV"),
            new("Lietuvių", "lt-LT"),
            new("Română", "ro-RO"),
            new("български", "bg-BG"),
            new("Slovenský", "sk-SK"),
            new("Slovenščina", "sl-SL"),
            new("Íslenska", "is-IS"),
            new("Čeština", "cs-CZ"),
            new("Hrvatski", "hr-HR"),
            new("Ελληνικά", "el-GR"),
            new("Magyar", "hu-HU")
        };

        foreach (var kvp in languages)
        {
            if (dbContext.Languages.AsNoTracking().FirstOrDefault(x => x.LanguageCode == kvp.Value) == null)
            {
                Language language = new Language
                {
                    Name = kvp.Key,
                    LanguageCode = kvp.Value,
                    IsActive = kvp.Value == "da" || kvp.Value == "en-US" || kvp.Value == "de-DE"
                };
                await language.Create(dbContext);
            }
        }
    }
}