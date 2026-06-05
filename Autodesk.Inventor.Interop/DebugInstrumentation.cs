// Decompiled with JetBrains decompiler
// Type: Inventor.DebugInstrumentation
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>DebugInstrumentation Object.</summary>
[Guid("F6F33557-6984-11D5-8DF3-0010B541CAA8")]
[CoClass(typeof (DebugInstrumentationClass))]
[ComImport]
public interface DebugInstrumentation : DebugInstrumentationObject, DebugInstrumentationSink_Event
{
}
