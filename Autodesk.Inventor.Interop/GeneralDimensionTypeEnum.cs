// Decompiled with JetBrains decompiler
// Type: Inventor.GeneralDimensionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating whether the dimension is a true dimension or a projected dimension.</summary>
[Guid("2E22BE8A-E249-4ADD-99BE-A8D33BEBC244")]
public enum GeneralDimensionTypeEnum
{
  /// <summary>General dimensions drawn on model planes.</summary>
  kTrueGeneralDimension = 72193, // 0x00011A01
  /// <summary>General dimensions projected to the sheet plane.</summary>
  kProjectedGeneralDimension = 72194, // 0x00011A02
}
