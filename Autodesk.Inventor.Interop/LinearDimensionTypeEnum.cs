// Decompiled with JetBrains decompiler
// Type: Inventor.LinearDimensionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the type of dimensioning to use while placing linear dimensions.</summary>
[Guid("95D1DC05-4870-4AA8-B15D-D033B90A7260")]
public enum LinearDimensionTypeEnum
{
  /// <summary>Linear regular dimension type.</summary>
  kRegularLinearDimension = 66305, // 0x00010301
  /// <summary>Linear diametric dimension type.</summary>
  kDiametricLinearDimension = 66306, // 0x00010302
  /// <summary>Linear symmetric dimension type.</summary>
  kSymmetricLinearDimension = 66307, // 0x00010303
}
