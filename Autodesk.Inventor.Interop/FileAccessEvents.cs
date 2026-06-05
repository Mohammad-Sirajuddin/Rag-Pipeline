// Decompiled with JetBrains decompiler
// Type: Inventor.FileAccessEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The FileAccessEvents object supports a set of properties and events used to get access to files.</summary>
[Guid("3D67DF18-9BC6-4470-A9E3-C820CB4E821C")]
[CoClass(typeof (FileAccessEventsClass))]
[ComImport]
public interface FileAccessEvents : FileAccessEventsObject, FileAccessEventsSink_Event
{
}
