// Decompiled with JetBrains decompiler
// Type: Inventor.ExitTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating the environment to exit to.</summary>
[Guid("B1C846FC-5905-4B7D-8DE9-85D8FAF225FF")]
public enum ExitTypeEnum
{
  /// <summary>Exit to the previous environment.</summary>
  kExitToPrevious = 63745, // 0x0000F901
  /// <summary>Exit to the parent environment.</summary>
  kExitToParent = 63746, // 0x0000F902
  /// <summary>Exit to the top environment.</summary>
  kExitToTop = 63747, // 0x0000F903
}
