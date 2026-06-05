// Decompiled with JetBrains decompiler
// Type: Inventor.ModelStateEventsSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComVisible(false)]
[ComEventInterface(typeof (ModelStateEventsSink), typeof (ModelStateEventsSink_EventProvider))]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public interface ModelStateEventsSink_Event
{
  event ModelStateEventsSink_OnDeleteModelStateEventHandler OnDeleteModelState;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDeleteModelState(
    [In] ModelStateEventsSink_OnDeleteModelStateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDeleteModelState(
    [In] ModelStateEventsSink_OnDeleteModelStateEventHandler obj0);

  event ModelStateEventsSink_OnNewModelStateEventHandler OnNewModelState;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnNewModelState(
    [In] ModelStateEventsSink_OnNewModelStateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnNewModelState(
    [In] ModelStateEventsSink_OnNewModelStateEventHandler obj0);

  event ModelStateEventsSink_OnActivateModelStateEventHandler OnActivateModelState;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnActivateModelState(
    [In] ModelStateEventsSink_OnActivateModelStateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnActivateModelState(
    [In] ModelStateEventsSink_OnActivateModelStateEventHandler obj0);
}
