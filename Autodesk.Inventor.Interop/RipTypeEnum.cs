// Decompiled with JetBrains decompiler
// Type: Inventor.RipTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Defines the constants used to specify the types Rip.</summary>
[Guid("C262C7F6-ADF2-48A2-ABB2-D3A8A03C6F6E")]
public enum RipTypeEnum
{
  /// <summary>Single point rip type.</summary>
  kSinglePointRipType = 90881, // 0x00016301
  /// <summary>Point to point rip type.</summary>
  kPointToPointRipType = 90882, // 0x00016302
  /// <summary>Face extent rip type.</summary>
  kFaceExtentsRipType = 90883, // 0x00016303
}
