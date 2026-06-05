// Decompiled with JetBrains decompiler
// Type: Inventor.FastenerFitType
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants info for hole clearance.</summary>
[Guid("EB5093D5-6EA0-4B0F-B699-4BFF39EDF8AC")]
public enum FastenerFitType
{
  /// <summary>Hole is drilled (no countersink or counterboring).</summary>
  kCloseFitType = 84072097, // 0x0502D6A1
  /// <summary>Hole is counterbored.</summary>
  kLooseFitType = 84072098, // 0x0502D6A2
  /// <summary>Hole is countersunk.</summary>
  kNormalFitType = 84072099, // 0x0502D6A3
}
