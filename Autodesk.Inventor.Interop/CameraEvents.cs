// Decompiled with JetBrains decompiler
// Type: Inventor.CameraEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The CameraEvents object supports a set of properties and events used to work with a camera object.</summary>
[CoClass(typeof (CameraEventsClass))]
[Guid("F2BD70CA-061C-45C4-B057-88526074C390")]
[ComImport]
public interface CameraEvents : CameraEventsObject, CameraEventsSink_Event
{
}
