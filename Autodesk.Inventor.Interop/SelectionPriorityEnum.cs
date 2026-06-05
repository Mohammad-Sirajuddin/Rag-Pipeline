// Decompiled with JetBrains decompiler
// Type: Inventor.SelectionPriorityEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the type of selection priority.</summary>
[Guid("CD2D41D2-A33C-422E-828A-18F0E68E0706")]
public enum SelectionPriorityEnum
{
  /// <summary>Feature selection priority.</summary>
  kFeatureSelectionPriority = 67585, // 0x00010801
  /// <summary>Sketch selection priority.</summary>
  kSketchSelectionPriority = 67586, // 0x00010802
  /// <summary>Edge and face selection priority.</summary>
  kEdgeAndFaceSelectionPriority = 67587, // 0x00010803
  /// <summary>Group selection priority.</summary>
  kGroupSelectionPriority = 67588, // 0x00010804
  /// <summary>Wire selection priority.</summary>
  kWireSelectionPriority = 67589, // 0x00010805
  /// <summary>Component selection priority.</summary>
  kComponentSelectionPriority = 67590, // 0x00010806
  /// <summary>Part selection priority.</summary>
  kPartSelectionPriority = 67591, // 0x00010807
  /// <summary>Edge selection priority.</summary>
  kEdgeSelectionPriority = 67592, // 0x00010808
  /// <summary>Body selection priority.</summary>
  kBodySelectionPriority = 67593, // 0x00010809
  /// <summary>Annotation selection priority.</summary>
  kAnnotationSelectionPriority = 67594, // 0x0001080A
}
