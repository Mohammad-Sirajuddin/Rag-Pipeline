// Decompiled with JetBrains decompiler
// Type: Inventor.DockableWindows
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.CustomMarshalers;

#nullable disable
namespace Inventor;

/// <summary>The DockableWindows collection object provides access to all existing dockable windows and provides methods to create additional ones.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("FE97EF73-E784-47FB-AA0B-D1891A8F1DF4")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface DockableWindows : IEnumerable
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  DockableWindow this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Property that returns the DockableWindowsEvents object that hosts events related to dockable windows.</summary>
  [DispId(50433026)]
  DockableWindowsEvents Events { [DispId(50433026), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that creates a new DockableWindow.&amp;nbsp;The newly created DockableWindow is returned.&amp;nbsp;The window is created invisible and is undocked.&amp;nbsp;The window remains invisible until explicitly made visible by the creator of the window.</summary>
  /// <param name="ClientId">
  ///     <summary />
  /// </param>
  /// <param name="InternalName">
  ///     <summary />
  /// </param>
  /// <param name="Caption">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50433025)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DockableWindow Add([MarshalAs(UnmanagedType.BStr), In] string ClientId, [MarshalAs(UnmanagedType.BStr), In] string InternalName, [MarshalAs(UnmanagedType.BStr), In] string Caption);

  [DispId(50433027)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  WebBrowserDockableWindow AddWithWebBrowser([MarshalAs(UnmanagedType.BStr), In] string ClientId, [MarshalAs(UnmanagedType.BStr), In] string InternalName, [MarshalAs(UnmanagedType.BStr), In] string Title);
}
