// Decompiled with JetBrains decompiler
// Type: Inventor.FileManagementEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Bits indicating options used for various file management operations.</summary>
[Guid("AEC63B24-113F-46FC-B85D-A50AA362BC02")]
public enum FileManagementEnum
{
  /// <summary>Force option not specified.</summary>
  kNoForceFile = 0,
  /// <summary>Option used by DeleteFile.</summary>
  kDeleteFileMask = 1,
  /// <summary>Option to force the deletion if the file is reserved.</summary>
  kForceFile = 1,
  /// <summary>Option to overwrite the existing file at the destination.</summary>
  kOverwriteExistingFile = 32, // 0x00000020
  /// <summary>Option to overwrite the existing file at the destination even if reserved.</summary>
  kOverwriteReservedFile = 64, // 0x00000040
  /// <summary>Option to overwrite the existing read-only file at the destination.</summary>
  kOverwriteReadOnlyFile = 128, // 0x00000080
  /// <summary>Option used by CopyFile.</summary>
  kCopyFileMask = 224, // 0x000000E0
  /// <summary>Option used by MoveFile.</summary>
  kMoveFileMask = 225, // 0x000000E1
}
