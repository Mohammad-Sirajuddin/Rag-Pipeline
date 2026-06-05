// Decompiled with JetBrains decompiler
// Type: Inventor.MarkedViewDataTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>MarkedView data type enum.</summary>
[Guid("3032041F-FD7B-4F6B-A0B7-A0135910C76C")]
public enum MarkedViewDataTypeEnum
{
  /// <summary>none data type.</summary>
  kMarkedViewNoneDataType = 0,
  /// <summary>Visibility data type.</summary>
  kMarkedViewVisibilityDataType = 1,
  /// <summary>Appearance data type.</summary>
  kMarkedViewAppearanceDataType = 2,
  /// <summary>Transformation data type.</summary>
  kMarkedViewTransformationDataType = 4,
  /// <summary>Trail data type.</summary>
  kMarkedViewTrailDataType = 8,
  /// <summary>All data type.</summary>
  kMarkedViewAllDataType = 15, // 0x0000000F
}
