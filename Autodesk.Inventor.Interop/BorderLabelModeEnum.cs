// Decompiled with JetBrains decompiler
// Type: Inventor.BorderLabelModeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the label mode of the zones in a drawing border.</summary>
[Guid("A907AEE5-A78F-11D5-8DF8-0010B541CAA8")]
public enum BorderLabelModeEnum
{
  /// <summary>Constant identifying an alphabetical index label.</summary>
  kBorderLabelModeAlphabetical = 29953, // 0x00007501
  /// <summary>Constant identifying a numeric index label.</summary>
  kBorderLabelModeNumeric = 29954, // 0x00007502
  /// <summary>Constant identifying that no index label is used.</summary>
  kBorderLabelModeNone = 29955, // 0x00007503
}
