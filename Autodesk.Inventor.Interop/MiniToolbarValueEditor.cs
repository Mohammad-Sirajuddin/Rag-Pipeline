// Decompiled with JetBrains decompiler
// Type: Inventor.MiniToolbarValueEditor
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The MiniToolbarValueEditor object represents a value edit control within a MiniToolbar.</summary>
[CoClass(typeof (MiniToolbarValueEditorClass))]
[Guid("4E97BC3C-1235-44DE-8B31-571FA40955B5")]
[ComImport]
public interface MiniToolbarValueEditor : 
  MiniToolbarValueEditorObject,
  MiniToolbarValueEditorSink_Event
{
}
