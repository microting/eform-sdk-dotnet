// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eForm.Dto;

public class NoteDto
{
    #region con

    public NoteDto()
    {
    }

    public NoteDto(string id, int? microtingUId, string activity)
    {
        Id = id;
        MicrotingUId = microtingUId;
        Activity = activity;
    }

    #endregion

    #region var

    public string Id { get; }

    public int? MicrotingUId { get; }

    public string Activity { get; }

    #endregion

    public override string ToString()
    {
        return "Id:" + Id + " / MicrotingUId:" + MicrotingUId + " / Activity:" + Activity + ".";
    }
}