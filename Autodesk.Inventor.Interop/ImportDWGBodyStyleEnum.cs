// Decompiled with JetBrains decompiler
// Type: Inventor.ImportDWGBodyStyleEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>DWG body import style.</summary>
[Guid("5D5E5F58-A48E-4EB7-A4DB-5528FA0AB224")]
public enum ImportDWGBodyStyleEnum
{
  /// <summary>Do not import DWG bodies.</summary>
  kIgnoreDWGBodies = 113921, // 0x0001BD01
  /// <summary>Import DWG bodies as wireframe.</summary>
  kImportDWGBodiesAsWireframe = 113922, // 0x0001BD02
}
