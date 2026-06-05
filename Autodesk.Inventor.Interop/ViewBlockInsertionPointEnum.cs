// Decompiled with JetBrains decompiler
// Type: Inventor.ViewBlockInsertionPointEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Type to specify default insertion point for a view block.</summary>
[Guid("1CCE636B-504C-43DC-B85B-068BA50080E4")]
public enum ViewBlockInsertionPointEnum
{
  /// <summary>Use view center as insertion point.</summary>
  kViewCenterInsertion = 86785, // 0x00015301
  /// <summary>Use model origin as insertion point.</summary>
  kModelOriginInsertion = 86786, // 0x00015302
}
