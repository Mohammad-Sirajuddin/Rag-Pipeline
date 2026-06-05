// Decompiled with JetBrains decompiler
// Type: Inventor.IdentificationLinePlacementEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants that define the identification line placement types.</summary>
[Guid("1BBD7028-75A0-458E-99E3-2407EEA4A33D")]
public enum IdentificationLinePlacementEnum
{
  /// <summary>No identification line.</summary>
  kNoIdentificationLine = 122881, // 0x0001E001
  /// <summary>Identification line above the reference line.</summary>
  kIdentificationLineAbove = 122882, // 0x0001E002
  /// <summary>Identification line below the reference line.</summary>
  kIdentificationLineBelow = 122883, // 0x0001E003
}
