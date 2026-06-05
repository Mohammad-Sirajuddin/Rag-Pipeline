// Decompiled with JetBrains decompiler
// Type: Inventor.BrowserPane
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The BrowserPane object represents an independent window or panel inside the browser that is currently associated with the active document.</summary>
[Guid("21F02BD0-F849-49E1-A1EC-A04A8F49AE05")]
[CoClass(typeof (BrowserPaneClass))]
[ComImport]
public interface BrowserPane : BrowserPaneObject, BrowserPaneSink_Event
{
}
