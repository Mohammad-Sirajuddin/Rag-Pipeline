// Decompiled with JetBrains decompiler
// Type: Inventor.HelpEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Object that provides access to help related events.</summary>
[Guid("2A922EEA-AE03-4C69-9986-D79D5A5A24DA")]
[CoClass(typeof (HelpEventsClass))]
[ComImport]
public interface HelpEvents : HelpEventsObject, HelpEventsSink_Event
{
}
