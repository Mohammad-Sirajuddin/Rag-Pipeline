// Decompiled with JetBrains decompiler
// Type: Inventor.MouseButtonEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enumeration of the buttons on a mouse.</summary>
[Guid("5FE261CB-13CE-48A2-9731-49C061642976")]
public enum MouseButtonEnum
{
  /// <summary>No mouse button.</summary>
  kNoneMouseButton = 0,
  /// <summary>Left mouse button.</summary>
  kLeftMouseButton = 1,
  /// <summary>Right mouse button.</summary>
  kRightMouseButton = 2,
  /// <summary>Middle mouse button.</summary>
  kMiddleMouseButton = 4,
}
