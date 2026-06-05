// Decompiled with JetBrains decompiler
// Type: Inventor.SearchBoxEventsClass
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComSourceInterfaces("Inventor.SearchBoxEventsSink\0\0")]
[ClassInterface(ClassInterfaceType.None)]
[DefaultMember("Type")]
[Guid("7C5B6E61-446E-4D01-A3F9-77A28AC9E6F1")]
[ComImport]
public class SearchBoxEventsClass : SearchBoxEventsObject, SearchBoxEvents, SearchBoxEventsSink_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern SearchBoxEventsClass();

  [DispId(0)]
  public virtual extern ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706434 /*0x7F000002*/)]
  public virtual extern SearchBox Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(2130706433 /*0x7F000001*/)]
  public virtual extern object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  public virtual extern event SearchBoxEventsSink_OnStartSearchEventHandler OnStartSearch;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnStartSearch([In] SearchBoxEventsSink_OnStartSearchEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnStartSearch([In] SearchBoxEventsSink_OnStartSearchEventHandler obj0);

  public virtual extern event SearchBoxEventsSink_OnEndSearchEventHandler OnEndSearch;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnEndSearch([In] SearchBoxEventsSink_OnEndSearchEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnEndSearch([In] SearchBoxEventsSink_OnEndSearchEventHandler obj0);

  public virtual extern event SearchBoxEventsSink_OnStopSearchEventHandler OnStopSearch;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnStopSearch([In] SearchBoxEventsSink_OnStopSearchEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnStopSearch([In] SearchBoxEventsSink_OnStopSearchEventHandler obj0);

  public virtual extern event SearchBoxEventsSink_OnClearSearchEventHandler OnClearSearch;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnClearSearch([In] SearchBoxEventsSink_OnClearSearchEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnClearSearch([In] SearchBoxEventsSink_OnClearSearchEventHandler obj0);
}
