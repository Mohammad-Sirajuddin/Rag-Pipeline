// Decompiled with JetBrains decompiler
// Type: Inventor.AssemblyEventsSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComVisible(false)]
[ComEventInterface(typeof (AssemblyEventsSink), typeof (AssemblyEventsSink_EventProvider))]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public interface AssemblyEventsSink_Event
{
  event AssemblyEventsSink_OnAssemblyChangedEventHandler OnAssemblyChanged;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnAssemblyChanged(
    [In] AssemblyEventsSink_OnAssemblyChangedEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnAssemblyChanged(
    [In] AssemblyEventsSink_OnAssemblyChangedEventHandler obj0);

  event AssemblyEventsSink_OnAssemblySolveEventHandler OnAssemblySolve;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnAssemblySolve(
    [In] AssemblyEventsSink_OnAssemblySolveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnAssemblySolve(
    [In] AssemblyEventsSink_OnAssemblySolveEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnAssemblyChange(
    [In] AssemblyEventsSink_OnAssemblyChangeEventHandler obj0);

  event AssemblyEventsSink_OnAssemblyChangeEventHandler OnAssemblyChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnAssemblyChange(
    [In] AssemblyEventsSink_OnAssemblyChangeEventHandler obj0);

  event AssemblyEventsSink_OnNewOccurrenceEventHandler OnNewOccurrence;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnNewOccurrence(
    [In] AssemblyEventsSink_OnNewOccurrenceEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnNewOccurrence(
    [In] AssemblyEventsSink_OnNewOccurrenceEventHandler obj0);

  event AssemblyEventsSink_OnOccurrenceChangeEventHandler OnOccurrenceChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnOccurrenceChange(
    [In] AssemblyEventsSink_OnOccurrenceChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnOccurrenceChange(
    [In] AssemblyEventsSink_OnOccurrenceChangeEventHandler obj0);

  event AssemblyEventsSink_OnNewConstraintEventHandler OnNewConstraint;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnNewConstraint(
    [In] AssemblyEventsSink_OnNewConstraintEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnNewConstraint(
    [In] AssemblyEventsSink_OnNewConstraintEventHandler obj0);

  event AssemblyEventsSink_OnNewRelationshipEventHandler OnNewRelationship;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnNewRelationship(
    [In] AssemblyEventsSink_OnNewRelationshipEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnNewRelationship(
    [In] AssemblyEventsSink_OnNewRelationshipEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDelete([In] AssemblyEventsSink_OnDeleteEventHandler obj0);

  event AssemblyEventsSink_OnDeleteEventHandler OnDelete;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDelete([In] AssemblyEventsSink_OnDeleteEventHandler obj0);

  event AssemblyEventsSink_OnLoadStateChangeEventHandler OnLoadStateChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnLoadStateChange(
    [In] AssemblyEventsSink_OnLoadStateChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnLoadStateChange(
    [In] AssemblyEventsSink_OnLoadStateChangeEventHandler obj0);
}
