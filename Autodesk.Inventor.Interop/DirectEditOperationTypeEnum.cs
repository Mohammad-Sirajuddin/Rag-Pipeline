// Decompiled with JetBrains decompiler
// Type: Inventor.DirectEditOperationTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the type of direct edit operation.</summary>
[Guid("6443DBBF-B024-4D6C-B7DA-43EBF527692B")]
public enum DirectEditOperationTypeEnum
{
  /// <summary>Direct edit move operation.</summary>
  kDirectEditMoveOperationType = 105729, // 0x00019D01
  /// <summary>Direct edit size operation.</summary>
  kDirectEditSizeOperationType = 105730, // 0x00019D02
  /// <summary>Direct edit rotate operation.</summary>
  kDirectEditRotateOperationType = 105731, // 0x00019D03
  /// <summary>Direct edit delete operation.</summary>
  kDirectEditDeleteOperationType = 105732, // 0x00019D04
  /// <summary>Direct edit unknown operation.</summary>
  kDirectEditUnknownOperationType = 105733, // 0x00019D05
  /// <summary>Direct edit Scale operation.</summary>
  kDirectEditScaleOperationType = 105734, // 0x00019D06
}
