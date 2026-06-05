// Decompiled with JetBrains decompiler
// Type: Inventor.ContentFamilyTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating type of Content Center Family.</summary>
[Guid("782F0F4C-E8AF-41B3-B907-237879FA1D2C")]
public enum ContentFamilyTypeEnum
{
  /// <summary>This Family is a Inventor Part Family.</summary>
  kContentPartFamily = 1,
  /// <summary>This Family is a Inventor Feature Family.</summary>
  kContentFeatureFamily = 2,
}
