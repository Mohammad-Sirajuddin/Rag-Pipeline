// Decompiled with JetBrains decompiler
// Type: Inventor._SegmentLoadState
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[Guid("8220D281-5F78-4A60-B449-DE8D35A7675B")]
public enum _SegmentLoadState
{
  kNotOpenSegState = 0,
  kPreOpenedSegState = 1,
  kHalfOpenedSegState = 2,
  kOpenedSegState = 4,
  kLoadedSegState = 8,
}
