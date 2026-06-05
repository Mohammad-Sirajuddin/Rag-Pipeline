// Decompiled with JetBrains decompiler
// Type: Inventor.FilletTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the type of fillet.</summary>
[Guid("6A072035-8982-402C-A830-0DF4EFCAEAE3")]
public enum FilletTypeEnum
{
  /// <summary>The Edge Fillet.</summary>
  kEdgeFillet = 61697, // 0x0000F101
  /// <summary>The Face Fillet.</summary>
  kFaceFillet = 61698, // 0x0000F102
  /// <summary>The Full Round Fillet.</summary>
  kFullRoundFillet = 61699, // 0x0000F103
}
