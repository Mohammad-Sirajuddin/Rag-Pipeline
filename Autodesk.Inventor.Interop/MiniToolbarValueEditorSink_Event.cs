// Decompiled with JetBrains decompiler
// Type: Inventor.MiniToolbarValueEditorSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComVisible(false)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComEventInterface(typeof (MiniToolbarValueEditorSink), typeof (MiniToolbarValueEditorSink_EventProvider))]
public interface MiniToolbarValueEditorSink_Event
{
  event MiniToolbarValueEditorSink_OnChangeEventHandler OnChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnChange(
    [In] MiniToolbarValueEditorSink_OnChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnChange(
    [In] MiniToolbarValueEditorSink_OnChangeEventHandler obj0);

  event MiniToolbarValueEditorSink_OnEnterEventHandler OnEnter;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnEnter(
    [In] MiniToolbarValueEditorSink_OnEnterEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnEnter(
    [In] MiniToolbarValueEditorSink_OnEnterEventHandler obj0);

  event MiniToolbarValueEditorSink_OnExitEventHandler OnExit;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnExit([In] MiniToolbarValueEditorSink_OnExitEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnExit([In] MiniToolbarValueEditorSink_OnExitEventHandler obj0);
}
