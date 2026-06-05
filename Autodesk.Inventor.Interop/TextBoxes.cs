// Decompiled with JetBrains decompiler
// Type: Inventor.TextBoxes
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

/// <summary>The TextBoxes collection object provides access to all the existing objects in a drawing document and supports methods to create new TextBox objects.</summary>
[Guid("A907AE97-A78F-11D5-8DF8-0010B541CAA8")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface TextBoxes : IEnumerable
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  TextBox this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a text box whose size is defined by the \input points that define opposing diagonals of the text box.</summary>
  /// <param name="CornerOne">
  ///     <summary>Input Point2d that specifies the first corner of the rectangle.</summary>
  /// </param>
  /// <param name="CornerTwo">
  ///     <summary>Input Point2d that specifies the diagonal corner of the rectangle.</summary>
  /// </param>
  /// <param name="FormattedText">
  ///     <summary>Input String that specifies the text of the text box. This string can contain tags that define internal formatting changes, which override the text style of the text box. See the list of XML text formatting tags under Reference Topics in the Overviews section.</summary>
  /// </param>
  /// <param name="TextStyle">
  ///     <summary>Optional input Variant that specifies which text style to use for the text box. The text style can be specified by providing the name of an existing style or by supplying a TextStyle object.</summary>
  /// </param>
  /// <returns />
  [DispId(117445634)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  TextBox AddByRectangle(
    [MarshalAs(UnmanagedType.Interface), In] Point2d CornerOne,
    [MarshalAs(UnmanagedType.Interface), In] Point2d CornerTwo,
    [MarshalAs(UnmanagedType.BStr), In] string FormattedText,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TextStyle);

  /// <summary>Method that creates a text box positioned at the specified point. The size of the resulting text box is just large enough to contain the input text.</summary>
  /// <param name="Position">
  ///     <summary>Input that specifies the position of the text box. The position of this point in relation to the resulting text string is dependent on the vertical and horizontal justification of the text. For example if the vertical justification is the top and horizontal is the left, then the position point defines the upper\-left corner of the text box. If the vertical justification is the center and the horizontal justification is the center, the position point defines the center of the text box.</summary>
  /// </param>
  /// <param name="FormattedText">
  ///     <summary>Input String that specifies the text of the text box. This string can contain tags that define internal formatting changes, which override the text style associated with the text box. See the list of XML text formatting tags under Reference Topics in the Overviews section.</summary>
  /// </param>
  /// <param name="TextStyle">
  ///     <summary>Optional input Variant that specifies which text style to use for the text box. The text style can be specified by providing the name of an existing style or by supplying a TextStyle object.</summary>
  /// </param>
  /// <returns />
  [DispId(117445633)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  TextBox AddFitted([MarshalAs(UnmanagedType.Interface), In] Point2d Position, [MarshalAs(UnmanagedType.BStr), In] string FormattedText, [MarshalAs(UnmanagedType.Struct), In, Optional] object TextStyle);
}
