// Decompiled with JetBrains decompiler
// Type: Inventor.SketchCreationOnNewPartEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants enumerating the options for sketch creation.</summary>
[Guid("EE2E6AB7-325F-48D6-910A-8A718D6A05A3")]
public enum SketchCreationOnNewPartEnum
{
  /// <summary>No New Sketch will be created.</summary>
  kNoNewSketchCreation = 55041, // 0x0000D701
  /// <summary>Create a new Sketch on XY plane.</summary>
  kXYPlaneSketchCreation = 55042, // 0x0000D702
  /// <summary>Create a new Sketch on YZ plane.</summary>
  kYZPlaneSketchCreation = 55043, // 0x0000D703
  /// <summary>Create a new Sketch on XZ plane.</summary>
  kXZPlaneSketchCreation = 55044, // 0x0000D704
}
