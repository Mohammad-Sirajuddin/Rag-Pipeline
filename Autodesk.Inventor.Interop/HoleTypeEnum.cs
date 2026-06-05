// Decompiled with JetBrains decompiler
// Type: Inventor.HoleTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the type of treatment given to the start of the hole.</summary>
[Guid("6F424340-5CDA-4447-B741-EC899F915821")]
public enum HoleTypeEnum
{
  /// <summary>Hole is drilled (no countersink or counterboring).</summary>
  kDrilledHole = 21505, // 0x00005401
  /// <summary>Hole is countersunk.</summary>
  kCounterSinkHole = 21506, // 0x00005402
  /// <summary>Hole is counterbored.</summary>
  kCounterBoreHole = 21507, // 0x00005403
  /// <summary>Hole is spotfaced.</summary>
  kSpotFaceHole = 21508, // 0x00005404
}
