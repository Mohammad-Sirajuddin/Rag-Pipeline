// Decompiled with JetBrains decompiler
// Type: Inventor.StyleLocationEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum for the different style location types.</summary>
[Guid("85C4F53B-7547-4432-AAAF-0DCDE1FBD353")]
public enum StyleLocationEnum
{
  /// <summary>style is in both local and global locations.</summary>
  kBothStyleLocation = 51201, // 0x0000C801
  /// <summary>style is only local.</summary>
  kLocalStyleLocation = 51202, // 0x0000C802
  /// <summary>style is only in the library.</summary>
  kLibraryStyleLocation = 51203, // 0x0000C803
}
