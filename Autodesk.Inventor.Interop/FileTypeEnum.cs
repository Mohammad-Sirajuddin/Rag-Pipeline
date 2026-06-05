// Decompiled with JetBrains decompiler
// Type: Inventor.FileTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating the type of a File.</summary>
[Guid("97596346-841E-4972-A127-668AAE78D119")]
public enum FileTypeEnum
{
  /// <summary>An unknown type of file.</summary>
  kUnknownFileType = 56321, // 0x0000DC01
  /// <summary>A part file.</summary>
  kPartFileType = 56322, // 0x0000DC02
  /// <summary>An assembly file.</summary>
  kAssemblyFileType = 56323, // 0x0000DC03
  /// <summary>A drawing file.</summary>
  kDrawingFileType = 56324, // 0x0000DC04
  /// <summary>A presentation file.</summary>
  kPresentationFileType = 56325, // 0x0000DC05
  /// <summary>A design element file.</summary>
  kDesignElementFileType = 56326, // 0x0000DC06
  /// <summary>A foreign file.</summary>
  kForeignFileType = 56327, // 0x0000DC07
  /// <summary>An associative CAD file.</summary>
  kAssociativeCADFileType = 56328, // 0x0000DC08
}
