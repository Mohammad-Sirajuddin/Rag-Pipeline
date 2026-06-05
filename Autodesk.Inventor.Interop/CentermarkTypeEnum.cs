// Decompiled with JetBrains decompiler
// Type: Inventor.CentermarkTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the type of center mark.</summary>
[Guid("B30EEBAE-0E41-4D50-9F23-BEBD584FC5C6")]
public enum CentermarkTypeEnum
{
  /// <summary>Regular center mark.</summary>
  kRegularCentermarkType = 63233, // 0x0000F701
  /// <summary>Center mark is associated with a model work feature.</summary>
  kWorkFeatureCentermarkType = 63234, // 0x0000F702
  /// <summary>Center mark belongs to a center of gravity.</summary>
  kCenterOfGravityCentermarkType = 63237, // 0x0000F705
  /// <summary>Center mark belongs to a punch feature.</summary>
  kPunchFeatureCentermarkType = 63238, // 0x0000F706
  /// <summary>Center mark belongs to a recovered punch feature.</summary>
  kRecoveredPunchFeatureCentermarkType = 63239, // 0x0000F707
}
