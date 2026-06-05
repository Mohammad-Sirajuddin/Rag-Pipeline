// Decompiled with JetBrains decompiler
// Type: Inventor.SelectEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The SelectEvents object supports a set of events that are fired when the user is selecting geometry. These events are fired when the user is selecting items from various UI elements such as the graphics window or the browser.</summary>
[Guid("21F3FEA8-2DF7-47B5-9C4C-33BB28E97D1C")]
[CoClass(typeof (SelectEventsClass))]
[ComImport]
public interface SelectEvents : SelectEventsObject, SelectEventsSink_Event
{
}
