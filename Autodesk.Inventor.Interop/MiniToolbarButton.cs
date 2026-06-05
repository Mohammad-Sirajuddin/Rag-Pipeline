// Decompiled with JetBrains decompiler
// Type: Inventor.MiniToolbarButton
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The MiniToolbarButton object represents a button control within a MiniToolbar.</summary>
[CoClass(typeof (MiniToolbarButtonClass))]
[Guid("F6A7B996-5EB9-4DC4-99D9-3919C36FB802")]
[ComImport]
public interface MiniToolbarButton : MiniToolbarButtonObject, MiniToolbarButtonSink_Event
{
}
