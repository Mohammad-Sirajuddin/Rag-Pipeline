// Decompiled with JetBrains decompiler
// Type: Inventor.LinkStatusEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants signifying the state of a link.</summary>
[Guid("080FE1E5-FEF4-44B1-978F-85E0B5A117AF")]
public enum LinkStatusEnum
{
  /// <summary>No link exists.</summary>
  kMissingStatus = 1,
  /// <summary>Link is up to date.</summary>
  kUpToDateStatus = 2,
  /// <summary>Link is out of date.</summary>
  kOutOfDateStatus = 4,
  /// <summary>Source is newer than target.</summary>
  kSourceNewerStatus = 8,
  /// <summary>Link is ambiguous.</summary>
  kAmbiguousStatus = 16, // 0x00000010
}
