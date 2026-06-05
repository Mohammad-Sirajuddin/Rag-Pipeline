// Decompiled with JetBrains decompiler
// Type: Inventor.Sheet
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The Sheet object represents a sheet in a drawing document. See here for an overview on drawing views.</summary>
[Guid("206B59AE-22A6-11D4-B7A8-0060B0F159EF")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[DefaultMember("Type")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface Sheet
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property returning the parent document. When used within Autodesk Inventor the DrawingDocument object will be returned. When used within Apprentice the ApprenticeServerDrawingDocument object will be returned.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets or sets the user-friendly name of the Sheet.</summary>
  [DispId(117441290 /*0x0700030A*/)]
  string Name { [DispId(117441290 /*0x0700030A*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(117441290 /*0x0700030A*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(117441282 /*0x07000302*/)]
  string InternalName { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(117441282 /*0x07000302*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets or sets the revision number of the sheet.</summary>
  [DispId(117441332)]
  string Revision { [DispId(117441332), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(117441332), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that returns the collection object. This provides access to the existing drawing views on the sheet.</summary>
  [DispId(117441283 /*0x07000303*/)]
  DrawingViews DrawingViews { [DispId(117441283 /*0x07000303*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns a DataIO object. The DataIO object can be used to write out the sheet data in various formats. The Sheet currently only supports</summary>
  [DispId(117441284 /*0x07000304*/)]
  DataIO DataIO { [DispId(117441284 /*0x07000304*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets or sets the size of the Sheet as value in an enumeration of standard sheet sizes.</summary>
  [DispId(117441285 /*0x07000305*/)]
  DrawingSheetSizeEnum Size { [DispId(117441285 /*0x07000305*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441285 /*0x07000305*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets or sets the orientation of the sheet as it is viewed or printed.</summary>
  [DispId(117441286 /*0x07000306*/)]
  PageOrientationTypeEnum Orientation { [DispId(117441286 /*0x07000306*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441286 /*0x07000306*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets or sets the height of the sheet.</summary>
  [DispId(117441288 /*0x07000308*/)]
  double Height { [DispId(117441288 /*0x07000308*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441288 /*0x07000308*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets or sets the width of the sheet.</summary>
  [DispId(117441287 /*0x07000307*/)]
  double Width { [DispId(117441287 /*0x07000307*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441287 /*0x07000307*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the current status of the sheet and its contents. If the value is equal to kUpToDateDrawingSheet then the drawing sheet is up to date. Any other value means some portion of the sheet is out of date. The returned value can contain status information about several things about the sheet. You can use bitwise operators to determine the status for a particular item. For example the following can be used to see if the precise display for views on sheet are up to date. If (oSheet.Status And kProcessingPreciseDisplayDrawingSheet) = kProcessingPreciseDisplayDrawingSheet Then MsgBox "Processing precise display." End If This is useful when an operation requires the sheet to be up to date. For example, when plotting the sheet.</summary>
  [DispId(117441291 /*0x0700030B*/)]
  DrawingSheetStatusBits Status { [DispId(117441291 /*0x0700030B*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the DrawingSketches collection object for the sheet. This object provides access to all of the sketches that have been created on the sheet and provides functionality to create new sketches.</summary>
  [DispId(117441292 /*0x0700030C*/)]
  DrawingSketches Sketches { [DispId(117441292 /*0x0700030C*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the PartsLists collection object associated with this sheet. This provides access to the existing parts lists on the sheet.</summary>
  [DispId(117441293 /*0x0700030D*/)]
  PartsLists PartsLists { [DispId(117441293 /*0x0700030D*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the collection of on this sheet.</summary>
  [DispId(117441316)]
  Balloons Balloons { [DispId(117441316), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that causes this sheet to become the active sheet.</summary>
  /// <returns />
  [DispId(117441294 /*0x0700030E*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Activate();

  /// <summary>Gets or sets whether to exclude the sheet in the count of sheets in the drawing.</summary>
  [DispId(117441295 /*0x0700030F*/)]
  bool ExcludeFromCount { [DispId(117441295 /*0x0700030F*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441295 /*0x0700030F*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets or sets whether to exclude the sheet when printing the drawing.</summary>
  [DispId(117441296 /*0x07000310*/)]
  bool ExcludeFromPrinting { [DispId(117441296 /*0x07000310*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117441296 /*0x07000310*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the TitleBlock object associated with the sheet. This property will return Nothing in the case where the sheet doesn't have a title block.</summary>
  [DispId(117441297)]
  TitleBlock TitleBlock { [DispId(117441297), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that adds the specified title block definition to the sheet. Since a sheet can only have one title block at a time, calling this method will remove the existing title block.</summary>
  /// <param name="TitleBlockDefinition">
  ///     <summary>Input Variant that specifies which TitleBlockDefinition to use. The input for the argument can be either a TitleBlockDefinition object or string containing the name of an existing TitleBlockDefinition object.</summary>
  /// </param>
  /// <param name="TitleBlockLocation">
  ///     <summary>Optional input value from the TitleBlockLocationEnum enum that defines which corner of the sheet the title block is positioned in. If not supplied, it defaults to the position defined by the sheet.</summary>
  /// </param>
  /// <param name="PromptStrings">
  ///     <summary>Optional input array of Strings that specifies the input strings to use as input for prompted text fields that my be present in the title block definition. If prompted strings exist in the title block definition you must supply input strings through this argument or this method will fail. The prompt strings and their order are obtained by querying the TextBox objects in the TitleBlockDefinition. The order they're returned by the TextBoxes collection is the same order the input strings need to be supplied in the PromptStrings array.</summary>
  /// </param>
  /// <returns />
  [DispId(117441300)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  TitleBlock AddTitleBlock(
    [MarshalAs(UnmanagedType.Struct), In] object TitleBlockDefinition,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TitleBlockLocation,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object PromptStrings);

  /// <summary>Property that returns the Border or DefaultBorder object associated with the sheet. This property will return Nothing in the case where the sheet doesn't have a border.</summary>
  [DispId(117441298)]
  Border Border { [DispId(117441298), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the CustomTables collection object for this sheet.</summary>
  [DispId(117441315)]
  CustomTables CustomTables { [DispId(117441315), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the RevisionTables collection object.</summary>
  [DispId(117441317)]
  RevisionTables RevisionTables { [DispId(117441317), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the HoleTables collection object.</summary>
  [DispId(117441318)]
  HoleTables HoleTables { [DispId(117441318), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the DrawingNotes collection object consisting of all drawing notes.</summary>
  [DispId(117441319)]
  DrawingNotes DrawingNotes { [DispId(117441319), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that adds the specified border definition to the sheet. This method will fail in the case where a border instance already exists on the sheet. In this case, use the Delete method of the Border object to remove the existing one first.</summary>
  /// <param name="BorderDefinition">
  ///     <summary>Input Variant that specifies which BorderDefinition to use. The input for the argument can be either a BorderDefinition object or string containing the name of an existing BorderDefinition object.</summary>
  /// </param>
  /// <param name="PromptStrings">
  ///     <summary>Optional input array of Strings that specifies the input strings to use as input for prompted text fields that my be present in the border definition. If prompted strings exist in the border definition you must supply input strings through this argument or this method will fail. The prompt strings and their order are obtained by querying the TextBox objects in the BorderDefinition. The order they're returned by the TextBoxes collection is the same order the input strings need to be supplied in the PromptStrings array.</summary>
  /// </param>
  /// <returns />
  [DispId(117441301)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Border AddBorder([MarshalAs(UnmanagedType.Struct), In] object BorderDefinition, [MarshalAs(UnmanagedType.Struct), In, Optional] object PromptStrings);

  /// <summary>Method that adds an instance of the default border to the sheet. This method is the equivalent of inserting the 'Default Border' border. A border created using the default border is created 'on the fly' by Autodesk Inventor using the supplied input. It is not based on an existing border definition.</summary>
  /// <param name="HorizontalZoneCount">
  ///     <summary>Optional value that specifies the number of horizontal zones to be created for the border. If not supplied it will default to a standard value, which varies depending on the width of the sheet.</summary>
  /// </param>
  /// <param name="HorizontalZoneLabelMode">
  ///     <summary>Optional input BorderLabelModeEnum value that specifies label style for the horizontal labels. Valid values are kBorderLabelModeAlphabetical, kBorderLabelModeNumeric, and kBorderLabelModeNone. If not specified, it will default to kBorderLabelModeNumeric.</summary>
  /// </param>
  /// <param name="VerticalZoneCount">
  ///     <summary>Optional value that specifies the number of vertical zones to be created for the border. If not supplied it will default to a standard value, which varies depending on the height of the sheet.</summary>
  /// </param>
  /// <param name="VerticalZoneLabelMode">
  ///     <summary>Optional input BorderLabelModeEnum value that specifies label style for the vertical labels. Valid values are kBorderLabelModeAlphabetical, kBorderLabelModeNumeric, and kBorderLabelModeNone. If not specified, it will default to kBorderLabelModeAlphabetical.</summary>
  /// </param>
  /// <param name="LabelFromBottomRight">
  ///     <summary>Optional input Variant that indicates whether the zone numbers should begin at the bottom\-right or top\-left corner. A value of True indicates the bottom\-right corner and False specifies the top\-left. If not specified, it will default to True.</summary>
  /// </param>
  /// <param name="DelimitByLines">
  ///     <summary>Optional input Boolean input that indicates if delimit zones should be indicated by lines or arrowheads. A value of True indicates lines and False specifies arrowheads. If not specified, it will default to True.</summary>
  /// </param>
  /// <param name="Centermarks">
  ///     <summary>Optional input Boolean that specifies whether to a incorporate center marks into the border. A value of True will add center marks. If not specified, it will default to True.</summary>
  /// </param>
  /// <param name="TopMargin">
  ///     <summary>Optional Double input that specifies the space between the top edge of the sheet and the border line. The distance is specified in centimeters. If not specified, it defaults to a value appropriate for the current active standard.</summary>
  /// </param>
  /// <param name="BottomMargin">
  ///     <summary>Optional Double input that specifies the space between the bottom edge of the sheet and the border line. The distance is specified in centimeters. If not specified, it defaults to a value appropriate for the current active standard.</summary>
  /// </param>
  /// <param name="LeftMargin">
  ///     <summary>Optional Double input that specifies the space between the left edge of the sheet and the border line. The distance is specified in centimeters. If not specified, it defaults to a value appropriate for the current active standard.</summary>
  /// </param>
  /// <param name="RightMargin">
  ///     <summary>Optional input Variant that specifies the space between the right edge of the sheet and the border line. The distance is specified in centimeters. If not specified, it defaults to a value appropriate for the current active standard.</summary>
  /// </param>
  /// <param name="TextStyle">
  ///     <summary>Optional input TextStyle object that specifies the text style for the zone labels.</summary>
  /// </param>
  /// <param name="TextLayer">
  ///     <summary>Optional input Layer object that specifies the layer for the zone labels.</summary>
  /// </param>
  /// <param name="LineLayer">
  ///     <summary>Optional input Layer object that specifies the layer for the border geometry.</summary>
  /// </param>
  /// <returns />
  [DispId(117441302)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DefaultBorder AddDefaultBorder(
    [MarshalAs(UnmanagedType.Struct), In, Optional] object HorizontalZoneCount,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object HorizontalZoneLabelMode,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object VerticalZoneCount,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object VerticalZoneLabelMode,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object LabelFromBottomRight,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object DelimitByLines,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Centermarks,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TopMargin,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BottomMargin,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object LeftMargin,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object RightMargin,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TextStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object TextLayer,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object LineLayer);

  /// <summary>Property that returns the SketchedSymbols collection object. This object provides access to all sketched symbols on a sheet.</summary>
  [DispId(117441299)]
  SketchedSymbols SketchedSymbols { [DispId(117441299), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the AutoCADBlocks collection object. This object provides access to all instances of AutoCAD blocks on a sheet. This property returns Nothing for sheets on an Inventor IDW document.</summary>
  [DispId(117441331)]
  AutoCADBlocks AutoCADBlocks { [DispId(117441331), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the collection for the drawing sheet.</summary>
  [DispId(117441303)]
  ClientViews ClientViews { [DispId(117441303), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(117441305)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Sheet CopyTo([MarshalAs(UnmanagedType.Interface), In] _DrawingDocument TargetDocument);

  /// <summary>Method that deletes this sheet.</summary>
  /// <param name="RetainDependentViews">
  ///     <summary>Indicates whether to retain any views dependent on this sheet.</summary>
  /// </param>
  /// <returns />
  [DispId(117441313)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete([In] bool RetainDependentViews = false);

  /// <summary>Gets the ClientGraphicsCollection object.</summary>
  [DispId(117441321)]
  ClientGraphicsCollection ClientGraphicsCollection { [DispId(117441321), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the GraphicsDataSetsCollection object.</summary>
  [DispId(117441322)]
  GraphicsDataSetsCollection GraphicsDataSetsCollection { [DispId(117441322), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns whether this is a model space sheet created automatically when opening (rather than importing) AutoCAD dwg files.</summary>
  [DispId(117441326)]
  bool IsModelSpaceSheet { [DispId(117441326), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the FeatureControlFrames collection object.</summary>
  [DispId(117441327)]
  FeatureControlFrames FeatureControlFrames { [DispId(117441327), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the SurfaceTextureSymbols collection object.</summary>
  [DispId(117441328 /*0x07000330*/)]
  SurfaceTextureSymbols SurfaceTextureSymbols { [DispId(117441328 /*0x07000330*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the AttributeSets collection object associated with this object.</summary>
  [DispId(2130706452)]
  AttributeSets AttributeSets { [DispId(2130706452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that generates and returns the reference key for this entity.</summary>
  /// <param name="ReferenceKey">
  ///     <summary>Input/output array of Bytes that contains the reference key.</summary>
  /// </param>
  /// <param name="KeyContext">
  ///     <summary>Input Long that specifies the key context. The key context must be supplied when working with any B-Rep entities (and SurfaceBody, FaceShell, Face, Edge, EdgeUse and Vertex objects). A key context is created using the CreateKeyContext method of the ReferenceKeyManager object. For all other object types, the key context argument is not used and is ignored if provided.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706454)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetReferenceKey([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] ReferenceKey, [In] int KeyContext = 0);

  /// <summary>Property that returns the DrawingDimensions collection object. This object provides access to all of the dimensions on the sheet.</summary>
  [DispId(117441314)]
  DrawingDimensions DrawingDimensions { [DispId(117441314), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that creates a GeometryIntent object for use in various annotation and view creations.</summary>
  /// <param name="Geometry">
  ///     <summary>Input object that specifies the geometry. Valid \input objects are DrawingCurve, sketch entities from a sheet sketch, DrawingDimension, Centerline, and Centermark objects. If a DrawingDimension object is input, a Point2d on the dimension must be provided in the Intent argument. A Point object can be provided for true dimensions in an iso\-view. Use the DimensionLine, ExtensionLineOne and ExtensionLineTwo properties on the dimension objects to get points on the dimension.</summary>
  /// </param>
  /// <param name="Intent">
  ///     <summary>Input object that specifies the intent point on the input geometry. This can be a value from PointIntentEnum, a geometry if the intent is the intersection of two geometries, a Point2d object that specifies a sheet point on the geometry or a double value (0 to 1) indicating the parameter on the input curve geometry. The range of valid parameter values can be obtained using the GetParamExtents method on the curve's evaluator.</summary>
  /// </param>
  /// <returns />
  [DispId(117441320)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  GeometryIntent CreateGeometryIntent([MarshalAs(UnmanagedType.IDispatch), In] object Geometry, [MarshalAs(UnmanagedType.Struct), In, Optional] object Intent);

  /// <summary>Property that returns the Centermarks collection object.</summary>
  [DispId(117441323)]
  Centermarks Centermarks { [DispId(117441323), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the Centerlines collection object.</summary>
  [DispId(117441324)]
  Centerlines Centerlines { [DispId(117441324), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that finds drawing curve segments, entities on a sheet sketch, centerlines and centermarks that the given point lies on.</summary>
  /// <param name="PointOnSheet">
  ///     <summary>Input Point2d object that specifies a sheet point.</summary>
  /// </param>
  /// <param name="ProximityTolerance">
  ///     <summary>Input Double that specifies the tolerance value for the search. If not specified, the default internal tolerance is used.</summary>
  /// </param>
  /// <returns />
  [DispId(117441325)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectsEnumerator FindUsingPoint([MarshalAs(UnmanagedType.Interface), In] Point2d PointOnSheet, [MarshalAs(UnmanagedType.Struct), In, Optional] object ProximityTolerance);

  /// <summary>Method that updates the sheet.</summary>
  /// <returns />
  [DispId(117441329)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Update();

  /// <summary>Method that changes the associated layer for all the input objects.</summary>
  /// <param name="Objects">
  ///     <summary>Input ObjectCollection containing the objects to change the layer of. All the objects should belong to the parent Sheet. The collection can contain any drawing object that has a layer associated with it.</summary>
  /// </param>
  /// <param name="Layer">
  ///     <summary>Input Layer object that specifies the new layer to which the objects should be moved to.</summary>
  /// </param>
  /// <returns />
  [DispId(117441330)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ChangeLayer([MarshalAs(UnmanagedType.Interface), In] ObjectCollection Objects, [MarshalAs(UnmanagedType.Interface), In] Layer Layer);

  /// <summary>Read-write property that gets and sets the text property source model. This is the name of a drawing view.</summary>
  [DispId(117441333)]
  string TextPropertySource { [DispId(117441333), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(117441333), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Get the DrawingWeldingSymbols collection object.</summary>
  [DispId(117441334)]
  DrawingWeldingSymbols WeldingSymbols { [DispId(117441334), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Get the RevisionClouds collection object.</summary>
  [DispId(117441335)]
  RevisionClouds RevisionClouds { [DispId(117441335), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the collection of edge symbols on this sheet.</summary>
  [DispId(117441336)]
  EdgeSymbols EdgeSymbols { [DispId(117441336), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(117441304)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _SelectByONK([MarshalAs(UnmanagedType.BStr), In] string ObjectNameKey);

  [DispId(117441281 /*0x07000301*/)]
  string _DisplayName { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(117441281 /*0x07000301*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }
}
