// Decompiled with JetBrains decompiler
// Type: Inventor.DrawingViewEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Call-back or 'outgoing' sink interface through which Inventor fires the DrawingView Events. See the article in the overviews section.</summary>
[Guid("1DA08DFE-88EB-4ABE-8FA8-34FD098D65AA")]
[CoClass(typeof (DrawingViewEventsClass))]
[ComImport]
public interface DrawingViewEvents : DrawingViewEventsObject, DrawingViewEventsSink_Event
{
}
