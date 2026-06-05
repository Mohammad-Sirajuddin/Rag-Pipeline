// Decompiled with JetBrains decompiler
// Type: Inventor.TutorialsManager
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The TutorialsManager provides functions for tutorials.</summary>
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[DefaultMember("Type")]
[Guid("0169EC1F-0694-4353-B28D-3D74B59402D0")]
[ComImport]
public interface TutorialsManager
{
  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  Inventor.Application Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50454529)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ShowTutorialCommandIndicator([MarshalAs(UnmanagedType.BStr), In] string CommandID);

  [DispId(50454538)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ShowTutorialCommandIndicatorWithStyles(
    [MarshalAs(UnmanagedType.BStr), In] string CommandID,
    [In] ColorStyleEnum Color,
    [In] ShapeStyleEnum Shape);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50454530)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ClearTutorialCommandIndicator();

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50454531)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ShowTutorialHotspot([MarshalAs(UnmanagedType.BStr), In] string AttibuteNAME);

  [DispId(50454532)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ClearTutorialHotspot();

  [DispId(50454533)]
  bool DisplayBuiltInTutorials { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50454533), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(50454533), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50454534)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PlayVideo([MarshalAs(UnmanagedType.BStr), In] string VideoPath);

  [DispId(50454535)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void FlushDocument([MarshalAs(UnmanagedType.BStr), In] string FilePath, [MarshalAs(UnmanagedType.Interface), In, Out] ref _Document SceneDoc);

  [DispId(50454536)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ShowTutorialBrowserIndicator([MarshalAs(UnmanagedType.BStr), In] string BrowserNodeFullPath);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50454539)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ShowTutorialBrowserIndicatorWithStyles(
    [MarshalAs(UnmanagedType.BStr), In] string BrowserNodeFullPath,
    [In] ColorStyleEnum Color,
    [In] ShapeStyleEnum Shape);

  [DispId(50454537)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ClearTutorialBrowserIndicator();

  [DispId(50454540)]
  bool InTutorialRecordStatus { [DispId(50454540), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50454540), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(50454541)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetDocumentTabTutorialColor([MarshalAs(UnmanagedType.Interface), In] _Document DocumentObject);
}
