// Decompiled with JetBrains decompiler
// Type: Inventor.MiniToolbarTextEditorSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComEventInterface(typeof (MiniToolbarTextEditorSink), typeof (MiniToolbarTextEditorSink_EventProvider))]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComVisible(false)]
public interface MiniToolbarTextEditorSink_Event
{
  event MiniToolbarTextEditorSink_OnChangeEventHandler OnChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnChange(
    [In] MiniToolbarTextEditorSink_OnChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnChange(
    [In] MiniToolbarTextEditorSink_OnChangeEventHandler obj0);

  event MiniToolbarTextEditorSink_OnEnterEventHandler OnEnter;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnEnter([In] MiniToolbarTextEditorSink_OnEnterEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnEnter([In] MiniToolbarTextEditorSink_OnEnterEventHandler obj0);

  event MiniToolbarTextEditorSink_OnExitEventHandler OnExit;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnExit([In] MiniToolbarTextEditorSink_OnExitEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnExit([In] MiniToolbarTextEditorSink_OnExitEventHandler obj0);
}
