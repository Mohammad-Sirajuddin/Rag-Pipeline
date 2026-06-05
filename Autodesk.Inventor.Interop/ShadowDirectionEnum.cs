// Decompiled with JetBrains decompiler
// Type: Inventor.ShadowDirectionEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum for the different shadow direction types.</summary>
[Guid("A2BE2AEC-0A80-42C1-A136-1E69EC527045")]
public enum ShadowDirectionEnum
{
  /// <summary>shadow direction is in 45 degrees left.</summary>
  k45DegreesLeftShadowDirection = 92161, // 0x00016801
  /// <summary>shadow direction is in 45 degrees right.</summary>
  k45DegreesRightShadowDirection = 92162, // 0x00016802
  /// <summary>shadow direction is in above.</summary>
  kAboveShadowDirection = 92163, // 0x00016803
  /// <summary>shadow direction is in light one.</summary>
  kLightOneShadowDirection = 92164, // 0x00016804
  /// <summary>shadow direction is in light two.</summary>
  kLightTwoShadowDirection = 92165, // 0x00016805
  /// <summary>shadow direction is in light three.</summary>
  kLightThreeShadowDirection = 92166, // 0x00016806
  /// <summary>shadow direction is in light four.</summary>
  kLightFourShadowDirection = 92167, // 0x00016807
  /// <summary>shadow direction is in Environment.</summary>
  kEnvironmentShadowDirection = 92168, // 0x00016808
}
