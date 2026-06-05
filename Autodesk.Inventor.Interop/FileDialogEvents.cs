// Decompiled with JetBrains decompiler
// Type: Inventor.FileDialogEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The FileDialogEvents object hosts events related to the FileDialog.</summary>
[Guid("5993FFB7-877A-4AFA-9BAA-73D627DE0D39")]
[CoClass(typeof (FileDialogEventsClass))]
[ComImport]
public interface FileDialogEvents : FileDialogEventsObject, FileDialogEventsSink_Event
{
}
