// Decompiled with JetBrains decompiler
// Type: Inventor.CustomDataEventsClass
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
[ComSourceInterfaces("Inventor.CustomDataEventsSink\0\0")]
[Guid("D20F6BBC-3EE9-4511-9467-8BED325214EC")]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[DefaultMember("Type")]
[ComImport]
public class CustomDataEventsClass : 
  CustomDataEventsObject,
  CustomDataEvents,
  CustomDataEventsSink_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern CustomDataEventsClass();

  [DispId(0)]
  public virtual extern ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706434 /*0x7F000002*/)]
  public virtual extern object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(2130706433 /*0x7F000001*/)]
  public virtual extern object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  public virtual extern event CustomDataEventsSink_OnRequestCustomDataEventHandler OnRequestCustomData;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnRequestCustomData(
    [In] CustomDataEventsSink_OnRequestCustomDataEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnRequestCustomData(
    [In] CustomDataEventsSink_OnRequestCustomDataEventHandler obj0);

  public virtual extern event CustomDataEventsSink_OnExecuteCustomActionEventHandler OnExecuteCustomAction;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnExecuteCustomAction(
    [In] CustomDataEventsSink_OnExecuteCustomActionEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnExecuteCustomAction(
    [In] CustomDataEventsSink_OnExecuteCustomActionEventHandler obj0);
}
