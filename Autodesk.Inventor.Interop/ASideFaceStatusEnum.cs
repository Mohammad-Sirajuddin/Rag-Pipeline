// Decompiled with JetBrains decompiler
// Type: Inventor.ASideFaceStatusEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum to describe the status for the sheetmetal ASide definition.</summary>
[Guid("1A6CACC4-2F38-40B5-ACC8-BAEA2F827E60")]
public enum ASideFaceStatusEnum
{
  /// <summary>The A-Side face is determined by Inventor.</summary>
  kASideDefault = 106241, // 0x00019F01
  /// <summary>The A-Side face is specified but invalid.</summary>
  kASideSick = 106242, // 0x00019F02
  /// <summary>The A-Side face is specified and up-to-date.</summary>
  kASideUpToDate = 106243, // 0x00019F03
}
