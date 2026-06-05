// Decompiled with JetBrains decompiler
// Type: Inventor.IRxApplicationEvents
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[Guid("70109AA8-63C1-11D2-B78B-0060B0EC020B")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
[ComImport]
public interface IRxApplicationEvents
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnNewDocument([MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnOpenDocument([MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnSaveDocument([MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject, [In] EventTimingEnum BeforeOrAfter);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnCloseDocument([MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject, [In] EventTimingEnum BeforeOrAfter);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnActivateDocument([MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnDeactivateDocument([MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnNewView([MarshalAs(UnmanagedType.Interface), In] View ViewObject);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnCloseView([MarshalAs(UnmanagedType.Interface), In] View ViewObject);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnActivateView([MarshalAs(UnmanagedType.Interface), In] View ViewObject);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnDeactivateView([MarshalAs(UnmanagedType.Interface), In] View ViewObject);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnQuit();
}
