// Decompiled with JetBrains decompiler
// Type: Inventor.ChamferDefinitionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the definition type of a chamfer.</summary>
[Guid("992928A8-DDF3-4BA4-980B-304D004C16EE")]
public enum ChamferDefinitionTypeEnum
{
  /// <summary>Constants identifying the definition of a chamfer using one distance.</summary>
  kDistance = 26881, // 0x00006901
  /// <summary>Constants identifying the definition of a chamfer using a distance and an angle.</summary>
  kDistanceAndAngle = 26882, // 0x00006902
  /// <summary>Constants identifying the definition of a chamfer using two distances.</summary>
  kTwoDistances = 26883, // 0x00006903
}
