// Decompiled with JetBrains decompiler
// Type: Inventor.ClientViews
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

/// <summary>The ClientViews collection object represents the collection of objects for a document/drawing sheet, along with the ability to add new views to the collection. See the article in the overviews section.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("3D218008-FA54-48CB-89BC-8EFBF3D0B6CC")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface ClientViews : IEnumerable
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Property that returns the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  ClientView this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that adds a new to the collection.</summary>
  /// <param name="HWND">
  ///     <summary>Input Long that defines the hWnd for the window to add.</summary>
  /// </param>
  /// <returns />
  [DispId(50368002)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ClientView Add([In] int HWND);

  /// <summary>Add a new within a rectangular region of a window, identified by its hWnd. This allows multiple views in a single hWnd.</summary>
  /// <param name="HWND">
  ///     <summary>Input Long that defines the hWnd for the window to add.</summary>
  /// </param>
  /// <param name="Left">
  ///     <summary>Input Long that specifies the position of the left edge of the view.</summary>
  /// </param>
  /// <param name="Top">
  ///     <summary>Input Long that specifies the position of the top edge of the view.</summary>
  /// </param>
  /// <param name="Width">
  ///     <summary>Input Long that specifies the width of the view.</summary>
  /// </param>
  /// <param name="Height">
  ///     <summary>Input Long that specifies the height of the view.</summary>
  /// </param>
  /// <returns />
  [DispId(50368003)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ClientView AddBySubset([In] int HWND, [In] int Left, [In] int Top, [In] int Width, [In] int Height);
}
