// Decompiled with JetBrains decompiler
// Type: Inventor.MouseEventsSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("C18BB14E-4FEF-478B-BF34-4690DE9BFC6C")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface MouseEventsSink
{
  [DispId(50353793)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnMouseUp(
    [In] MouseButtonEnum Button,
    [In] ShiftStateEnum ShiftKeys,
    [MarshalAs(UnmanagedType.Interface), In] Point ModelPosition,
    [MarshalAs(UnmanagedType.Interface), In] Point2d ViewPosition,
    [MarshalAs(UnmanagedType.Interface), In] View View);

  [DispId(50353794)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnMouseDown(
    [In] MouseButtonEnum Button,
    [In] ShiftStateEnum ShiftKeys,
    [MarshalAs(UnmanagedType.Interface), In] Point ModelPosition,
    [MarshalAs(UnmanagedType.Interface), In] Point2d ViewPosition,
    [MarshalAs(UnmanagedType.Interface), In] View View);

  [DispId(50353795)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnMouseClick(
    [In] MouseButtonEnum Button,
    [In] ShiftStateEnum ShiftKeys,
    [MarshalAs(UnmanagedType.Interface), In] Point ModelPosition,
    [MarshalAs(UnmanagedType.Interface), In] Point2d ViewPosition,
    [MarshalAs(UnmanagedType.Interface), In] View View);

  [DispId(50353796)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnMouseDoubleClick(
    [In] MouseButtonEnum Button,
    [In] ShiftStateEnum ShiftKeys,
    [MarshalAs(UnmanagedType.Interface), In] Point ModelPosition,
    [MarshalAs(UnmanagedType.Interface), In] Point2d ViewPosition,
    [MarshalAs(UnmanagedType.Interface), In] View View);

  [DispId(50353797)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnMouseMove(
    [In] MouseButtonEnum Button,
    [In] ShiftStateEnum ShiftKeys,
    [MarshalAs(UnmanagedType.Interface), In] Point ModelPosition,
    [MarshalAs(UnmanagedType.Interface), In] Point2d ViewPosition,
    [MarshalAs(UnmanagedType.Interface), In] View View);

  [DispId(50353798)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnMouseLeave([In] MouseButtonEnum Button, [In] ShiftStateEnum ShiftKeys, [MarshalAs(UnmanagedType.Interface), In] View View);
}
