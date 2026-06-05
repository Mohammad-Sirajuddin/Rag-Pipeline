// Decompiled with JetBrains decompiler
// Type: Inventor.ChangeProcessorSink_Event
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
[ComEventInterface(typeof (ChangeProcessorSink), typeof (ChangeProcessorSink_EventProvider))]
public interface ChangeProcessorSink_Event
{
  event ChangeProcessorSink_OnExecuteEventHandler OnExecute;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnExecute([In] ChangeProcessorSink_OnExecuteEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnExecute([In] ChangeProcessorSink_OnExecuteEventHandler obj0);

  event ChangeProcessorSink_OnReadFromScriptEventHandler OnReadFromScript;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnReadFromScript(
    [In] ChangeProcessorSink_OnReadFromScriptEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnReadFromScript(
    [In] ChangeProcessorSink_OnReadFromScriptEventHandler obj0);

  event ChangeProcessorSink_OnWriteToScriptEventHandler OnWriteToScript;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnWriteToScript(
    [In] ChangeProcessorSink_OnWriteToScriptEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnWriteToScript(
    [In] ChangeProcessorSink_OnWriteToScriptEventHandler obj0);

  event ChangeProcessorSink_OnTerminateEventHandler OnTerminate;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnTerminate([In] ChangeProcessorSink_OnTerminateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnTerminate([In] ChangeProcessorSink_OnTerminateEventHandler obj0);
}
