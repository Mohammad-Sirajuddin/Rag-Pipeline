// Decompiled with JetBrains decompiler
// Type: Inventor.GeneralNotes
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

/// <summary>GeneralNotes collection object provides access to all of the general notes on the sheet.</summary>
[Guid("395CFC80-16C4-4289-A9F3-06E09E329D95")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface GeneralNotes : IEnumerable
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  GeneralNote this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a general note whose size is defined by the input points that define opposing diagonals of the note.</summary>
  /// <param name="CornerOne">
  ///     <summary>Input Point2d that specifies the first corner of the rectangle.</summary>
  /// </param>
  /// <param name="CornerTwo">
  ///     <summary>Input Point2d that specifies the second corner of the rectangle.</summary>
  /// </param>
  /// <param name="FormattedText">
  ///                 <summary>Input String that specifies the text of the general note. This string can contain tags that define internal formatting changes, which override the text style associated with the general note. The formatting is specified using XML tags within the string. By default, all text in the string will be displayed using the text style assigned to the note. You can use the XML tags to override the default style and apply style overrides for all or portions of the text.
  /// The formatting overrides are defined using tags. There is an opening tag and closing tag for each formatting override you define. The text between the opening and closing tags is affected by the override. See the list of XML text formatting tags under Reference Topics in the Overviews section.</summary>
  ///             </param>
  /// <param name="TextStyle">
  ///     <summary>Optional input Variant that specifies which text style to use for the general note. The text style can be specified by providing the name of an existing style or by supplying a TextStyle object.</summary>
  /// </param>
  /// <returns />
  [DispId(117472257)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  GeneralNote AddByRectangle(
    [MarshalAs(UnmanagedType.Interface), In] Point2d CornerOne,
    [MarshalAs(UnmanagedType.Interface), In] Point2d CornerTwo,
    [MarshalAs(UnmanagedType.BStr), In] string FormattedText,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TextStyle);

  /// <summary>Method that creates a fitted general note positioned at the specified point on the sheet.</summary>
  /// <param name="PlacementPoint">
  ///     <summary>Input Point2d that specifies the position of the general note on the sheet. The position of this point in relation to the resulting text string is dependent on the vertical and horizontal justification of the note. For example if the vertical justification is the top and horizontal is the left, then the position point defines the upper-left corner of the note. If the vertical justification is the center and the horizontal justification is the center, the position point defines the center of the \note.</summary>
  /// </param>
  /// <param name="FormattedText">
  ///                 <summary>Input String that specifies the text of the general note. This string can contain tags that define internal formatting changes, which override the text style associated with the general note. The formatting is specified using XML tags within the string. By default, all text in the string will be displayed using the text style assigned to the note. You can use the XML tags to override the default style and apply style overrides for all or portions of the text.
  /// The formatting overrides are defined using tags. There is an opening tag and closing tag for each formatting override you define. The text between the opening and closing tags is affected by the override. See the list of XML text formatting tags under Reference Topics in the Overviews section.</summary>
  ///             </param>
  /// <param name="TextStyle">
  ///     <summary>Optional input Variant that specifies which text style to use for the general note. The text style can be specified by providing the name of an existing style or by supplying a TextStyle object.</summary>
  /// </param>
  /// <returns />
  [DispId(117472258)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  GeneralNote AddFitted([MarshalAs(UnmanagedType.Interface), In] Point2d PlacementPoint, [MarshalAs(UnmanagedType.BStr), In] string FormattedText, [MarshalAs(UnmanagedType.Struct), In, Optional] object TextStyle);
}
