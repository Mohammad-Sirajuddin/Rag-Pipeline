// Decompiled with JetBrains decompiler
// Type: Inventor.DefaultNonInventorDWGFileOpenBehaviorEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Default file open behavior for non-inventor DWG files.</summary>
[Guid("C212A959-BA62-4FAD-B1D3-C17F2DA06C65")]
public enum DefaultNonInventorDWGFileOpenBehaviorEnum
{
  /// <summary>Regularopen non-inventor DWG file type.</summary>
  kRegularOpenNonInventorDWGFile = 70145, // 0x00011201
  /// <summary>Import non-inventor DWG file type.</summary>
  kImportNonInventorDWGFile = 70146, // 0x00011202
}
