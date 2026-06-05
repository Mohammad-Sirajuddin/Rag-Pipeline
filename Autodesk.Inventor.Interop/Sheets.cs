// Decompiled with JetBrains decompiler
// Type: Inventor.Sheets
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

/// <summary>The Sheets collection object provides access to all the existing objects in a drawing document and provides methods to create additional sheets. See here for an overview on drawing views.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("206B59AF-22A6-11D4-B7A8-0060B0F159EF")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface Sheets : IEnumerable
{
  [DispId(0)]
  Sheet this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  [DispId(117442561 /*0x07000801*/)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Sheet _Add([MarshalAs(UnmanagedType.Interface), In] Sheet SheetToCopy);

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that creates a new Sheet.</summary>
  /// <param name="Size">
  ///     <summary>Optional input enum value that defines the size of sheet to create. If kCustomDrawingSheetSize is used the Width and Height arguments must be specified. If not specified, the default value kCDrawingSheetSize is used.</summary>
  /// </param>
  /// <param name="Orientation">
  ///     <summary>Optional input PageOrientationTypeEnum that defines if the sheet will be landscape or portrait orientation. If not specified or if specified as kDefaultPageOrientation, the sheet will be created with a landscape orientation.</summary>
  /// </param>
  /// <param name="SheetName">
  ///     <summary>Optional input String that defines the editable portion of the name that is displayed within the browser. If not specified, a default name is assigned to the sheet.</summary>
  /// </param>
  /// <param name="Width">
  ///     <summary>Optional input Double that defines the width of the sheet. This value is used when the Size argument is kCustomDrawingSheetSize, otherwise it is ignored. The size is defined in centimeters.</summary>
  /// </param>
  /// <param name="Height">
  ///     <summary>Optional input Double that defines the height of the sheet. This value is used when the Size argument is kCustomDrawingSheetSize, otherwise it is ignored. The size is defined in centimeters.</summary>
  /// </param>
  /// <returns />
  [DispId(117442562 /*0x07000802*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Sheet Add(
    [In] DrawingSheetSizeEnum Size = DrawingSheetSizeEnum.kCDrawingSheetSize,
    [In] PageOrientationTypeEnum Orientation = PageOrientationTypeEnum.kLandscapePageOrientation,
    [MarshalAs(UnmanagedType.BStr), In] string SheetName = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Width,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Height);

  /// <summary>Method that creates a new Sheet based on the input format. The newly created Sheet is returned.</summary>
  /// <param name="SheetFormat">
  ///     <summary>Input Sheet object that specifies the sheet to be used as the template for creating the sheet format.</summary>
  /// </param>
  /// <param name="Model">
  ///     <summary>Optional input that specifies the model to create drawings views of. This can either be the model Document object or a string that specifies the FullDocumentName of the model. This is a required input if the input SheetFormat defines at least one drawing view.</summary>
  /// </param>
  /// <param name="SheetName">
  ///     <summary>Optional input String that defines the editable portion of the name that is displayed within the browser. If not specified, a default name is assigned to the sheet.</summary>
  /// </param>
  /// <param name="AdditionalOptions">
  ///     <summary>Optional input NameValueMap object that specifies additional or advanced options for drawing view creation. See Remarks for supported values.</summary>
  /// </param>
  /// <param name="TitleBlockPromptStrings">
  ///     <summary>Optional input array of Strings that specifies the input strings to use as input for prompted text fields that my be present in the title block definition referenced by the sheet format.  The prompt strings and their order are obtained by querying the TextBox objects in the TitleBlockDefinition.  The order they’re returned by the TextBoxes collection is the same order the input strings need to be supplied in the TitleBlockPromptStrings array.</summary>
  /// </param>
  /// <param name="BorderPromptStrings">
  ///     <summary>Optional input array of Strings that specifies the input strings to use as input for prompted text fields that my be present in the border definition.  The prompt strings and their order are obtained by querying the TextBox objects in the BorderDefinition.  The order they’re returned by the TextBoxes collection is the same order the input strings need to be supplied in the BorderPromptStrings array.</summary>
  /// </param>
  /// <returns />
  [DispId(117442563 /*0x07000803*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Sheet AddUsingSheetFormat(
    [MarshalAs(UnmanagedType.Interface), In] SheetFormat SheetFormat,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Model,
    [MarshalAs(UnmanagedType.BStr), In] string SheetName = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object AdditionalOptions,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TitleBlockPromptStrings,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BorderPromptStrings);
}
