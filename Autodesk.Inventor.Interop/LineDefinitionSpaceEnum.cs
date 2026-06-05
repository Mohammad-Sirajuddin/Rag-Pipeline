// Decompiled with JetBrains decompiler
// Type: Inventor.LineDefinitionSpaceEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating various line font definition space types.</summary>
[Guid("464CC320-B8C7-410C-9773-82F6C2D6BDC9")]
public enum LineDefinitionSpaceEnum
{
  /// <summary>Screen Space type.</summary>
  kScreenSpace = 49921, // 0x0000C301
  /// <summary>Model Space type.</summary>
  kModelSpace = 49922, // 0x0000C302
  /// <summary>Hybrid Space type.</summary>
  kHybridSpace = 49923, // 0x0000C303
}
