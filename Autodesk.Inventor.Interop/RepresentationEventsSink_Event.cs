// Decompiled with JetBrains decompiler
// Type: Inventor.RepresentationEventsSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComEventInterface(typeof (RepresentationEventsSink), typeof (RepresentationEventsSink_EventProvider))]
[ComVisible(false)]
public interface RepresentationEventsSink_Event
{
  event RepresentationEventsSink_OnDeleteEventHandler OnDelete;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDelete([In] RepresentationEventsSink_OnDeleteEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDelete([In] RepresentationEventsSink_OnDeleteEventHandler obj0);

  event RepresentationEventsSink_OnNewDesignViewRepresentationEventHandler OnNewDesignViewRepresentation;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnNewDesignViewRepresentation(
    [In] RepresentationEventsSink_OnNewDesignViewRepresentationEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnNewDesignViewRepresentation(
    [In] RepresentationEventsSink_OnNewDesignViewRepresentationEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnActivateDesignViewRepresentation(
    [In] RepresentationEventsSink_OnActivateDesignViewRepresentationEventHandler obj0);

  event RepresentationEventsSink_OnActivateDesignViewRepresentationEventHandler OnActivateDesignViewRepresentation;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnActivateDesignViewRepresentation(
    [In] RepresentationEventsSink_OnActivateDesignViewRepresentationEventHandler obj0);

  event RepresentationEventsSink_OnNewDesignViewEventHandler OnNewDesignView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnNewDesignView(
    [In] RepresentationEventsSink_OnNewDesignViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnNewDesignView(
    [In] RepresentationEventsSink_OnNewDesignViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnActivateDesignView(
    [In] RepresentationEventsSink_OnActivateDesignViewEventHandler obj0);

  event RepresentationEventsSink_OnActivateDesignViewEventHandler OnActivateDesignView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnActivateDesignView(
    [In] RepresentationEventsSink_OnActivateDesignViewEventHandler obj0);

  event RepresentationEventsSink_OnNewPositionalRepresentationEventHandler OnNewPositionalRepresentation;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnNewPositionalRepresentation(
    [In] RepresentationEventsSink_OnNewPositionalRepresentationEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnNewPositionalRepresentation(
    [In] RepresentationEventsSink_OnNewPositionalRepresentationEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnActivatePositionalRepresentation(
    [In] RepresentationEventsSink_OnActivatePositionalRepresentationEventHandler obj0);

  event RepresentationEventsSink_OnActivatePositionalRepresentationEventHandler OnActivatePositionalRepresentation;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnActivatePositionalRepresentation(
    [In] RepresentationEventsSink_OnActivatePositionalRepresentationEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnNewLevelOfDetailRepresentation(
    [In] RepresentationEventsSink_OnNewLevelOfDetailRepresentationEventHandler obj0);

  event RepresentationEventsSink_OnNewLevelOfDetailRepresentationEventHandler OnNewLevelOfDetailRepresentation;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnNewLevelOfDetailRepresentation(
    [In] RepresentationEventsSink_OnNewLevelOfDetailRepresentationEventHandler obj0);

  event RepresentationEventsSink_OnActivateLevelOfDetailRepresentationEventHandler OnActivateLevelOfDetailRepresentation;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnActivateLevelOfDetailRepresentation(
    [In] RepresentationEventsSink_OnActivateLevelOfDetailRepresentationEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnActivateLevelOfDetailRepresentation(
    [In] RepresentationEventsSink_OnActivateLevelOfDetailRepresentationEventHandler obj0);

  event RepresentationEventsSink_OnNewSectionViewEventHandler OnNewSectionView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnNewSectionView(
    [In] RepresentationEventsSink_OnNewSectionViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnNewSectionView(
    [In] RepresentationEventsSink_OnNewSectionViewEventHandler obj0);
}
