// Decompiled with JetBrains decompiler
// Type: Inventor.PrintOrientationEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants denoting the orientation of the print.</summary>
[Guid("2FB73686-E838-4DD0-906D-D68BA991F758")]
public enum PrintOrientationEnum
{
  /// <summary>Print with Portrait orientation.</summary>
  kPortraitOrientation = 13569, // 0x00003501
  /// <summary>Print with Landscape orientation.</summary>
  kLandscapeOrientation = 13570, // 0x00003502
  /// <summary>Default setting for print orientation.</summary>
  kDefaultOrientation = 13571, // 0x00003503
}
