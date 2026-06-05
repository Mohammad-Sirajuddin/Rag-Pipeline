// Decompiled with JetBrains decompiler
// Type: Inventor.PropertiesForDocSummaryInformationEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Document Summary Information, InternalName: {D5CDD502-2E9C-101B-9397-08002B2CF9AE}, Name: Inventor Document Summary Information - This Enum contains values that correspond with the ID's of the Property objects within the Document Summary Information PropertySe???oHR.</summary>
[Guid("9C88D3A0-C3EB-11D3-B79E-0060B0F159EF")]
public enum PropertiesForDocSummaryInformationEnum
{
  /// <summary>Category: String (VT_STR), Editable, UI on Summary Page, Always present (default=empty string), Category in which this file belongs.</summary>
  kCategoryDocSummaryInformation = 2,
  /// <summary>Manager: String (VT_STR), Editable, UI on Summary Page, Always present (default=empty string), Manager in charge of the project in which this document has been generated.</summary>
  kManagerDocSummaryInformation = 14, // 0x0000000E
  /// <summary>Company: String (VT_STR), Editable, UI on Summary Page, Always present (default=empty string), Organization responsible for this project.</summary>
  kCompanyDocSummaryInformation = 15, // 0x0000000F
}
