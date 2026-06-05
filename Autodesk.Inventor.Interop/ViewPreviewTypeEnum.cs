// Decompiled with JetBrains decompiler
// Type: Inventor.ViewPreviewTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>preview type for drawing views.</summary>
[Guid("8FE8E23E-9229-4542-ABC0-CE0433681544")]
public enum ViewPreviewTypeEnum
{
  /// <summary>All components view preview type.</summary>
  kAllComponentsViewPreview = 70657, // 0x00011401
  /// <summary>Partial view preview type.</summary>
  kPartialViewPreview = 70658, // 0x00011402
  /// <summary>Bounding box view preview type.</summary>
  kBoundingBoxViewPreview = 70659, // 0x00011403
}
