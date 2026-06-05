// Decompiled with JetBrains decompiler
// Type: Inventor.SweepProfileScalingEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the type of profile scaling for the sweep feature.</summary>
[Guid("B791B822-BA66-44DD-BD99-09D2CFD9D307")]
public enum SweepProfileScalingEnum
{
  /// <summary>Profile scaled along both X and Y axes.</summary>
  kXYProfileScaling = 59393, // 0x0000E801
  /// <summary>Profile scaled along X axis only.</summary>
  kXProfileScaling = 59394, // 0x0000E802
  /// <summary>No scaling for profile.</summary>
  kNoProfileScaling = 59395, // 0x0000E803
}
