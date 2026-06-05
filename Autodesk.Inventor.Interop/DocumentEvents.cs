// Decompiled with JetBrains decompiler
// Type: Inventor.DocumentEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The DocumentEvents object provides notification of events that take place at the document level, such as activating, closing and saving particular documents.</summary>
[Guid("1F6B29F0-6C04-4D11-8ACE-9D41C2904FCD")]
[CoClass(typeof (DocumentEventsClass))]
[ComImport]
public interface DocumentEvents : DocumentEventsObject, DocumentEventsSink_Event
{
}
