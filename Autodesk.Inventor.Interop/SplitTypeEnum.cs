// Decompiled with JetBrains decompiler
// Type: Inventor.SplitTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the kind of split.</summary>
[Guid("E23EA9A1-7B9F-465F-A902-542F8E8A49EE")]
public enum SplitTypeEnum
{
  /// <summary>Split feature caused part to split.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kSplitPart = 32769, // 0x00008001
  /// <summary>Split feature caused solid to be trimmed.</summary>
  kTrimSolid = 32769, // 0x00008001
  /// <summary>Split feature caused faces to split.</summary>
  kSplitFaces = 32770, // 0x00008002
  /// <summary>Split feature caused body to split.</summary>
  kSplitBody = 32771, // 0x00008003
}
