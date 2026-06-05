// Decompiled with JetBrains decompiler
// Type: Inventor.ContentLibraryComponentTypeBits
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Bits indicating the relationship of the model to data directly stored in the library.</summary>
[Guid("5A6ED689-26E7-440C-A5A8-6B07989B1EC3")]
public enum ContentLibraryComponentTypeBits
{
  /// <summary>All of this model's parameters are driven directly off the library's database.</summary>
  kStandardContent = 1,
  /// <summary>One or more of this model's parameters are custom-provided by the end-user.</summary>
  kCustomContent = 2,
}
