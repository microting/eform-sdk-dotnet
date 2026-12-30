// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class FieldType
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [StringLength(255)] public string Type { get; set; }

    [StringLength(255)] public string Description { get; set; }

    public async Task Create(MicrotingDbContext dbContext)
    {
        dbContext.FieldTypes.Add(this);
        await dbContext.SaveChangesAsync().ConfigureAwait(false);
    }

    public async Task Update(MicrotingDbContext dbContext)
    {
        FieldType fieldType = await dbContext.FieldTypes.FirstOrDefaultAsync(x => x.Id == Id);

        if (fieldType == null)
        {
            throw new NullReferenceException($"Could not find Field Type with Id: {Id}");
        }

        fieldType.Description = Description;
        fieldType.Type = Type;
        if (dbContext.ChangeTracker.HasChanges())
        {
            await dbContext.SaveChangesAsync().ConfigureAwait(false);
        }
    }

    public async Task Delete(MicrotingDbContext dbContext)
    {
        FieldType fieldType = await dbContext.FieldTypes.FirstOrDefaultAsync(x => x.Id == Id);

        if (fieldType == null)
        {
            throw new NullReferenceException($"Could not find Field Type with Id: {Id}");
        }

        dbContext.Remove(fieldType);
        await dbContext.SaveChangesAsync().ConfigureAwait(false);
    }
}