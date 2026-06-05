// Decompiled with JetBrains decompiler
// Type: Inventor.ConstraintStatusEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum for the different constraint status types.</summary>
[Guid("DDA40E53-3CC9-4E82-BBCF-76FBB57BEA5C")]
public enum ConstraintStatusEnum
{
  /// <summary>Object is fully constrained.</summary>
  kFullyConstrainedConstraintStatus = 51713, // 0x0000CA01
  /// <summary>Object is under-constrained.</summary>
  kUnderConstrainedConstraintStatus = 51714, // 0x0000CA02
  /// <summary>Object is over-constrained.</summary>
  kOverConstrainedConstraintStatus = 51715, // 0x0000CA03
  /// <summary>Constraint status is unknown.</summary>
  kUnknownConstraintStatus = 51716, // 0x0000CA04
}
