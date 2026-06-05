// Decompiled with JetBrains decompiler
// Type: Inventor.StyleEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The StyleEvents object provides notification of style events including new, activated, changed or deleted styles.</summary>
[Guid("221D9E13-D105-485A-B538-1E3FB7250A71")]
[CoClass(typeof (StyleEventsClass))]
[ComImport]
public interface StyleEvents : StyleEventsObject, StyleEventsSink_Event
{
}
