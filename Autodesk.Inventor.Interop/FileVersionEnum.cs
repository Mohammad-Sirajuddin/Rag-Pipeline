// Decompiled with JetBrains decompiler
// Type: Inventor.FileVersionEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating the type of FileVersion.</summary>
[Guid("E37ED7EE-8A84-493E-A6D5-E04918E85D6B")]
public enum FileVersionEnum
{
  /// <summary>Open an old version file.</summary>
  kOpenOldVersion = 57857, // 0x0000E201
  /// <summary>Open a current version file.</summary>
  kOpenCurrentVersion = 57858, // 0x0000E202
  /// <summary>Restore the old version file to current version.</summary>
  kRestoreOldVersionToCurrent = 57859, // 0x0000E203
}
