// Decompiled with JetBrains decompiler
// Type: Inventor.DerivedGeometryRemovalEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying what geometry to remove.</summary>
[Guid("23D5102F-8369-4AE5-A852-2157B9CF0D21")]
public enum DerivedGeometryRemovalEnum
{
  /// <summary>Constants identifying that no geometry will be removed.</summary>
  kDerivedRemoveNone = 88577, // 0x00015A01
  /// <summary>Constants identifying that whole invisible parts will be removed only.</summary>
  kDerivedRemovePartsOnly = 88578, // 0x00015A02
  /// <summary>Constants identifying that invisible parts and faces will be removed.</summary>
  kDerivedRemovePartsAndFaces = 88579, // 0x00015A03
}
