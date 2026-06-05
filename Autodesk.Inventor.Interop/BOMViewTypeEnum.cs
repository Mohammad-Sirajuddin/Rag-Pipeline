// Decompiled with JetBrains decompiler
// Type: Inventor.BOMViewTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>BOM View types.</summary>
[Guid("D2315994-0FA7-4D9E-8196-14CB2EF6CE1D")]
public enum BOMViewTypeEnum
{
  /// <summary>The 'raw' view.</summary>
  kModelDataBOMViewType = 62465, // 0x0000F401
  /// <summary>The Structured View.</summary>
  kStructuredBOMViewType = 62466, // 0x0000F402
  /// <summary>The parts-only View.</summary>
  kPartsOnlyBOMViewType = 62467, // 0x0000F403
}
