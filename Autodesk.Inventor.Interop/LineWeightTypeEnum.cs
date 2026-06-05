// Decompiled with JetBrains decompiler
// Type: Inventor.LineWeightTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the type of line weight.</summary>
[Guid("183644EF-64E5-4720-9C10-E995278CC6D8")]
public enum LineWeightTypeEnum
{
  /// <summary>The line weights should correspond to the actual line dimensions.</summary>
  kTrueLineWeight = 66049, // 0x00010201
  /// <summary>Lines will be displayed with a particular line weight,which depending on the actual line thickness that falls into one of the defined range of line thickness values.</summary>
  kRangeLineWeight = 66050, // 0x00010202
}
