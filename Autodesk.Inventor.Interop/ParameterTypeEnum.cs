// Decompiled with JetBrains decompiler
// Type: Inventor.ParameterTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Parameter Types.</summary>
[Guid("15A4460A-777B-4929-89F5-02821C924DF7")]
public enum ParameterTypeEnum
{
  /// <summary>Parameter created automatically by Inventor when a command requires it.</summary>
  kModelParameter = 11521, // 0x00002D01
  /// <summary>Parameter created automatically by Inventor while creating a driven dimension, for example.</summary>
  kReferenceParameter = 11522, // 0x00002D02
  /// <summary>Parameters created from a table; like a spreadsheet.</summary>
  kTableParameter = 11523, // 0x00002D03
  /// <summary>Parameters explicitly created by the user.</summary>
  kUserParameter = 11524, // 0x00002D04
  /// <summary>Parameters automatically created from derived component.</summary>
  kDerivedParameter = 11525, // 0x00002D05
  /// <summary>Parameters automatically created from finish feature.</summary>
  kFinishParameter = 11526, // 0x00002D06
}
