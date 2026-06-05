// Decompiled with JetBrains decompiler
// Type: Inventor.ValueTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants enumerating the various types of values.</summary>
[Guid("E5AFD5AD-2FFA-4700-95CB-4B5FEB1C80DA")]
public enum ValueTypeEnum
{
  /// <summary>Integer value.</summary>
  kIntegerType = 14593, // 0x00003901
  /// <summary>Double Value.</summary>
  kDoubleType = 14594, // 0x00003902
  /// <summary>String Value.</summary>
  kStringType = 14595, // 0x00003903
  /// <summary>Byte Array Value.</summary>
  kByteArrayType = 14596, // 0x00003904
  /// <summary>Boolean value.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kBooleanType = 14597, // 0x00003905
}
