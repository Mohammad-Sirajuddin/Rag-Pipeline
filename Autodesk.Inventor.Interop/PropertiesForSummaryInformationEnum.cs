// Decompiled with JetBrains decompiler
// Type: Inventor.PropertiesForSummaryInformationEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Summary Information, InternalName: {F29F85E0-4FF9-1068-AB91-08002B27B3D9}, Name: Inventor Summary Information - This Enum contains values that correspond with the ID's of the Property objects within the Summary Information PropertySet object.</summary>
[Guid("ABE45862-B4EE-11D3-B79D-0060B0F159EF")]
public enum PropertiesForSummaryInformationEnum
{
  /// <summary>Title: String (VT_STR), Editable, UI on Summary Page, Always present (default=empty string), Heading for this file.</summary>
  kTitleSummaryInformation = 2,
  /// <summary>Subject: String (VT_STR), Editable, UI on Summary Page, Always present (default=empty string), Topic to which this file pertains.</summary>
  kSubjectSummaryInformation = 3,
  /// <summary>Author: String (VT_STR), Editable, UI on Summary Page, Always present (default=current login name), Creator of this file.</summary>
  kAuthorSummaryInformation = 4,
  /// <summary>Keywords: String (VT_STR), Editable, UI on Summary Page, Always present (default=empty string), Distinctive words that best describe this file.</summary>
  kKeywordsSummaryInformation = 5,
  /// <summary>Comments: String (VT_STR), Editable, UI on Summary Page, Always present (default=empty string), Additional information.</summary>
  kCommentsSummaryInformation = 6,
  /// <summary>Last Saved By: String (VT_STR), Editable, UI on Summary Page, Always present (default=empty string), Last saved by author.</summary>
  kLastSavedBySummaryInformation = 8,
  /// <summary>Revision: String (VT_STR), Editable, UI on Project Page, Always present (default=empty string), Number denoting the current version of the document.</summary>
  kRevisionSummaryInformation = 9,
  /// <summary>Creation Time: Date (VT_FILETIME), Read Only, No UI, Always present (default=file creation time), Time this file came into existence. *** DEFUNCT. Use Creation Date in Design Tracking Property Set instead.</summary>
  kCreationTimeSummaryInformation = 12, // 0x0000000C
  /// <summary>Thumbnail: Bytes (VT_CLIPDATA), Editable, Read Only UI on File Dialogs, Always present (default=empty bitmap), A bitmap picture of the document.</summary>
  kThumbnailSummaryInformation = 17, // 0x00000011
}
