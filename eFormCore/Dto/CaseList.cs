// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;

namespace Microting.eForm.Dto;

public class CaseList
{
    public CaseList()
    {
    }

    public CaseList(int numOfElements, int pageNum, List<Case> caseList)
    {
        NumOfElements = numOfElements;
        PageNum = pageNum;
        Cases = caseList;
    }

    public int NumOfElements { get; }
    public int PageNum { get; }
    public List<Case> Cases { get; }
}