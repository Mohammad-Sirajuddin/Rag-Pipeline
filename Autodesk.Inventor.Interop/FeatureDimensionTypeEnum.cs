// Decompiled with JetBrains decompiler
// Type: Inventor.FeatureDimensionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the type of dimensioning to use while placing linear dimensions.</summary>
[Guid("A0FC898A-B51A-4CEB-8F67-A6BBCB7F5FD9")]
public enum FeatureDimensionTypeEnum
{
  /// <summary>Angle feature dimension type.</summary>
  kAngleFeatureDimension = 93185, // 0x00016C01
  /// <summary>CircularCount feature dimension type.</summary>
  kCircularCountFeatureDimension = 93186, // 0x00016C02
  /// <summary>Hole feature dimension type.</summary>
  kHoleFeatureDimension = 93187, // 0x00016C03
  /// <summary>Linear feature dimension type.</summary>
  kLinearFeatureDimension = 93188, // 0x00016C04
  /// <summary>Radial feature dimension type.</summary>
  kRadialFeatureDimension = 93189, // 0x00016C05
  /// <summary>RectangularCount feature dimension type.</summary>
  kRectangularCountFeatureDimension = 93190, // 0x00016C06
  /// <summary>AlongEdge feature dimension type.</summary>
  kAlongEdgeFeatureDimension = 93191, // 0x00016C07
}
