// Decompiled with JetBrains decompiler
// Type: Inventor._DocPerformanceMonitorSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("C2083475-A259-414A-BED9-FC43291F4455")]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface _DocPerformanceMonitorSink
{
  [DispId(50377457)]
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnSegmentLoad([MarshalAs(UnmanagedType.BStr), In] string SegmentName);

  [DispId(50377458)]
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnDatabaseClose();

  [DispId(50377459)]
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnIStorageOpen([In] int OpenedWithFlags);

  [DispId(50377460)]
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnIStorageClose();

  [DispId(50377461)]
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnViewUpdate([MarshalAs(UnmanagedType.IDispatch), In] object ViewObject, [In] int BeforeOrAfter, [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context);

  [DispId(50377462)]
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnIdle([MarshalAs(UnmanagedType.Interface), In] NameValueMap Context);
}
