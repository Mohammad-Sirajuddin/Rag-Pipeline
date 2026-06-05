// Decompiled with JetBrains decompiler
// Type: Inventor.ReferenceDataDisplayStyleEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Reference data display styles.</summary>
[Guid("D7CCBBF1-7DC9-4569-8AA4-0D8265F0B633")]
public enum ReferenceDataDisplayStyleEnum
{
  /// <summary>Edges as reference shaded display style.</summary>
  kEdgesAsReferenceShaded = 126209, // 0x0001ED01
  /// <summary>Edges as part shaded display style.</summary>
  kEdgesAsPartShaded = 126210, // 0x0001ED02
  /// <summary>Edges as reference display style.</summary>
  kEdgesAsReference = 126211, // 0x0001ED03
  /// <summary>Edges as part display style.</summary>
  kEdgesAsPart = 126212, // 0x0001ED04
  /// <summary>Off display style.</summary>
  kDisplayStyleOff = 126213, // 0x0001ED05
}
