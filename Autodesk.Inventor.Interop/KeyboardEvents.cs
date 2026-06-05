// Decompiled with JetBrains decompiler
// Type: Inventor.KeyboardEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The KeyboardEvents object supports a set of events that can be received by the client when a key on the keyboard is pressed while the InteractionEvents object has been started AND the InteractionDisabled flag is set to False.</summary>
[Guid("BD32F579-5C70-453E-BD6F-41D11EF640FD")]
[CoClass(typeof (KeyboardEventsClass))]
[ComImport]
public interface KeyboardEvents : KeyboardEventsObject, KeyboardEventsSink_Event
{
}
