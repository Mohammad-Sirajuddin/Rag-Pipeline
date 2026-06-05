// Decompiled with JetBrains decompiler
// Type: Inventor.ControlDefinitionEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The ControlDefinitionEvents object supports a set of properties and events used to work with command inputs.</summary>
[CoClass(typeof (ControlDefinitionEventsClass))]
[Guid("4CF7D720-1E41-4049-8C1A-70C980D11667")]
[ComImport]
public interface ControlDefinitionEvents : 
  ControlDefinitionEventsObject,
  ControlDefinitionEventsSink_Event
{
}
