// Decompiled with JetBrains decompiler
// Type: Inventor.InteractiveContactSurfacesEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the type of surfaces for interactive contact analysis.</summary>
[Guid("5EB08C8B-D7F8-4248-9720-8B0AB41DCEF2")]
public enum InteractiveContactSurfacesEnum
{
  /// <summary>Takes into account all surfaces.</summary>
  kAllSurfacesInteractiveContact = 65025, // 0x0000FE01
  /// <summary>Takes into account most surfaces except for some fillets(blends).</summary>
  kGeneralSurfacesInteractiveContact = 65026, // 0x0000FE02
  /// <summary>Ignores non-analytic surfaces.</summary>
  kSimpleSurfacesInteractiveContact = 65027, // 0x0000FE03
}
