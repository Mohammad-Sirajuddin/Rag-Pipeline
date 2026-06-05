// Decompiled with JetBrains decompiler
// Type: Inventor.AssemblyEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The AssemblyEvents object provides notification of assembly events including change, delete and constraint.</summary>
[Guid("5F08DCB5-FE15-4511-9A2E-A3FB10968F2A")]
[CoClass(typeof (AssemblyEventsClass))]
[ComImport]
public interface AssemblyEvents : AssemblyEventsObject, AssemblyEventsSink_Event
{
}
