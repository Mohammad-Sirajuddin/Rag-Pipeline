// Decompiled with JetBrains decompiler
// Type: Inventor.GraphicsDriverTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Graphics Driver Type.</summary>
[Guid("593D8CBC-6F54-4BEA-A1A3-23AD14842E26")]
public enum GraphicsDriverTypeEnum
{
  /// <summary>Equal to comparison.</summary>
  kDirect3DGraphicsDriver = 61441, // 0x0000F001
  /// <summary>Not equal to comparison.</summary>
  kOpenGLGraphicsDriver = 61442, // 0x0000F002
  /// <summary>Conservative openGL.</summary>
  kConservativeOpenGLGraphicsDriver = 61443, // 0x0000F003
  /// <summary>Software Graphics.</summary>
  kSoftwareGraphics = 61444, // 0x0000F004
  /// <summary>Direct3D 10 option for Vista.</summary>
  kDirect3D10GraphicsDriver = 61445, // 0x0000F005
  /// <summary>Direct3D 11 option.</summary>
  kDirect3D11GraphicsDriver = 61446, // 0x0000F006
}
