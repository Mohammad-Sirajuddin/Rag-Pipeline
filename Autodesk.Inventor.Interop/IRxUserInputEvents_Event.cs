// Decompiled with JetBrains decompiler
// Type: Inventor.IRxUserInputEvents_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComEventInterface(typeof (IRxUserInputEvents), typeof (IRxUserInputEvents_EventProvider))]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComVisible(false)]
public interface IRxUserInputEvents_Event
{
  event IRxUserInputEvents_OnStartCommandEventHandler OnStartCommand;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnStartCommand([In] IRxUserInputEvents_OnStartCommandEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnStartCommand([In] IRxUserInputEvents_OnStartCommandEventHandler obj0);

  event IRxUserInputEvents_OnStopCommandEventHandler OnStopCommand;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnStopCommand([In] IRxUserInputEvents_OnStopCommandEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnStopCommand([In] IRxUserInputEvents_OnStopCommandEventHandler obj0);
}
