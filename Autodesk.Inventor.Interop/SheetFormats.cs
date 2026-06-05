// Decompiled with JetBrains decompiler
// Type: Inventor.SheetFormats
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

/// <summary>The SheetFormats collection object provides access to all the existing SheetFormat objects in a drawing document and provides methods to create additional sheet formats.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("6AC3D773-1202-450D-9CD2-3557B1395C64")]
[ComImport]
public interface SheetFormats : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  SheetFormat this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new SheetFormat. The newly created SheetFormat is returned.</summary>
  /// <param name="Sheet">
  ///     <summary>Input Sheet object that specifies the sheet to be used as the template for creating the sheet format.</summary>
  /// </param>
  /// <param name="Name">
  ///     <summary>Input String that defines the name of the sheet format. The name must be unique with respect to all other SheetFormats in the document or an error will occur.</summary>
  /// </param>
  /// <returns />
  [DispId(117482241)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SheetFormat Add([MarshalAs(UnmanagedType.Interface), In] Sheet Sheet, [MarshalAs(UnmanagedType.BStr), In] string Name);

  /// <summary>Creates a new SheetFormat object.</summary>
  /// <param name="Sheet">
  ///     <summary>Input Sheet object that specifies the sheet to be used as the template for creating the sheet format.</summary>
  /// </param>
  /// <param name="Name">
  ///     <summary>Input String that defines the name of the sheet format.  The name must be unique with respect to all other SheetFormats in the document or an error will occur.</summary>
  /// </param>
  /// <param name="Options">
  ///                 <summary>Optional input NameValueMap that specifies more options for creating the sheet format. Valid values are:
  /// Name = “FitViewsToSheet”, Value = Boolean value that specifies whether to fit drawing views to sheet or not. If set this to True then the drawing views that are created on this sheet format will be auto-scaled according to the model and the sheet. If set this to False then the drawing views that are created on this sheet format will honor the scale that was saved in the drawing views in the sheet format. If not specified this default to False.</summary>
  ///             </param>
  /// <returns />
  [DispId(117482242)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SheetFormat AddWithOptions([MarshalAs(UnmanagedType.Interface), In] Sheet Sheet, [MarshalAs(UnmanagedType.BStr), In] string Name, [MarshalAs(UnmanagedType.Struct), In, Optional] object Options);
}
