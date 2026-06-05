// Decompiled with JetBrains decompiler
// Type: Inventor.KeyboardEventsSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComEventInterface(typeof (KeyboardEventsSink), typeof (KeyboardEventsSink_EventProvider))]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComVisible(false)]
public interface KeyboardEventsSink_Event
{
  event KeyboardEventsSink_OnKeyDownEventHandler OnKeyDown;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnKeyDown([In] KeyboardEventsSink_OnKeyDownEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnKeyDown([In] KeyboardEventsSink_OnKeyDownEventHandler obj0);

  event KeyboardEventsSink_OnKeyUpEventHandler OnKeyUp;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnKeyUp([In] KeyboardEventsSink_OnKeyUpEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnKeyUp([In] KeyboardEventsSink_OnKeyUpEventHandler obj0);

  event KeyboardEventsSink_OnKeyPressEventHandler OnKeyPress;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnKeyPress([In] KeyboardEventsSink_OnKeyPressEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnKeyPress([In] KeyboardEventsSink_OnKeyPressEventHandler obj0);
}
