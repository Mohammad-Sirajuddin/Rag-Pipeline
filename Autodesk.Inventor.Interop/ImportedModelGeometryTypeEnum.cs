// Decompiled with JetBrains decompiler
// Type: Inventor.ImportedModelGeometryTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Specifies the model geometry type.</summary>
[Guid("ED4AF510-5FAA-46CE-BA19-0BA568D96B2C")]
public enum ImportedModelGeometryTypeEnum
{
  /// <summary>Indicates solids are included.</summary>
  kSolidsModelGeometryType = 1,
  /// <summary>Indicates surfaces are included.</summary>
  kSurfacesModelGeometryType = 2,
  /// <summary>Indicates meshes are included.</summary>
  kMeshesModelGeometryType = 4,
  /// <summary>Indicates wires are included.</summary>
  kWiresModelGeometryType = 8,
}
