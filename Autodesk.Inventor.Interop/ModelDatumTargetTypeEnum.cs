// Decompiled with JetBrains decompiler
// Type: Inventor.ModelDatumTargetTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the type of model datum target.</summary>
[Guid("C44FC7E6-82DF-4923-A9F5-1626A3B3F90D")]
public enum ModelDatumTargetTypeEnum
{
  /// <summary>Point datum target type.</summary>
  kModelDatumTargetTypePoint = 120833, // 0x0001D801
  /// <summary>Circle datum target type.</summary>
  kModelDatumTargetTypeCircle = 120834, // 0x0001D802
  /// <summary>Rectangle datum target type.</summary>
  kModelDatumTargetTypeRectangle = 120835, // 0x0001D803
}
