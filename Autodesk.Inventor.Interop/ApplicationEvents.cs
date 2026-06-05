// Decompiled with JetBrains decompiler
// Type: Inventor.ApplicationEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Inventor::ApplicationEventsSink</summary>
[CoClass(typeof (ApplicationEventsClass))]
[Guid("6ED45F3A-BAF4-41FE-8907-970BB3CA48DF")]
[ComImport]
public interface ApplicationEvents : ApplicationEventsObject, ApplicationEventsSink_Event
{
}
