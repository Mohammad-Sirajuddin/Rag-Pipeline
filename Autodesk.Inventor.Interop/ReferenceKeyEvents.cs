// Decompiled with JetBrains decompiler
// Type: Inventor.ReferenceKeyEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Object that provides access to events associated with custom reference keys.</summary>
[CoClass(typeof (ReferenceKeyEventsClass))]
[Guid("B4A5B240-ED5B-4F0F-B5C7-A1D21FB85939")]
[ComImport]
public interface ReferenceKeyEvents : ReferenceKeyEventsObject, ReferenceKeyEventsSink_Event
{
}
