// Decompiled with JetBrains decompiler
// Type: Inventor.MultiUserModeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating various multi-user modes.</summary>
[Guid("644A3053-564F-4193-90B6-DD8C16B2F5B5")]
public enum MultiUserModeEnum
{
  /// <summary>Single user mode.</summary>
  kSingleUserMode = 36353, // 0x00008E01
  /// <summary>Shared mode.</summary>
  kSharedMode = 36354, // 0x00008E02
  /// <summary>Semi-Isolated mode.</summary>
  kSemiIsolatedMode = 36355, // 0x00008E03
  /// <summary>Semi-Isolated No checkout mode.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kSemiIsolatedNoCheckoutMode = 36356, // 0x00008E04
  /// <summary>Vault mode.</summary>
  kVaultMode = 36357, // 0x00008E05
}
