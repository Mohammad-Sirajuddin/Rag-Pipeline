// Decompiled with JetBrains decompiler
// Type: Inventor.EnvironmentBaseHandlerEventsSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComVisible(false)]
[ComEventInterface(typeof (EnvironmentBaseHandlerEventsSink), typeof (EnvironmentBaseHandlerEventsSink_EventProvider))]
public interface EnvironmentBaseHandlerEventsSink_Event
{
  event EnvironmentBaseHandlerEventsSink_OnActivateEventHandler OnActivate;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnActivate(
    [In] EnvironmentBaseHandlerEventsSink_OnActivateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnActivate(
    [In] EnvironmentBaseHandlerEventsSink_OnActivateEventHandler obj0);

  event EnvironmentBaseHandlerEventsSink_OnDeactivateEventHandler OnDeactivate;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDeactivate(
    [In] EnvironmentBaseHandlerEventsSink_OnDeactivateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDeactivate(
    [In] EnvironmentBaseHandlerEventsSink_OnDeactivateEventHandler obj0);
}
