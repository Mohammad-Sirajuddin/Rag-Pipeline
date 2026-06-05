// Decompiled with JetBrains decompiler
// Type: Inventor.MiniToolbarDropdown
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The MiniToolbarDropdown object represents a dropdown control within a MiniToolbar. The pictures below illustrate various types of drop downs. </summary>
[Guid("7DF3C716-A1C7-4D3F-83C0-5D06A3D7F05C")]
[CoClass(typeof (MiniToolbarDropdownClass))]
[ComImport]
public interface MiniToolbarDropdown : MiniToolbarDropdownObject, MiniToolbarDropdownSink_Event
{
}
