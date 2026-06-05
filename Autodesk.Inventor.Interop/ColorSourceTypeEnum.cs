// Decompiled with JetBrains decompiler
// Type: Inventor.ColorSourceTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating the source of the color in some objects.</summary>
[Guid("27A10474-763D-4388-B8DA-C14D8CD4FFDB")]
public enum ColorSourceTypeEnum
{
  /// <summary>The color of the object has been overrided.</summary>
  kOverrideColorSource = 79105, // 0x00013501
  /// <summary>The color of the object is specified by automatic color.</summary>
  kAutomaticColorSource = 79106, // 0x00013502
  /// <summary>The color of the object is specified by layer.</summary>
  kLayerColorSource = 79107, // 0x00013503
  /// <summary>The color of the object is specified by sheet.</summary>
  kSheetColorSource = 79108, // 0x00013504
}
