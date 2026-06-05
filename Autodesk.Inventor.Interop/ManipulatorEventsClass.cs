// Decompiled with JetBrains decompiler
// Type: Inventor.ManipulatorEventsClass
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComSourceInterfaces("Inventor.ManipulatorEventsSink\0\0")]
[DefaultMember("Type")]
[Guid("45DAC6D1-55CB-4ECC-A295-CFA18A1463F3")]
[ClassInterface(ClassInterfaceType.None)]
[ComImport]
public class ManipulatorEventsClass : 
  ManipulatorEventsObject,
  ManipulatorEvents,
  ManipulatorEventsSink_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern ManipulatorEventsClass();

  [DispId(2130706433 /*0x7F000001*/)]
  public virtual extern Application Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(2130706434 /*0x7F000002*/)]
  public virtual extern InteractionEvents Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(0)]
  public virtual extern ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(50454785)]
  public virtual extern bool Enabled { [DispId(50454785), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50454785), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50454786)]
  public virtual extern Matrix Transform { [DispId(50454786), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50454786), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  [DispId(50454787)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void ApplyDrag([In] ManipulatorElementEnum ManipulatorElement, [MarshalAs(UnmanagedType.Struct), In] object DragValue);

  [DispId(50454788)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void SetAppearance(
    [In] ManipulatorElementEnum VisibleElements,
    [In] ManipulatorElementEnum EnabledElements);

  [DispId(50454789)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  public virtual extern Point2d SuggestedMiniToolbarPosition(
    [In] int MiniToolbarHeight,
    [In] int MiniToolbarWidth);

  [DispId(50454790)]
  public virtual extern bool Visible { [DispId(50454790), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50454790), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50454791)]
  public virtual extern ManipulatorElementEnum SelectedElement { [DispId(50454791), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50454791), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50454792)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void ClearCurrentDragValue();

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnManipulatorElementSelectionChange(
    [In] ManipulatorEventsSink_OnManipulatorElementSelectionChangeEventHandler obj0);

  public virtual extern event ManipulatorEventsSink_OnManipulatorElementSelectionChangeEventHandler OnManipulatorElementSelectionChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnManipulatorElementSelectionChange(
    [In] ManipulatorEventsSink_OnManipulatorElementSelectionChangeEventHandler obj0);

  public virtual extern event ManipulatorEventsSink_OnStartDragEventHandler OnStartDrag;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnStartDrag([In] ManipulatorEventsSink_OnStartDragEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnStartDrag([In] ManipulatorEventsSink_OnStartDragEventHandler obj0);

  public virtual extern event ManipulatorEventsSink_OnEndDragEventHandler OnEndDrag;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnEndDrag([In] ManipulatorEventsSink_OnEndDragEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnEndDrag([In] ManipulatorEventsSink_OnEndDragEventHandler obj0);

  public virtual extern event ManipulatorEventsSink_OnDragEventHandler OnDrag;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnDrag([In] ManipulatorEventsSink_OnDragEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnDrag([In] ManipulatorEventsSink_OnDragEventHandler obj0);
}
