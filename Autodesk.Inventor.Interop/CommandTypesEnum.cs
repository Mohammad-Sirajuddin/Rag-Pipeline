// Decompiled with JetBrains decompiler
// Type: Inventor.CommandTypesEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants that stand for the different types of commands.</summary>
[Guid("AFDC9E6A-6FEA-448F-87AF-B948745D9601")]
public enum CommandTypesEnum
{
  /// <summary>Commands that can affect the geometry of the model.</summary>
  kShapeEditCmdType = 1,
  /// <summary>Commands that purely query data. These do not 'dirty' the document.</summary>
  kQueryOnlyCmdType = 2,
  /// <summary>Commands that manage file operations - e.g. File Save.</summary>
  kFileOperationsCmdType = 4,
  /// <summary>Commands that edit File Properties (a.k.a Document Properties).</summary>
  kFilePropertyEditCmdType = 8,
  /// <summary>Commands that cause this document to recalculate its contents with respect to changes that may have occurred in files it is referencing.</summary>
  kUpdateWithReferencesCmdType = 16, // 0x00000010
  /// <summary>Commands that edit data (other than File Properties) that is not directly related to the geometry of the model (e.g. color, style).</summary>
  kNonShapeEditCmdType = 32, // 0x00000020
  /// <summary>Commands that cause the document to become 'dirty'. Includes ShapeEdit, FilePropertyEdit, NonShapeEdit and UpdateWithReferences commands.</summary>
  kEditMaskCmdType = 57, // 0x00000039
  /// <summary>Commands that cause this document to change which files it references.</summary>
  kReferencesChangeCmdType = 64, // 0x00000040
  /// <summary>Commands that change the format of the data, but do not change it otherwise (e.g. from the format of one Inventor release to another).</summary>
  kSchemaChangeCmdType = 128, // 0x00000080
  /// <summary>Commands that cause model state updates (e.g. generate model state member document).</summary>
  kModelStateUpdatesCmdType = 256, // 0x00000100
  /// <summary>Commands that cause model state switch, but does not dirty the document.</summary>
  kModelStateSmudgeCmdType = 512, // 0x00000200
  /// <summary>Commands that view representation switch, but does not dirty the document.</summary>
  kViewRepSmudgeCmdType = 1024, // 0x00000400
}
