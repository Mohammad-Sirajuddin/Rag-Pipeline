// Decompiled with JetBrains decompiler
// Type: Inventor.DimensionZeroToleranceDisplayEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating the various types of dimension zero tolerance display.</summary>
[Guid("61689FCB-051E-4C89-9E11-FB5AF59F90DD")]
public enum DimensionZeroToleranceDisplayEnum
{
  /// <summary>Zero tolerance display full.</summary>
  kZeroToleranceDisplayFull = 101889, // 0x00018E01
  /// <summary>Zero tolerance display no trailing zeros.</summary>
  kZeroToleranceDisplayNoTrailingZeros = 101890, // 0x00018E02
  /// <summary>Zero tolerance display no trailing zeros no sign.</summary>
  kZeroToleranceDisplayNoTrailingZerosNoSign = 101891, // 0x00018E03
  /// <summary>Zero tolerance display suppress display.</summary>
  kZeroToleranceDisplaySuppressDisplay = 101892, // 0x00018E04
}
