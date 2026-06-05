// Decompiled with JetBrains decompiler
// Type: Inventor.UnfoldMethodTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the UnfoldMethod Type.</summary>
[Guid("EE924634-486D-4E5D-8CBD-C40C531C7FD8")]
public enum UnfoldMethodTypeEnum
{
  /// <summary>Constant identifying Linear UnfoldMethod.</summary>
  kLinearUnfoldMethod = 28673, // 0x00007001
  /// <summary>Constant identifying Bend Table UnfoldMethod.</summary>
  kBendTableUnfoldMethod = 28674, // 0x00007002
  /// <summary>Constant identifying Custom Equation UnfoldMethod.</summary>
  kCustomEquationUnfoldMethod = 28675, // 0x00007003
}
