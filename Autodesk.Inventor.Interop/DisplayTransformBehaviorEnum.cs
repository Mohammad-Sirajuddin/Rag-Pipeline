// Decompiled with JetBrains decompiler
// Type: Inventor.DisplayTransformBehaviorEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Optional display options for Client Graphics primitives.</summary>
[Guid("A057BEE8-6CB8-11D5-8E49-0010B547BBF8")]
public enum DisplayTransformBehaviorEnum
{
  /// <summary>Keep primitive aligned with the camera.</summary>
  kFrontFacing = 26113, // 0x00006601
  /// <summary>Keep primitive constant size on the screen.</summary>
  kPixelScaling = 26114, // 0x00006602
  /// <summary>Keep primitive camera aligned and constant size.</summary>
  kFrontFacingAndPixelScaling = 26115, // 0x00006603
  /// <summary>Remove display options from primitive.</summary>
  kNoTransformBehaviors = 26116, // 0x00006604
}
