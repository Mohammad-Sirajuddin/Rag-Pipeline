// Decompiled with JetBrains decompiler
// Type: Inventor.FaceCollectionEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying the collection type of faces.</summary>
[Guid("99372FF5-6415-4D28-AF2A-3BB6AFDD2C57")]
public enum FaceCollectionEnum
{
  /// <summary>Constants identifying tangentially connected faces.</summary>
  kFaceTangentiallyConnected = 40961, // 0x0000A001
  /// <summary>Constants identifying undefined faces.</summary>
  kFaceUndefined = 40962, // 0x0000A002
}
