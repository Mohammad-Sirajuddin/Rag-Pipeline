// Decompiled with JetBrains decompiler
// Type: Inventor.StylesLibraryAccessEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Styles Library Access.</summary>
[Guid("62A2561B-3438-4D1D-B2F0-79DF541C21D8")]
public enum StylesLibraryAccessEnum
{
  /// <summary>Styles Library is accessible, though styles can only be read from the library but not written to.</summary>
  kReadOnlyStylesLibraryAccess = 54017, // 0x0000D301
  /// <summary>Styles Library is accessible, and styles can be read from and written into the library.</summary>
  kReadWriteStylesLibraryAccess = 54018, // 0x0000D302
  /// <summary>Styles Library is not accessible.</summary>
  [TypeLibVar(TypeLibVarFlags.FHidden)] kNoStylesLibraryAccess = 54019, // 0x0000D303
}
