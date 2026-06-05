// Decompiled with JetBrains decompiler
// Type: Inventor.ModelingEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The ModelingEvents object provides notification of modeling events including new feature, feature delete, changed feature, client feature or new/changed parameters.</summary>
[Guid("A50B89A5-B9C9-449C-AD62-813F12D80A5D")]
[CoClass(typeof (ModelingEventsClass))]
[ComImport]
public interface ModelingEvents : ModelingEventsObject, ModelingEventsSink_Event
{
}
