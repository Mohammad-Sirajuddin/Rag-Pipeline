// Decompiled with JetBrains decompiler
// Type: Inventor.EmbossTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the type of emboss feature.</summary>
[Guid("232F3CCD-8E04-497D-9B5E-8AF8F67CB889")]
public enum EmbossTypeEnum
{
  /// <summary>Emboss from face.</summary>
  kEmbossFromFace = 67329, // 0x00010701
  /// <summary>Engrave from face.</summary>
  kEngraveFromFace = 67330, // 0x00010702
  /// <summary>EmbossEngrave from plane.</summary>
  kEmbossEngraveFromPlane = 67331, // 0x00010703
}
