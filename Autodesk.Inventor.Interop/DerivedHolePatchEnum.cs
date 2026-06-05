// Decompiled with JetBrains decompiler
// Type: Inventor.DerivedHolePatchEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the holes to patch.</summary>
[Guid("A59ECA90-5AC9-451C-9227-0AD82FE7AA11")]
public enum DerivedHolePatchEnum
{
  /// <summary>Constants identifying that no holes will be patched.</summary>
  kDerivedPatchNone = 88321, // 0x00015901
  /// <summary>Constants identifying that all holes will be patched.</summary>
  kDerivedPatchAll = 88322, // 0x00015902
  /// <summary>Constants identifying that holes within specified range will be patched.</summary>
  kDerivedPatchRange = 88323, // 0x00015903
}
