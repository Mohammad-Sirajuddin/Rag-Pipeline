// Decompiled with JetBrains decompiler
// Type: Inventor.LightDefinitionTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Light definition type enum.</summary>
[Guid("62D0C191-C18F-48DD-B209-E9894B66BE30")]
public enum LightDefinitionTypeEnum
{
  /// <summary>Directinal light.</summary>
  kDirectionalLight = 53249, // 0x0000D001
  /// <summary>Point light.</summary>
  kPointLight = 53250, // 0x0000D002
  /// <summary>Spot light.</summary>
  kSpotLight = 53251, // 0x0000D003
}
