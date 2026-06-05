// Decompiled with JetBrains decompiler
// Type: Inventor.BaseFeatureOutputTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants indicating the desired result type.</summary>
[Guid("68D15BBC-5DD5-4AE9-ACBA-2F6FDDDCE155")]
public enum BaseFeatureOutputTypeEnum
{
  /// <summary>Specifies that the result is to be one or more work surfaces.</summary>
  kSurfaceOutputType = 90113, // 0x00016001
  /// <summary>Specifies that the result is to be a solid.</summary>
  kSolidOutputType = 90114, // 0x00016002
  /// <summary>Specifies that a composite non-parametric base feature is to be created that contains multiple bodies.</summary>
  kCompositeOutputType = 90115, // 0x00016003
}
