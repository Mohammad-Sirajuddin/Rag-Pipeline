// Decompiled with JetBrains decompiler
// Type: Inventor.OfflineImageFidelityEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the printing quality for a shaded drawing view when defer updates is active.</summary>
[Guid("095E92FA-05F5-4081-9F58-75F6B05B17D6")]
public enum OfflineImageFidelityEnum
{
  /// <summary>Printing quality of 50 dpi.</summary>
  kLowerImageFidelity = 37377, // 0x00009201
  /// <summary>Printing quality of 100 dpi.</summary>
  kStandardImageFidelity = 37378, // 0x00009202
  /// <summary>Printing quality of 150 dpi.</summary>
  kBetterImageFidelity = 37379, // 0x00009203
  /// <summary>Printing quality of 200 dpi.</summary>
  kBestImageFidelity = 37380, // 0x00009204
}
