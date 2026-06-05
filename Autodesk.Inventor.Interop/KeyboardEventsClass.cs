// Decompiled with JetBrains decompiler
// Type: Inventor.KeyboardEventsClass
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[Guid("1D36C391-7C11-45B6-A818-687BA77FD2AC")]
[TypeLibType(TypeLibTypeFlags.FCanCreate)]
[ComSourceInterfaces("Inventor.KeyboardEventsSink\0\0")]
[DefaultMember("Type")]
[ClassInterface(ClassInterfaceType.None)]
[ComImport]
public class KeyboardEventsClass : KeyboardEventsObject, KeyboardEvents, KeyboardEventsSink_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public extern KeyboardEventsClass();

  [DispId(0)]
  public virtual extern ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706434 /*0x7F000002*/)]
  public virtual extern InteractionEvents Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(2130706433 /*0x7F000001*/)]
  public virtual extern Application Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  public virtual extern event KeyboardEventsSink_OnKeyDownEventHandler OnKeyDown;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnKeyDown([In] KeyboardEventsSink_OnKeyDownEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnKeyDown([In] KeyboardEventsSink_OnKeyDownEventHandler obj0);

  public virtual extern event KeyboardEventsSink_OnKeyUpEventHandler OnKeyUp;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnKeyUp([In] KeyboardEventsSink_OnKeyUpEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnKeyUp([In] KeyboardEventsSink_OnKeyUpEventHandler obj0);

  public virtual extern event KeyboardEventsSink_OnKeyPressEventHandler OnKeyPress;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnKeyPress([In] KeyboardEventsSink_OnKeyPressEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnKeyPress([In] KeyboardEventsSink_OnKeyPressEventHandler obj0);
}
