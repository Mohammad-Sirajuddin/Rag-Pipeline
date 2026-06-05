// Decompiled with JetBrains decompiler
// Type: Inventor.FamilyParameterValueTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum for the different family parameter value types.</summary>
[Guid("50FDFECB-EF5A-4D10-A060-7A8AD474897A")]
public enum FamilyParameterValueTypeEnum
{
  /// <summary>Implies the value is a constant string.</summary>
  kConstantFamilyParameterValue = 51457, // 0x0000C901
  /// <summary>Implies the value is a custom string.</summary>
  kCustomFamilyParameterValue = 51458, // 0x0000C902
  /// <summary>Implies the value is an expression string.</summary>
  kExpressionFamilyParameterValue = 51459, // 0x0000C903
}
