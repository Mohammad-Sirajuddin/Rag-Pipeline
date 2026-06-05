// Decompiled with JetBrains decompiler
// Type: Inventor.DerivedPartMirrorPlaneEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying mirror plane.</summary>
[Guid("43B39349-AB94-4D35-AE7B-03D6D2225FAE")]
public enum DerivedPartMirrorPlaneEnum
{
  /// <summary>Option to mirrror about the XY plane.</summary>
  kDerivedPartMirrorPlaneXY = 27393, // 0x00006B01
  /// <summary>Option to mirrror about the YZ plane.</summary>
  kDerivedPartMirrorPlaneYZ = 27394, // 0x00006B02
  /// <summary>Option to mirrror about the XZ plane.</summary>
  kDerivedPartMirrorPlaneXZ = 27395, // 0x00006B03
  /// <summary>Option indicating that no mirror plane has been specified.</summary>
  kDerivedPartNoMirrorPlane = 27396, // 0x00006B04
}
