// Decompiled with JetBrains decompiler
// Type: Inventor.SketchEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The SketchEvents object provides notification of sketch events including new, changed, solved or deleted sketches.</summary>
[CoClass(typeof (SketchEventsClass))]
[Guid("0CB0F042-1627-49BF-B430-619A3AD6FADC")]
[ComImport]
public interface SketchEvents : SketchEventsObject, SketchEventsSink_Event
{
}
