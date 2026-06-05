// Decompiled with JetBrains decompiler
// Type: Inventor.ColorBindingEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying kind of application of the colors in the associated color-set.</summary>
[Guid("F574C27D-8FD7-11D4-8DF4-0010B547BBF8")]
public enum ColorBindingEnum
{
  /// <summary>First color used for the first vertex, the second color is used for the second vertex, ...</summary>
  kPerVertexColors = 19457, // 0x00004C01
  /// <summary>First color used for the first strip of vertices, the second used for the second strip, ...</summary>
  kPerStripColors = 19458, // 0x00004C02
  /// <summary>First color used for the first logically complete item in the primitive being defined (triangle, line segment, etc.).</summary>
  kPerItemColors = 19459, // 0x00004C03
  /// <summary>First color used for the entire graphics primitive.</summary>
  kOverallColor = 19460, // 0x00004C04
}
