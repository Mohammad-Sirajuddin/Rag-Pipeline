// Decompiled with JetBrains decompiler
// Type: Inventor.ContentCenterInstanceStatusEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating status of instance (.ipt) of corresponding member in content center database.</summary>
[Guid("A5222F91-4C32-48DE-BDEB-CC23544204C2")]
public enum ContentCenterInstanceStatusEnum
{
  /// <summary>The instance is older than the one in CC database.</summary>
  kOlder = 1,
  /// <summary>The instance is newer than the one in CC database.</summary>
  kNewer = 2,
  /// <summary>The instance is uptodate.</summary>
  kUpToDate = 4,
  /// <summary>The instance is not found in the CC database.</summary>
  kNotFound = 8,
}
