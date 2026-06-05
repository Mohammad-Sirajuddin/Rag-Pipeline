// Decompiled with JetBrains decompiler
// Type: Inventor.ActionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Bit field describing the various action types.</summary>
[Guid("41EB0DBA-6EDF-4BF0-A404-8BF3FB1601E3")]
public enum ActionTypeEnum
{
  /// <summary>All action types.</summary>
  kAllActions = -1, // 0xFFFFFFFF
  /// <summary>No action types.</summary>
  kNoAction = 0,
  /// <summary>Delete action type.</summary>
  kDeleteAction = 1,
  /// <summary>Activation action type.</summary>
  kActivationAction = 2,
  /// <summary>Reorder action type.</summary>
  kReorderAction = 4,
  /// <summary>Restructure action type.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kRestructureAction = 8,
  /// <summary>Move action type.</summary>
  kMoveAction = 16, // 0x00000010
}
