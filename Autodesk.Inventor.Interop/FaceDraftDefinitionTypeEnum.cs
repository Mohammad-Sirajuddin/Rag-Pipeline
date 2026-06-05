// Decompiled with JetBrains decompiler
// Type: Inventor.FaceDraftDefinitionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum describes the face draft definition type.</summary>
[Guid("FC35EF82-4696-4028-A18C-4CCD00B96090")]
public enum FaceDraftDefinitionTypeEnum
{
  /// <summary>Fixed edge face draft definition type.</summary>
  kFixedEdgeFaceDraftDefinitionType = 108033, // 0x0001A601
  /// <summary>Fixed plane face draft definition type.</summary>
  kFixedPlaneFaceDraftDefinitionType = 108034, // 0x0001A602
  /// <summary>Parting tool face draft definition type.</summary>
  kPartingToolFaceDraftDefinitionType = 108035, // 0x0001A603
}
