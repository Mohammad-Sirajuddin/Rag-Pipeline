// Decompiled with JetBrains decompiler
// Type: Inventor.ContentCenterAccessOptionEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating whether the access option for CC is Inventor Desktop or Vault/Productstream.</summary>
[Guid("7DF66D52-527E-4B1B-888C-13E9BCDE317A")]
public enum ContentCenterAccessOptionEnum
{
  /// <summary>Access to CC through desktop content.</summary>
  kInventorDesktopAccess = 81153, // 0x00013D01
  /// <summary>Access to CC through remote content.</summary>
  kVaultOrProductstreamServerAccess = 81154, // 0x00013D02
}
