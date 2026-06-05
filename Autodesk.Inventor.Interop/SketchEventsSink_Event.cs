// Decompiled with JetBrains decompiler
// Type: Inventor.SketchEventsSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComEventInterface(typeof (SketchEventsSink), typeof (SketchEventsSink_EventProvider))]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComVisible(false)]
public interface SketchEventsSink_Event
{
  event SketchEventsSink_OnNewSketchEventHandler OnNewSketch;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnNewSketch([In] SketchEventsSink_OnNewSketchEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnNewSketch([In] SketchEventsSink_OnNewSketchEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnSketchChange([In] SketchEventsSink_OnSketchChangeEventHandler obj0);

  event SketchEventsSink_OnSketchChangeEventHandler OnSketchChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnSketchChange([In] SketchEventsSink_OnSketchChangeEventHandler obj0);

  event SketchEventsSink_OnNewSketch3DEventHandler OnNewSketch3D;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnNewSketch3D([In] SketchEventsSink_OnNewSketch3DEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnNewSketch3D([In] SketchEventsSink_OnNewSketch3DEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnSketch3DChange([In] SketchEventsSink_OnSketch3DChangeEventHandler obj0);

  event SketchEventsSink_OnSketch3DChangeEventHandler OnSketch3DChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnSketch3DChange([In] SketchEventsSink_OnSketch3DChangeEventHandler obj0);

  event SketchEventsSink_OnSketch3DSolveEventHandler OnSketch3DSolve;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnSketch3DSolve([In] SketchEventsSink_OnSketch3DSolveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnSketch3DSolve([In] SketchEventsSink_OnSketch3DSolveEventHandler obj0);

  event SketchEventsSink_OnDeleteEventHandler OnDelete;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDelete([In] SketchEventsSink_OnDeleteEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDelete([In] SketchEventsSink_OnDeleteEventHandler obj0);
}
