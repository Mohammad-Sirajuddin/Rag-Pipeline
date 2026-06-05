// Decompiled with JetBrains decompiler
// Type: Inventor.InsertionLocationTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Input the InsertionLocationTypeEnum indicating where to position the DragNodes.</summary>
[Guid("9A2278B3-4F2A-4D3F-9894-717A379A79F9")]
public enum InsertionLocationTypeEnum
{
  /// <summary>The insertion location is before the target node.</summary>
  kInsertBefore,
  /// <summary>The insertion location is after the target node.</summary>
  kInsertAfter,
  /// <summary>The insertion location is under the target node.</summary>
  kInsertUnder,
}
