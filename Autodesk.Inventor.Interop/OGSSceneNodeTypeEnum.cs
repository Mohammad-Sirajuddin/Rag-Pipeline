// Decompiled with JetBrains decompiler
// Type: Inventor.OGSSceneNodeTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Describe the OGS scene node types.</summary>
[Guid("1BC9BBFC-CEFD-47FD-880B-EE3674AADCFE")]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public enum OGSSceneNodeTypeEnum
{
  /// <summary>Unknown.</summary>
  kUnknownOGSSceneNodeType = 100353, // 0x00018801
  /// <summary>Component.</summary>
  kComponentOGSSceneNodeType = 100354, // 0x00018802
  /// <summary>Body.</summary>
  kBodyOGSSceneNodeType = 100355, // 0x00018803
}
