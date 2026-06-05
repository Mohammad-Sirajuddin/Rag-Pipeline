// Decompiled with JetBrains decompiler
// Type: Inventor.CachedGraphicsStatusEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Describe the cached graphics status in assembly document.</summary>
[Guid("BACE64A8-2B98-44AC-97D9-EC2E8DF4FAD1")]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public enum CachedGraphicsStatusEnum
{
  /// <summary>None.</summary>
  kNoneCachedGraphics = 103169, // 0x00019301
  /// <summary>Out of date.</summary>
  kOutOfDateCachedGraphics = 103170, // 0x00019302
  /// <summary>Update to date.</summary>
  kUpToDateCachedGraphics = 103171, // 0x00019303
}
