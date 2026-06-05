// Decompiled with JetBrains decompiler
// Type: Inventor.PresentationEventsClass
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[DefaultMember("Type")]
[ComSourceInterfaces("Inventor.PresentationEventsSink\0\0")]
[Guid("85F26D84-30C8-44EB-9E34-A74CF096FE36")]
[ClassInterface(ClassInterfaceType.None)]
[ComImport]
public class PresentationEventsClass : 
  PresentationEventsObject,
  PresentationEvents,
  PresentationEventsSink_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern PresentationEventsClass();

  [DispId(0)]
  public virtual extern ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706434 /*0x7F000002*/)]
  public virtual extern object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(2130706433 /*0x7F000001*/)]
  public virtual extern object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  public virtual extern event PresentationEventsSink_OnNewPublicationMarkedViewEventHandler OnNewPublicationMarkedView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnNewPublicationMarkedView(
    [In] PresentationEventsSink_OnNewPublicationMarkedViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnNewPublicationMarkedView(
    [In] PresentationEventsSink_OnNewPublicationMarkedViewEventHandler obj0);

  public virtual extern event PresentationEventsSink_OnDeleteEventHandler OnDelete;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnDelete([In] PresentationEventsSink_OnDeleteEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnDelete([In] PresentationEventsSink_OnDeleteEventHandler obj0);

  public virtual extern event PresentationEventsSink_OnStoryboardChangeEventHandler OnStoryboardChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnStoryboardChange(
    [In] PresentationEventsSink_OnStoryboardChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnStoryboardChange(
    [In] PresentationEventsSink_OnStoryboardChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnPublicationDesignViewChange(
    [In] PresentationEventsSink_OnPublicationDesignViewChangeEventHandler obj0);

  public virtual extern event PresentationEventsSink_OnPublicationDesignViewChangeEventHandler OnPublicationDesignViewChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnPublicationDesignViewChange(
    [In] PresentationEventsSink_OnPublicationDesignViewChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnPublicationComponentChange(
    [In] PresentationEventsSink_OnPublicationComponentChangeEventHandler obj0);

  public virtual extern event PresentationEventsSink_OnPublicationComponentChangeEventHandler OnPublicationComponentChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnPublicationComponentChange(
    [In] PresentationEventsSink_OnPublicationComponentChangeEventHandler obj0);

  public virtual extern event PresentationEventsSink_OnNewPublicationEventHandler OnNewPublication;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnNewPublication(
    [In] PresentationEventsSink_OnNewPublicationEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnNewPublication(
    [In] PresentationEventsSink_OnNewPublicationEventHandler obj0);

  public virtual extern event PresentationEventsSink_OnPublicationModelingDataUpdateEventHandler OnPublicationModelingDataUpdate;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnPublicationModelingDataUpdate(
    [In] PresentationEventsSink_OnPublicationModelingDataUpdateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnPublicationModelingDataUpdate(
    [In] PresentationEventsSink_OnPublicationModelingDataUpdateEventHandler obj0);

  public virtual extern event PresentationEventsSink_OnPublicationNameChangeEventHandler OnPublicationNameChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnPublicationNameChange(
    [In] PresentationEventsSink_OnPublicationNameChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnPublicationNameChange(
    [In] PresentationEventsSink_OnPublicationNameChangeEventHandler obj0);
}
