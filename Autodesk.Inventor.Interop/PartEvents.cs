// Decompiled with JetBrains decompiler
// Type: Inventor.PartEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The PartEvents object provides notification of part events including changes to surface bodies.</summary>
[Guid("CE45B869-6097-4A49-81B4-0FB7A350079C")]
[CoClass(typeof (PartEventsClass))]
[ComImport]
public interface PartEvents : PartEventsObject, PartEventsSink_Event
{
}
