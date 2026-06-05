// Decompiled with JetBrains decompiler
// Type: Inventor.NormalBindingEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying kind of application of the normals in the associated normal-set.</summary>
[Guid("5D2BB6D0-9336-11D4-8DF7-0010B547BBF8")]
public enum NormalBindingEnum
{
  /// <summary>First normal used for the first vertex, the second normal is used for the second vertex, ...</summary>
  kPerVertexNormals = 19713, // 0x00004D01
  /// <summary>First normal used for the first strip of vertices, the second used for the second strip, ...</summary>
  kPerStripNormals = 19714, // 0x00004D02
  /// <summary>First normal used for the first logically complete item in the primitive being defined (triangle, line segment, etc.).</summary>
  kPerItemNormals = 19715, // 0x00004D03
  /// <summary>First normal used for the entire graphics primitive.</summary>
  kOverallNormal = 19716, // 0x00004D04
}
