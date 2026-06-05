// Decompiled with JetBrains decompiler
// Type: Inventor.MeasureEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The MeasureEvents object provides the ability to invoke the measure and show dimension commands during InteractionEvents.</summary>
[Guid("6AAD65B4-5F61-42C1-830A-A45C60809D76")]
[CoClass(typeof (MeasureEventsClass))]
[ComImport]
public interface MeasureEvents : MeasureEventsObject, MeasureEventsSink_Event
{
}
