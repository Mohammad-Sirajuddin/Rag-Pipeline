// Decompiled with JetBrains decompiler
// Type: Inventor.PresentationEventsSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComEventInterface(typeof (PresentationEventsSink), typeof (PresentationEventsSink_EventProvider))]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComVisible(false)]
public interface PresentationEventsSink_Event
{
  event PresentationEventsSink_OnNewPublicationMarkedViewEventHandler OnNewPublicationMarkedView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnNewPublicationMarkedView(
    [In] PresentationEventsSink_OnNewPublicationMarkedViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnNewPublicationMarkedView(
    [In] PresentationEventsSink_OnNewPublicationMarkedViewEventHandler obj0);

  event PresentationEventsSink_OnDeleteEventHandler OnDelete;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDelete([In] PresentationEventsSink_OnDeleteEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDelete([In] PresentationEventsSink_OnDeleteEventHandler obj0);

  event PresentationEventsSink_OnStoryboardChangeEventHandler OnStoryboardChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnStoryboardChange(
    [In] PresentationEventsSink_OnStoryboardChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnStoryboardChange(
    [In] PresentationEventsSink_OnStoryboardChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnPublicationDesignViewChange(
    [In] PresentationEventsSink_OnPublicationDesignViewChangeEventHandler obj0);

  event PresentationEventsSink_OnPublicationDesignViewChangeEventHandler OnPublicationDesignViewChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnPublicationDesignViewChange(
    [In] PresentationEventsSink_OnPublicationDesignViewChangeEventHandler obj0);

  event PresentationEventsSink_OnPublicationComponentChangeEventHandler OnPublicationComponentChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnPublicationComponentChange(
    [In] PresentationEventsSink_OnPublicationComponentChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnPublicationComponentChange(
    [In] PresentationEventsSink_OnPublicationComponentChangeEventHandler obj0);

  event PresentationEventsSink_OnNewPublicationEventHandler OnNewPublication;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnNewPublication(
    [In] PresentationEventsSink_OnNewPublicationEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnNewPublication(
    [In] PresentationEventsSink_OnNewPublicationEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnPublicationModelingDataUpdate(
    [In] PresentationEventsSink_OnPublicationModelingDataUpdateEventHandler obj0);

  event PresentationEventsSink_OnPublicationModelingDataUpdateEventHandler OnPublicationModelingDataUpdate;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnPublicationModelingDataUpdate(
    [In] PresentationEventsSink_OnPublicationModelingDataUpdateEventHandler obj0);

  event PresentationEventsSink_OnPublicationNameChangeEventHandler OnPublicationNameChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnPublicationNameChange(
    [In] PresentationEventsSink_OnPublicationNameChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnPublicationNameChange(
    [In] PresentationEventsSink_OnPublicationNameChangeEventHandler obj0);
}
