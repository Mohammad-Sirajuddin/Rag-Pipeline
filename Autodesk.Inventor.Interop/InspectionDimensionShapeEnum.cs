// Decompiled with JetBrains decompiler
// Type: Inventor.InspectionDimensionShapeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the type of inspectionDimensionShape.</summary>
[Guid("D3E9E3BB-09DA-430F-B856-DCE6C80284E9")]
public enum InspectionDimensionShapeEnum
{
  /// <summary>the border shape is no border.</summary>
  kNoInspectionBorder = 79361, // 0x00013601
  /// <summary>the border shape is an angularEnds.</summary>
  kAngularEndsInspectionBorder = 79362, // 0x00013602
  /// <summary>the border shape is a roundedEnds.</summary>
  kRoundedEndsInspectionBorder = 79363, // 0x00013603
}
