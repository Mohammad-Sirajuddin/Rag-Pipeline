// Decompiled with JetBrains decompiler
// Type: Inventor.GeometricCharacteristicEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the geometric characteristic types.</summary>
[Guid("20A8F412-590D-4BBA-9978-E5F807FAF601")]
public enum GeometricCharacteristicEnum
{
  /// <summary>Straightness geometric characteristic.</summary>
  kStraightness = 1,
  /// <summary>Flatness geometric characteristic.</summary>
  kFlatness = 2,
  /// <summary>Circularity geometric characteristic.</summary>
  kCircularity = 4,
  /// <summary>Profile of anyline geometric characteristic.</summary>
  kProfileOfAnyLine = 8,
  /// <summary>Profile of any surface geometric characteristic.</summary>
  kProfileOfAnySurface = 16, // 0x00000010
  /// <summary>Angularity geometric characteristic.</summary>
  kAngularity = 32, // 0x00000020
  /// <summary>Perpendicularity geometric characteristic.</summary>
  kPerpendicularity = 64, // 0x00000040
  /// <summary>Parallelism geometric characteristic.</summary>
  kParallelism = 128, // 0x00000080
  /// <summary>Position geometric characteristic.</summary>
  kPosition = 256, // 0x00000100
  /// <summary>Concentricity and coaxiality geometric characteristic.</summary>
  kConcentricityAndCoaxiality = 512, // 0x00000200
  /// <summary>Circular runout geometric characteristic.</summary>
  kCircularRunout = 1024, // 0x00000400
  /// <summary>Symmetry geometric characteristic.</summary>
  kSymmetry = 2048, // 0x00000800
  /// <summary>Total runout geometric characteristic.</summary>
  kTotalRunout = 4096, // 0x00001000
  /// <summary>Cylindricity geometric characteristic.</summary>
  kCylindricity = 8192, // 0x00002000
  /// <summary>Parallel profile geometric characteristic.</summary>
  kParallelProfile = 16384, // 0x00004000
  /// <summary>Axis intersection geometric characteristic.</summary>
  kAxisIntersection = 32768, // 0x00008000
  /// <summary>Circular runout filled geometric characteristic.</summary>
  kCircularRunoutFilled = 65536, // 0x00010000
  /// <summary>Total runout filled geometric characteristic.</summary>
  kTotalRunoutFilled = 131072, // 0x00020000
  /// <summary>Profile of a section geometric characteristic.</summary>
  kProfileOfASection = 262144, // 0x00040000
  /// <summary>Axiality geometric characteristic.</summary>
  kAxiality = 524288, // 0x00080000
}
