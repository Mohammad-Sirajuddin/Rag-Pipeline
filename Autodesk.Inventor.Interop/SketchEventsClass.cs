// Decompiled with JetBrains decompiler
// Type: Inventor.SketchEventsClass
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[Guid("579B848D-41FD-4A4E-87F8-58A213360623")]
[ClassInterface(ClassInterfaceType.None)]
[DefaultMember("Type")]
[ComSourceInterfaces("Inventor.SketchEventsSink\0\0")]
[ComImport]
public class SketchEventsClass : SketchEventsObject, SketchEvents, SketchEventsSink_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern SketchEventsClass();

  [DispId(0)]
  public virtual extern ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706434 /*0x7F000002*/)]
  public virtual extern object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(2130706433 /*0x7F000001*/)]
  public virtual extern object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnNewSketch([In] SketchEventsSink_OnNewSketchEventHandler obj0);

  public virtual extern event SketchEventsSink_OnNewSketchEventHandler OnNewSketch;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnNewSketch([In] SketchEventsSink_OnNewSketchEventHandler obj0);

  public virtual extern event SketchEventsSink_OnSketchChangeEventHandler OnSketchChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnSketchChange([In] SketchEventsSink_OnSketchChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnSketchChange([In] SketchEventsSink_OnSketchChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnNewSketch3D([In] SketchEventsSink_OnNewSketch3DEventHandler obj0);

  public virtual extern event SketchEventsSink_OnNewSketch3DEventHandler OnNewSketch3D;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnNewSketch3D([In] SketchEventsSink_OnNewSketch3DEventHandler obj0);

  public virtual extern event SketchEventsSink_OnSketch3DChangeEventHandler OnSketch3DChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnSketch3DChange([In] SketchEventsSink_OnSketch3DChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnSketch3DChange(
    [In] SketchEventsSink_OnSketch3DChangeEventHandler obj0);

  public virtual extern event SketchEventsSink_OnSketch3DSolveEventHandler OnSketch3DSolve;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnSketch3DSolve([In] SketchEventsSink_OnSketch3DSolveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnSketch3DSolve(
    [In] SketchEventsSink_OnSketch3DSolveEventHandler obj0);

  public virtual extern event SketchEventsSink_OnDeleteEventHandler OnDelete;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnDelete([In] SketchEventsSink_OnDeleteEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnDelete([In] SketchEventsSink_OnDeleteEventHandler obj0);
}
