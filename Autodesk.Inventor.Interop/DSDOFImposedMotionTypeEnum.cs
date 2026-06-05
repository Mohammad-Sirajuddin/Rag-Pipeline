// Decompiled with JetBrains decompiler
// Type: Inventor.DSDOFImposedMotionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Type of imposed motion.</summary>
[Guid("18FB05D1-158E-4C0C-976C-108EBDEF5691")]
public enum DSDOFImposedMotionTypeEnum
{
  /// <summary>position.</summary>
  kPositionImposeMotion = 96513, // 0x00017901
  /// <summary>velocity.</summary>
  kVelocityImposeMotion = 96514, // 0x00017902
  /// <summary>acceleration.</summary>
  kAccelerationImposeMotion = 96515, // 0x00017903
  /// <summary>no.</summary>
  kNoImposeMotion = 96516, // 0x00017904
}
