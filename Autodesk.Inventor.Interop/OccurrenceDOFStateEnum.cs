// Decompiled with JetBrains decompiler
// Type: Inventor.OccurrenceDOFStateEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Degree of freedom state.</summary>
[Guid("B3926CB4-E340-428F-BF40-4ABE2D286706")]
public enum OccurrenceDOFStateEnum
{
  /// <summary>Can retain degree of freedom.</summary>
  kCanRetainDegreeOfFreedom = 78081, // 0x00013101
  /// <summary>Can ignore degree of freedom.</summary>
  kCanIgnoreDegreeOfFreedom = 78082, // 0x00013102
  /// <summary>No Degree of freedom.</summary>
  kNoDegreeOfFreedomState = 78083, // 0x00013103
}
