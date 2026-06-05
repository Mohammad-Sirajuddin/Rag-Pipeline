// Decompiled with JetBrains decompiler
// Type: Inventor.RepresentationEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The RepresentationEvents object provides notification of representation events including creation, activation or deletion of design views or positional representations.</summary>
[Guid("FB4D47B9-777E-49C5-99CB-9CE5C345D66E")]
[CoClass(typeof (RepresentationEventsClass))]
[ComImport]
public interface RepresentationEvents : RepresentationEventsObject, RepresentationEventsSink_Event
{
}
