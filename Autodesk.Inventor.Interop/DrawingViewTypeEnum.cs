// Decompiled with JetBrains decompiler
// Type: Inventor.DrawingViewTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Drawing View Type.</summary>
[Guid("4F589650-207C-11D4-B7A5-0060B0F159EF")]
public enum DrawingViewTypeEnum
{
  /// <summary>Specifies the default View. The more strongly typed value is returned in a query.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kDefaultDrawingViewType = 10497, // 0x00002901
  /// <summary>View with customized camera setting.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kCustomDrawingViewType = 10498, // 0x00002902
  /// <summary>View is an auxiliary one.</summary>
  kAuxiliaryDrawingViewType = 10499, // 0x00002903
  /// <summary>View is an OLE attachment.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kOLEAttachmentDrawingViewType = 10500, // 0x00002904
  /// <summary>View with the camera set to one of the standard orthogonal views (Top, Iso, etc.).</summary>
  kStandardDrawingViewType = 10501, // 0x00002905
  /// <summary>View is a detail of a portion of the document contents.</summary>
  kDetailDrawingViewType = 10502, // 0x00002906
  /// <summary>View is a section.</summary>
  kSectionDrawingViewType = 10503, // 0x00002907
  /// <summary>View is a projected one.</summary>
  kProjectedDrawingViewType = 10504, // 0x00002908
  /// <summary>View is a draft one.</summary>
  kDraftDrawingViewType = 10505, // 0x00002909
  /// <summary>View is an associative draft one.</summary>
  kAssociativeDraftDrawingViewType = 10506, // 0x0000290A
  /// <summary>View is an overlay one.</summary>
  kOverlayDrawingViewType = 10507, // 0x0000290B
}
