// Decompiled with JetBrains decompiler
// Type: Inventor.OverConstrainedDimensionBehaviorEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating the preferred behavior when placing dimensions on overconstrained sketches.</summary>
[Guid("009091C8-BA00-4B99-A540-400BE02AE43A")]
public enum OverConstrainedDimensionBehaviorEnum
{
  /// <summary>Apply driven dimension.</summary>
  kApplyDrivenDimension = 50689, // 0x0000C601
  /// <summary>Warn of over constrained behavior.</summary>
  kWarnOfOverConstrainedCondition = 50690, // 0x0000C602
}
