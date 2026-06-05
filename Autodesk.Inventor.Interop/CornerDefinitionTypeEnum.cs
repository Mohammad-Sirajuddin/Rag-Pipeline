// Decompiled with JetBrains decompiler
// Type: Inventor.CornerDefinitionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Defines the constants used to specify the seam type used in a corner feature.</summary>
[Guid("F18E9741-68CF-42EB-94E7-0E168889F2B0")]
public enum CornerDefinitionTypeEnum
{
  /// <summary>Corner max distance type.</summary>
  kCornerMaxDistance = 79105, // 0x00013501
  /// <summary>Corner face edge distance type.</summary>
  kCornerFaceEdgeDistance = 79106, // 0x00013502
}
