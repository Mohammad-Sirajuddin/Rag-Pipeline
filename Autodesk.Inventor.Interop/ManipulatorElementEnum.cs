// Decompiled with JetBrains decompiler
// Type: Inventor.ManipulatorElementEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Manipulator element type enum.</summary>
[Guid("6341E78E-1135-4A2B-BCB6-4FE0EB984972")]
public enum ManipulatorElementEnum
{
  /// <summary>Toggle All manipulator elements.</summary>
  kAllManipulatorElements = 0,
  /// <summary>Toggle global translation element.</summary>
  kManipulatorOriginTranslationElement = 1,
  /// <summary>Toggle X axis translation element.</summary>
  kManipulatorXTranslationElement = 2,
  /// <summary>Toggle Y axis translation element.</summary>
  kManipulatorYTranslationElement = 4,
  /// <summary>Toggle Z axis translation element.</summary>
  kManipulatorZTranslationElement = 8,
  /// <summary>Toggle XY plane translation element.</summary>
  kManipulatorXYTranslationElement = 16, // 0x00000010
  /// <summary>Toggle XZ plane translation element.</summary>
  kManipulatorXZTranslationElement = 32, // 0x00000020
  /// <summary>Toggle YZ plane translation element.</summary>
  kManipulatorYZTranslationElement = 64, // 0x00000040
  /// <summary>Toggle X axis rotation element.</summary>
  kManipulatorXRotationElement = 128, // 0x00000080
  /// <summary>Toggle Y axis rotation element.</summary>
  kManipulatorYRotationElement = 256, // 0x00000100
  /// <summary>Toggle Z axis rotation element.</summary>
  kManipulatorZRotationElement = 512, // 0x00000200
  /// <summary>Toggle global scale element.</summary>
  kManipulatorOriginScaleElement = 1024, // 0x00000400
  /// <summary>Toggle X axis scale element.</summary>
  kManipulatorXScaleElement = 2048, // 0x00000800
  /// <summary>Toggle Y axis scale element.</summary>
  kManipulatorYScaleElement = 4096, // 0x00001000
  /// <summary>Toggle Z axis scale element.</summary>
  kManipulatorZScaleElement = 8192, // 0x00002000
  /// <summary>Toggle XY plane scale element.</summary>
  kManipulatorXYScaleElement = 16384, // 0x00004000
  /// <summary>Toggle XZ plane scale element.</summary>
  kManipulatorXZScaleElement = 32768, // 0x00008000
  /// <summary>Toggle YZ plane scale element.</summary>
  kManipulatorYZScaleElement = 65536, // 0x00010000
}
