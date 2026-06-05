// Decompiled with JetBrains decompiler
// Type: Inventor.DoubleBendTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Defines the constants used to specify the types of double bends.</summary>
[Guid("D7DC1E03-3A36-4383-8BD8-89EF805552D3")]
public enum DoubleBendTypeEnum
{
  /// <summary>Fixed edges double bend type.</summary>
  kDoubleBendFixedEdges = 74753, // 0x00012401
  /// <summary>45 degree double bend type.</summary>
  kDoubleBend45Degree = 74754, // 0x00012402
  /// <summary>90 degree double bend type.</summary>
  kDoubleBend90Degree = 74755, // 0x00012403
  /// <summary>Bend full radius double bend type.</summary>
  kDoubleBendFullRadius = 74756, // 0x00012404
  /// <summary>Bend single double bend type.</summary>
  kDoubleBendSingle = 74757, // 0x00012405
  /// <summary>No bend double bend type.</summary>
  kDoubleBendNoBend = 74758, // 0x00012406
}
