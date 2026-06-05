// Decompiled with JetBrains decompiler
// Type: Inventor.TriadEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Event object that provides Triad (3D Move/Rotate tool) events.</summary>
[Guid("0466D05C-72BF-45E4-A1C6-3FA76AF8812C")]
[CoClass(typeof (TriadEventsClass))]
[ComImport]
public interface TriadEvents : TriadEventsObject, TriadEventsSink_Event
{
}
