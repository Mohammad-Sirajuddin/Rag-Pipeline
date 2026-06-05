// Decompiled with JetBrains decompiler
// Type: Inventor.AssemblyEventsClass
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ClassInterface(ClassInterfaceType.None)]
[ComSourceInterfaces("Inventor.AssemblyEventsSink\0\0")]
[DefaultMember("Type")]
[Guid("BABF5BC3-9878-11D4-8DE2-0010B541CAA8")]
[ComImport]
public class AssemblyEventsClass : AssemblyEventsObject, AssemblyEvents, AssemblyEventsSink_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern AssemblyEventsClass();

  [DispId(0)]
  public virtual extern ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706434 /*0x7F000002*/)]
  public virtual extern object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(2130706433 /*0x7F000001*/)]
  public virtual extern object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  public virtual extern event AssemblyEventsSink_OnAssemblyChangedEventHandler OnAssemblyChanged;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnAssemblyChanged(
    [In] AssemblyEventsSink_OnAssemblyChangedEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnAssemblyChanged(
    [In] AssemblyEventsSink_OnAssemblyChangedEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnAssemblySolve(
    [In] AssemblyEventsSink_OnAssemblySolveEventHandler obj0);

  public virtual extern event AssemblyEventsSink_OnAssemblySolveEventHandler OnAssemblySolve;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnAssemblySolve(
    [In] AssemblyEventsSink_OnAssemblySolveEventHandler obj0);

  public virtual extern event AssemblyEventsSink_OnAssemblyChangeEventHandler OnAssemblyChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnAssemblyChange(
    [In] AssemblyEventsSink_OnAssemblyChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnAssemblyChange(
    [In] AssemblyEventsSink_OnAssemblyChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnNewOccurrence(
    [In] AssemblyEventsSink_OnNewOccurrenceEventHandler obj0);

  public virtual extern event AssemblyEventsSink_OnNewOccurrenceEventHandler OnNewOccurrence;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnNewOccurrence(
    [In] AssemblyEventsSink_OnNewOccurrenceEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnOccurrenceChange(
    [In] AssemblyEventsSink_OnOccurrenceChangeEventHandler obj0);

  public virtual extern event AssemblyEventsSink_OnOccurrenceChangeEventHandler OnOccurrenceChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnOccurrenceChange(
    [In] AssemblyEventsSink_OnOccurrenceChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnNewConstraint(
    [In] AssemblyEventsSink_OnNewConstraintEventHandler obj0);

  public virtual extern event AssemblyEventsSink_OnNewConstraintEventHandler OnNewConstraint;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnNewConstraint(
    [In] AssemblyEventsSink_OnNewConstraintEventHandler obj0);

  public virtual extern event AssemblyEventsSink_OnNewRelationshipEventHandler OnNewRelationship;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnNewRelationship(
    [In] AssemblyEventsSink_OnNewRelationshipEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnNewRelationship(
    [In] AssemblyEventsSink_OnNewRelationshipEventHandler obj0);

  public virtual extern event AssemblyEventsSink_OnDeleteEventHandler OnDelete;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnDelete([In] AssemblyEventsSink_OnDeleteEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnDelete([In] AssemblyEventsSink_OnDeleteEventHandler obj0);

  public virtual extern event AssemblyEventsSink_OnLoadStateChangeEventHandler OnLoadStateChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnLoadStateChange(
    [In] AssemblyEventsSink_OnLoadStateChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnLoadStateChange(
    [In] AssemblyEventsSink_OnLoadStateChangeEventHandler obj0);
}
