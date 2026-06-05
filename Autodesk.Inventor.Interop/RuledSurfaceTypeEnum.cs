// Decompiled with JetBrains decompiler
// Type: Inventor.RuledSurfaceTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum describes the RuledSurfaceFeature type.</summary>
[Guid("F1B4FCB1-B254-403B-80E7-4BE52791CEDF")]
public enum RuledSurfaceTypeEnum
{
  /// <summary>Fixed edge face draft definition type.</summary>
  kNormalRuledSurfaceType = 110337, // 0x0001AF01
  /// <summary>Fixed plane face draft definition type.</summary>
  kTangentRuledSurfaceType = 110338, // 0x0001AF02
  /// <summary>Parting tool face draft definition type.</summary>
  kSweepRuledSurfaceType = 110339, // 0x0001AF03
}
