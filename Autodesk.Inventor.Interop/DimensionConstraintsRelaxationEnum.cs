// Decompiled with JetBrains decompiler
// Type: Inventor.DimensionConstraintsRelaxationEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Dimension Constraints Relaxation Enum.</summary>
[Guid("974617FB-302D-472F-8221-F7445BAA9EB8")]
public enum DimensionConstraintsRelaxationEnum
{
  /// <summary>Never Relax.</summary>
  kNeverRelaxDimensionConstraints = 58113, // 0x0000E301
  /// <summary>Relax if No Equation.</summary>
  kNoEquationRelaxDimensionConstraints = 58114, // 0x0000E302
  /// <summary>Always Relax.</summary>
  kAlwaysRelaxDimensionConstraints = 58115, // 0x0000E303
  /// <summary>Prompt.</summary>
  kPromptRelaxDimensionConstraints = 58116, // 0x0000E304
}
