// Decompiled with JetBrains decompiler
// Type: Inventor.EdgeCollectionEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the collection type of edges.</summary>
[Guid("D0A9A517-4A37-4335-B5E3-9E121C2D1280")]
public enum EdgeCollectionEnum
{
  /// <summary>Constants identifying tangentially connected edges.</summary>
  kTangentiallyConnected = 27649, // 0x00006C01
  /// <summary>Constants identifying concave edges.</summary>
  kAllConcave = 27650, // 0x00006C02
  /// <summary>Constants identifying convex edges.</summary>
  kAllConvex = 27651, // 0x00006C03
  /// <summary>Constants identifying undefined edges.</summary>
  kUndefined = 27652, // 0x00006C04
}
