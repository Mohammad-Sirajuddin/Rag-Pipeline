// Decompiled with JetBrains decompiler
// Type: Inventor.DocumentEventsClass
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComSourceInterfaces("Inventor.DocumentEventsSink\0Inventor.IRxDocumentEvents\0\0")]
[Guid("70109AAC-63C1-11D2-B78B-0060B0EC020B")]
[ClassInterface(ClassInterfaceType.None)]
[DefaultMember("Type")]
[ComImport]
public class DocumentEventsClass : 
  DocumentEventsObject,
  DocumentEvents,
  DocumentEventsSink_Event,
  IRxDocumentEvents_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern DocumentEventsClass();

  [DispId(0)]
  public virtual extern ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706434 /*0x7F000002*/)]
  public virtual extern object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(2130706433 /*0x7F000001*/)]
  public virtual extern object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  public virtual extern event DocumentEventsSink_OnSaveEventHandler OnSave;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnSave([In] DocumentEventsSink_OnSaveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnSave([In] DocumentEventsSink_OnSaveEventHandler obj0);

  public virtual extern event DocumentEventsSink_OnCloseEventHandler OnClose;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnClose([In] DocumentEventsSink_OnCloseEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnClose([In] DocumentEventsSink_OnCloseEventHandler obj0);

  public virtual extern event DocumentEventsSink_OnActivateEventHandler OnActivate;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnActivate([In] DocumentEventsSink_OnActivateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnActivate([In] DocumentEventsSink_OnActivateEventHandler obj0);

  public virtual extern event DocumentEventsSink_OnDeactivateEventHandler OnDeactivate;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnDeactivate([In] DocumentEventsSink_OnDeactivateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnDeactivate([In] DocumentEventsSink_OnDeactivateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnChangeSelectSet(
    [In] DocumentEventsSink_OnChangeSelectSetEventHandler obj0);

  public virtual extern event DocumentEventsSink_OnChangeSelectSetEventHandler OnChangeSelectSet;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnChangeSelectSet(
    [In] DocumentEventsSink_OnChangeSelectSetEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnChange([In] DocumentEventsSink_OnChangeEventHandler obj0);

  public virtual extern event DocumentEventsSink_OnChangeEventHandler OnChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnChange([In] DocumentEventsSink_OnChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnDelete([In] DocumentEventsSink_OnDeleteEventHandler obj0);

  public virtual extern event DocumentEventsSink_OnDeleteEventHandler OnDelete;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnDelete([In] DocumentEventsSink_OnDeleteEventHandler obj0);

  public virtual extern event IRxDocumentEvents_OnSaveEventHandler IRxDocumentEvents_Event_OnSave;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxDocumentEvents_Event_add_OnSave(
    [In] IRxDocumentEvents_OnSaveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxDocumentEvents_Event_remove_OnSave(
    [In] IRxDocumentEvents_OnSaveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxDocumentEvents_Event_add_OnClose(
    [In] IRxDocumentEvents_OnCloseEventHandler obj0);

  public virtual extern event IRxDocumentEvents_OnCloseEventHandler IRxDocumentEvents_Event_OnClose;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxDocumentEvents_Event_remove_OnClose(
    [In] IRxDocumentEvents_OnCloseEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxDocumentEvents_Event_add_OnActivate(
    [In] IRxDocumentEvents_OnActivateEventHandler obj0);

  public virtual extern event IRxDocumentEvents_OnActivateEventHandler IRxDocumentEvents_Event_OnActivate;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxDocumentEvents_Event_remove_OnActivate(
    [In] IRxDocumentEvents_OnActivateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxDocumentEvents_Event_add_OnDeactivate(
    [In] IRxDocumentEvents_OnDeactivateEventHandler obj0);

  public virtual extern event IRxDocumentEvents_OnDeactivateEventHandler IRxDocumentEvents_Event_OnDeactivate;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void IRxDocumentEvents_Event_remove_OnDeactivate(
    [In] IRxDocumentEvents_OnDeactivateEventHandler obj0);

  public virtual extern event IRxDocumentEvents_OnNewViewEventHandler OnNewView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnNewView([In] IRxDocumentEvents_OnNewViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnNewView([In] IRxDocumentEvents_OnNewViewEventHandler obj0);

  public virtual extern event IRxDocumentEvents_OnCloseViewEventHandler OnCloseView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnCloseView([In] IRxDocumentEvents_OnCloseViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnCloseView([In] IRxDocumentEvents_OnCloseViewEventHandler obj0);

  public virtual extern event IRxDocumentEvents_OnActivateViewEventHandler OnActivateView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnActivateView([In] IRxDocumentEvents_OnActivateViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnActivateView([In] IRxDocumentEvents_OnActivateViewEventHandler obj0);

  public virtual extern event IRxDocumentEvents_OnDeactivateViewEventHandler OnDeactivateView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnDeactivateView(
    [In] IRxDocumentEvents_OnDeactivateViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnDeactivateView(
    [In] IRxDocumentEvents_OnDeactivateViewEventHandler obj0);
}
