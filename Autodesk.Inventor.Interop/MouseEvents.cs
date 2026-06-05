// Decompiled with JetBrains decompiler
// Type: Inventor.MouseEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The MouseEvents object supports a set of events that can be received by clients who are interested in mouse input from the end-user.</summary>
[Guid("70B77812-4E3A-4499-8F8D-6AB6C6BDC5A5")]
[CoClass(typeof (MouseEventsClass))]
[ComImport]
public interface MouseEvents : MouseEventsObject, MouseEventsSink_Event
{
}
