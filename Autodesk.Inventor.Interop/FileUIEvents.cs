// Decompiled with JetBrains decompiler
// Type: Inventor.FileUIEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The FileUIEvents object supports a set of events that are fired when the user is creating, inserting, opening and saving files.</summary>
[CoClass(typeof (FileUIEventsClass))]
[Guid("C4F1B40A-B7A7-4F92-A9A4-CF8B1DDDE124")]
[ComImport]
public interface FileUIEvents : FileUIEventsObject, FileUIEventsSink_Event
{
}
