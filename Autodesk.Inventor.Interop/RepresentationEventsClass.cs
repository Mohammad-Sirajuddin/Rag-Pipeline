// Decompiled with JetBrains decompiler
// Type: Inventor.RepresentationEventsClass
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
[ClassInterface(ClassInterfaceType.None)]
[ComSourceInterfaces("Inventor.RepresentationEventsSink\0\0")]
[Guid("955CB4BF-782F-4A58-8538-4E1028EA5D20")]
[ComImport]
public class RepresentationEventsClass : 
  RepresentationEventsObject,
  RepresentationEvents,
  RepresentationEventsSink_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern RepresentationEventsClass();

  [DispId(0)]
  public virtual extern ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706434 /*0x7F000002*/)]
  public virtual extern object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(2130706433 /*0x7F000001*/)]
  public virtual extern object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  public virtual extern event RepresentationEventsSink_OnDeleteEventHandler OnDelete;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnDelete([In] RepresentationEventsSink_OnDeleteEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnDelete([In] RepresentationEventsSink_OnDeleteEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnNewDesignViewRepresentation(
    [In] RepresentationEventsSink_OnNewDesignViewRepresentationEventHandler obj0);

  public virtual extern event RepresentationEventsSink_OnNewDesignViewRepresentationEventHandler OnNewDesignViewRepresentation;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnNewDesignViewRepresentation(
    [In] RepresentationEventsSink_OnNewDesignViewRepresentationEventHandler obj0);

  public virtual extern event RepresentationEventsSink_OnActivateDesignViewRepresentationEventHandler OnActivateDesignViewRepresentation;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnActivateDesignViewRepresentation(
    [In] RepresentationEventsSink_OnActivateDesignViewRepresentationEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnActivateDesignViewRepresentation(
    [In] RepresentationEventsSink_OnActivateDesignViewRepresentationEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnNewDesignView(
    [In] RepresentationEventsSink_OnNewDesignViewEventHandler obj0);

  public virtual extern event RepresentationEventsSink_OnNewDesignViewEventHandler OnNewDesignView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnNewDesignView(
    [In] RepresentationEventsSink_OnNewDesignViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnActivateDesignView(
    [In] RepresentationEventsSink_OnActivateDesignViewEventHandler obj0);

  public virtual extern event RepresentationEventsSink_OnActivateDesignViewEventHandler OnActivateDesignView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnActivateDesignView(
    [In] RepresentationEventsSink_OnActivateDesignViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnNewPositionalRepresentation(
    [In] RepresentationEventsSink_OnNewPositionalRepresentationEventHandler obj0);

  public virtual extern event RepresentationEventsSink_OnNewPositionalRepresentationEventHandler OnNewPositionalRepresentation;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnNewPositionalRepresentation(
    [In] RepresentationEventsSink_OnNewPositionalRepresentationEventHandler obj0);

  public virtual extern event RepresentationEventsSink_OnActivatePositionalRepresentationEventHandler OnActivatePositionalRepresentation;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnActivatePositionalRepresentation(
    [In] RepresentationEventsSink_OnActivatePositionalRepresentationEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnActivatePositionalRepresentation(
    [In] RepresentationEventsSink_OnActivatePositionalRepresentationEventHandler obj0);

  public virtual extern event RepresentationEventsSink_OnNewLevelOfDetailRepresentationEventHandler OnNewLevelOfDetailRepresentation;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnNewLevelOfDetailRepresentation(
    [In] RepresentationEventsSink_OnNewLevelOfDetailRepresentationEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnNewLevelOfDetailRepresentation(
    [In] RepresentationEventsSink_OnNewLevelOfDetailRepresentationEventHandler obj0);

  public virtual extern event RepresentationEventsSink_OnActivateLevelOfDetailRepresentationEventHandler OnActivateLevelOfDetailRepresentation;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnActivateLevelOfDetailRepresentation(
    [In] RepresentationEventsSink_OnActivateLevelOfDetailRepresentationEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnActivateLevelOfDetailRepresentation(
    [In] RepresentationEventsSink_OnActivateLevelOfDetailRepresentationEventHandler obj0);

  public virtual extern event RepresentationEventsSink_OnNewSectionViewEventHandler OnNewSectionView;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnNewSectionView(
    [In] RepresentationEventsSink_OnNewSectionViewEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnNewSectionView(
    [In] RepresentationEventsSink_OnNewSectionViewEventHandler obj0);
}
