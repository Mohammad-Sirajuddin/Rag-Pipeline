// Decompiled with JetBrains decompiler
// Type: Inventor.CurveEquationTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the Equation type of an Equation Driven Curve.</summary>
[Guid("775701A9-EAC5-4A9C-BB89-A38682FE65D1")]
public enum CurveEquationTypeEnum
{
  /// <summary>Parametric curve equation type.</summary>
  kParametric = 98305, // 0x00018001
  /// <summary>Explicit curve equation type.</summary>
  kExplicit = 98306, // 0x00018002
}
