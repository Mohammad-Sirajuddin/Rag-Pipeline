// Decompiled with JetBrains decompiler
// Type: Inventor.InteractionEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The InteractionEvents object provides the ability to obtain input from the user. This includes selecting objects, various mouse inputs, and using the keyboard.</summary>
[Guid("68D1E13F-F6A4-47FD-AAC0-5545A57B712B")]
[CoClass(typeof (InteractionEventsClass))]
[ComImport]
public interface InteractionEvents : InteractionEventsObject, InteractionEventsSink_Event
{
}
