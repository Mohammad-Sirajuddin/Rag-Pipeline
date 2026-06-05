// Decompiled with JetBrains decompiler
// Type: Inventor.OrbitTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants specifying the default orbit types.</summary>
[Guid("FB06563B-D956-466D-8C6C-5866E29DBF2B")]
public enum OrbitTypeEnum
{
  /// <summary>Free orbit.</summary>
  kFreeOrbit = 86017, // 0x00015001
  /// <summary>Constrained orbit.</summary>
  kConstrainedOrbit = 86018, // 0x00015002
}
