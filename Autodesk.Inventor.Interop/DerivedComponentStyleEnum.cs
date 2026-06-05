// Decompiled with JetBrains decompiler
// Type: Inventor.DerivedComponentStyleEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying how components are derived.</summary>
[Guid("C220525D-BE09-4402-90BA-15350CA795CC")]
public enum DerivedComponentStyleEnum
{
  /// <summary>Derive as a single body with seams.</summary>
  kDeriveAsSingleBodyWithSeams = 80641, // 0x00013B01
  /// <summary>Derive as a single body with no seams.</summary>
  kDeriveAsSingleBodyNoSeams = 80642, // 0x00013B02
  /// <summary>Derive as multiple bodies.</summary>
  kDeriveAsMultipleBodies = 80643, // 0x00013B03
  /// <summary>Derive as work surfaces.</summary>
  kDeriveAsWorkSurface = 80644, // 0x00013B04
}
