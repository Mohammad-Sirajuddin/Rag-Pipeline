// Decompiled with JetBrains decompiler
// Type: Inventor.MiniToolbarComboBoxSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("5A213EAD-8C62-4EE8-B99A-61A09F2F56E3")]
[ComImport]
public interface MiniToolbarComboBoxSink
{
  [DispId(50444161)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnPreMenuDisplay();

  [DispId(50444162)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnItemHoverEnd([MarshalAs(UnmanagedType.Interface), In] MiniToolbarListItem ListItem);

  [DispId(50444163)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnItemHoverStart([MarshalAs(UnmanagedType.Interface), In] MiniToolbarListItem ListItem);

  [DispId(50444164)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnItemRemove([MarshalAs(UnmanagedType.Interface), In] MiniToolbarListItem ListItem);

  [DispId(50444165)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnSelect([MarshalAs(UnmanagedType.Interface), In] MiniToolbarListItem ListItem);
}
