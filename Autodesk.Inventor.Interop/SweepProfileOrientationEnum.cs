// Decompiled with JetBrains decompiler
// Type: Inventor.SweepProfileOrientationEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the orientation of the profile for sweep feature.</summary>
[Guid("3F4CAC01-D038-490D-9061-9EF6DB007D48")]
public enum SweepProfileOrientationEnum
{
  /// <summary>Normal to path.</summary>
  kNormalToPath = 59649, // 0x0000E901
  /// <summary>Parallel to original profile.</summary>
  kParallelToOriginalProfile = 59650, // 0x0000E902
  /// <summary>Align to vector.</summary>
  kAlignToVector = 59651, // 0x0000E903
}
