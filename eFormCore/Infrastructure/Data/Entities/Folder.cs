// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;

namespace Microting.eForm.Infrastructure.Data.Entities;

public class Folder : PnBase
{
    public Folder()
    {
        Children = new HashSet<Folder>();
        FolderTranslations = new HashSet<FolderTranslation>();
    }

    public string Name { get; set; }

    public string Description { get; set; }

    public int? MicrotingUid { get; set; }

    public int? ParentId { get; set; }
    public bool IsLocked { get; set; } // If true, the folder cannot be deleted or edited
    public bool IsEditable { get; set; }
    public bool ManagedByPlugin { get; set; } // If true, the folder is managed by a plugin and cannot be deleted or edited manually
    public bool ChildrenProhibited { get; set; } // If true, the folder cannot have children

    public virtual Folder Parent { get; set; }

    public virtual ICollection<Folder> Children { get; set; }

    public virtual ICollection<FolderTranslation> FolderTranslations { get; set; }
}