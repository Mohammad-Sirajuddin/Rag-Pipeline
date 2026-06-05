// Decompiled with JetBrains decompiler
// Type: Inventor.ImportedWorkGeometryTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Specifies the work geometry type.</summary>
[Guid("208EA2FA-8D8F-4A1B-9BAB-41F2AFE65FEC")]
public enum ImportedWorkGeometryTypeEnum
{
  /// <summary>Indicates work planes are included.</summary>
  kWorkPlanesWorkGeometryType = 1,
  /// <summary>Indicates work points are included.</summary>
  kWorkPointsWorkGeometryType = 2,
  /// <summary>Indicates work axes are included.</summary>
  kWorkAxesWorkGeometryType = 4,
}
