// Decompiled with JetBrains decompiler
// Type: Inventor.LocationTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Location Types.</summary>
[Guid("AFBBA399-0A51-11D3-B787-0060B0F159EF")]
public enum LocationTypeEnum
{
  /// <summary>The Primary Workspace (local Location). User's local work area. Typically, not seen by others.</summary>
  kWorkspaceLocation = 45057, // 0x0000B001
  /// <summary>An Auxiliary Workspace (local Location). Additional WorkSpace locations for added flexibility.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kLocalLocation = 45058, // 0x0000B002
  /// <summary>A Workgroup (shared Location). Typically, a share housing data files being concurrently worked on.</summary>
  kWorkgroupLocation = 45059, // 0x0000B003
  /// <summary>A Library (shared Location). Typically, a read-only catalog of data files.</summary>
  kLibraryLocation = 45060, // 0x0000B004
  /// <summary>An unknown Location.</summary>
  kUnknownLocation = 45061, // 0x0000B005
  /// <summary>The directory in which the container-file of the link to this file resides.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kOwnerDirectoryLocation = 45062, // 0x0000B006
  /// <summary>Desktop Connector network location. Currently supported by BIM 360 and Fusion 360.</summary>
  kDesktopConnectorLocation = 45063, // 0x0000B007
}
