// Decompiled with JetBrains decompiler
// Type: Inventor.FileOwnershipEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the ownership over other referenced file.</summary>
[Guid("73081745-3657-47EF-9606-11AC5A9B5799")]
public enum FileOwnershipEnum
{
  /// <summary>No ownership over other referenced file.</summary>
  kNoOwnership = 68609, // 0x00010C01
  /// <summary>Indicating that this file cannot be saved on its own and must be saved with the referencing file.</summary>
  kSaveOwnership = 68610, // 0x00010C02
  /// <summary>Indicating that this file is exclusively owned and cannot be referenced by any other file.</summary>
  kExclusiveOwnership = 68611, // 0x00010C03
}
