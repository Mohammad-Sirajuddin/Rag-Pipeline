// Decompiled with JetBrains decompiler
// Type: Inventor.UnfoldMethodEquationTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the UnfoldMethod Type.</summary>
[Guid("C85C3CD9-DEAC-4535-B190-8FBD24C160AF")]
public enum UnfoldMethodEquationTypeEnum
{
  /// <summary>Constant identifying bend allowance equation type.</summary>
  kBendAllowanceEquationType = 81409, // 0x00013E01
  /// <summary>Constant identifying bend compensation equation type.</summary>
  kBendCompensationEquationType = 81410, // 0x00013E02
  /// <summary>Constant identifying bend deduction equation type.</summary>
  kBendDeductionEquationType = 81411, // 0x00013E03
  /// <summary>Constant identifying bendk factor equation type.</summary>
  kBendkFactorEquationType = 81412, // 0x00013E04
}
