// Decompiled with JetBrains decompiler
// Type: Inventor.GroundShadowEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the type of ground shadow setting.</summary>
[Guid("C0BEF8BC-FA05-4A5B-833C-D9264F65EA28")]
public enum GroundShadowEnum
{
  /// <summary>No Ground Shadow.</summary>
  kNoGroundShadow = 69121, // 0x00010E01
  /// <summary>Ground Shadow.</summary>
  kGroundShadow = 69122, // 0x00010E02
  /// <summary>XRay Ground Shadow.</summary>
  kXRayGroundShadow = 69123, // 0x00010E03
}
