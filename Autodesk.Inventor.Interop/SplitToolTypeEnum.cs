// Decompiled with JetBrains decompiler
// Type: Inventor.SplitToolTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the kind of split tool.</summary>
[Guid("F7304638-1AF5-4E5D-8704-D9DE52F1A8B4")]
public enum SplitToolTypeEnum
{
  /// <summary>Path split tool.</summary>
  kPath = 33025, // 0x00008101
  /// <summary>WorkPlane split tool.</summary>
  kWorkPlane = 33026, // 0x00008102
  /// <summary>WorkSurface split tool.</summary>
  kWorkSurface = 33027, // 0x00008103
  /// <summary>SurfaceBody split tool.</summary>
  kSurfaceBody = 33028, // 0x00008104
}
