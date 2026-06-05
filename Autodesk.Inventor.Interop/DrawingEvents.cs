// Decompiled with JetBrains decompiler
// Type: Inventor.DrawingEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The DrawingEvents object provides drawing event notification, such as onRetrieveDimensions.</summary>
[CoClass(typeof (DrawingEventsClass))]
[Guid("27716230-E826-46E8-90FB-923D38D6F6F8")]
[ComImport]
public interface DrawingEvents : DrawingEventsObject, DrawingEventsSink_Event
{
}
