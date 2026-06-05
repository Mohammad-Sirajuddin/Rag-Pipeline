// Decompiled with JetBrains decompiler
// Type: Inventor.MiniToolbarDropdownSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("8AAC5924-81F8-4760-9BA0-3BD408FA7BA5")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface MiniToolbarDropdownSink
{
  [DispId(50444417)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnPreMenuDisplay();

  [DispId(50444418)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnSelect([MarshalAs(UnmanagedType.Interface), In] MiniToolbarListItem ListItem);

  [DispId(50444419)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnItemRemove([MarshalAs(UnmanagedType.Interface), In] MiniToolbarListItem ListItem);

  [DispId(50444420)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnItemHoverEnd([MarshalAs(UnmanagedType.Interface), In] MiniToolbarListItem ListItem);

  [DispId(50444421)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnItemHoverStart([MarshalAs(UnmanagedType.Interface), In] MiniToolbarListItem ListItem);
}
