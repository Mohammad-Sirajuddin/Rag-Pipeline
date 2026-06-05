// Decompiled with JetBrains decompiler
// Type: Inventor.SearchBoxEventsSink_Event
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
[ComEventInterface(typeof (SearchBoxEventsSink), typeof (SearchBoxEventsSink_EventProvider))]
public interface SearchBoxEventsSink_Event
{
  event SearchBoxEventsSink_OnStartSearchEventHandler OnStartSearch;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnStartSearch([In] SearchBoxEventsSink_OnStartSearchEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnStartSearch([In] SearchBoxEventsSink_OnStartSearchEventHandler obj0);

  event SearchBoxEventsSink_OnEndSearchEventHandler OnEndSearch;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnEndSearch([In] SearchBoxEventsSink_OnEndSearchEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnEndSearch([In] SearchBoxEventsSink_OnEndSearchEventHandler obj0);

  event SearchBoxEventsSink_OnStopSearchEventHandler OnStopSearch;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnStopSearch([In] SearchBoxEventsSink_OnStopSearchEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnStopSearch([In] SearchBoxEventsSink_OnStopSearchEventHandler obj0);

  event SearchBoxEventsSink_OnClearSearchEventHandler OnClearSearch;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnClearSearch([In] SearchBoxEventsSink_OnClearSearchEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnClearSearch([In] SearchBoxEventsSink_OnClearSearchEventHandler obj0);
}
