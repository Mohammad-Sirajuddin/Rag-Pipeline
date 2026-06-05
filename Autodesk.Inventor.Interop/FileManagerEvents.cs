// Decompiled with JetBrains decompiler
// Type: Inventor.FileManagerEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The FileManagerEvents object provides access to file events, such as file deletion.</summary>
[Guid("C029F46A-865A-4466-BE55-DF72750C8865")]
[CoClass(typeof (FileManagerEventsClass))]
[ComImport]
public interface FileManagerEvents : FileManagerEventsObject, FileManagerEventsSink_Event
{
}
