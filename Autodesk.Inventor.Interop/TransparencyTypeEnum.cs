// Decompiled with JetBrains decompiler
// Type: Inventor.TransparencyTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants specifying the transparency quality.</summary>
[Guid("D0BCBBCF-8F88-4662-B2F9-80A75E3AF676")]
public enum TransparencyTypeEnum
{
  /// <summary>Provides a high quality transparency display that is achieved by averaging the colors of overlapping objects.</summary>
  kBlendingTransparency = 58625, // 0x0000E501
  /// <summary>Provides a lower quality transparency display that is achieved by using a pattern that allows the color of the hidden object to show through.</summary>
  kScreenDoorTransparency = 58626, // 0x0000E502
}
