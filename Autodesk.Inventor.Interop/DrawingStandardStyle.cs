// Decompiled with JetBrains decompiler
// Type: Inventor.DrawingStandardStyle
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The DrawingStandardStyle object represents a drawing standard.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("55DBDB4E-BC61-4D53-84F6-86CF24267DD8")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface DrawingStandardStyle
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706434 /*0x7F000002*/)]
  DrawingStylesManager _Parent { [DispId(2130706434 /*0x7F000002*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets/Sets the name of the Style.</summary>
  [DispId(117478401)]
  string Name { [DispId(117478401), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(117478401), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that returns the internal name of the style. The name is the internal English name of the standard style. This name will remain constant and is not affected by locale. This name is never displayed to the user. Note that this name is not guaranteed to be unique.</summary>
  [DispId(117478402)]
  string InternalName { [DispId(117478402), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that indicates if this style is in use.</summary>
  [DispId(117478403)]
  bool InUse { [DispId(117478403), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that deletes the Style/Layer/UnfoldMethod.</summary>
  /// <returns />
  [DispId(117478404)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Property that returns the location of this style, i.e. local to the document, cached locally in the document, exists in the library. Styles that exist in the library cannot be edited.</summary>
  [DispId(117478405)]
  StyleLocationEnum StyleLocation { [DispId(117478405), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that saves this style to the global repository. If a style with the same name is found in the repository, that style is updated.</summary>
  /// <returns />
  [DispId(117478406)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SaveToGlobal();

  /// <summary>Method that updates this style from the global repository.</summary>
  /// <returns />
  [DispId(117478407)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void UpdateFromGlobal();

  /// <summary>Property that gets the up-to-date status of the style against the global repository.</summary>
  [DispId(117478408)]
  bool UpToDate { [DispId(117478408), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that creates a local cached copy of a global style and returns the local style.</summary>
  /// <returns />
  [DispId(117478409)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Style ConvertToLocal();

  /// <summary>Method that creates a new local Style object. The newly created style is returned.</summary>
  /// <param name="Name">
  ///     <summary>Input String that specifies the name for the new style. This name must be unique with respect to all other styles of a similar type in the document. That is, if a dimension style is being copied, the name must be unique with respect to all the other dimension styles. If it is not unique the method will fail.</summary>
  /// </param>
  /// <returns />
  [DispId(117478410)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Style Copy([MarshalAs(UnmanagedType.BStr), In] string Name);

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

  /// <summary>Gets the type of the style.</summary>
  [DispId(117478411)]
  StyleTypeEnum StyleType { [DispId(117478411), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets comments associated with the style.</summary>
  [DispId(117478412)]
  string Comments { [DispId(117478412), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(117478412), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property returning the parent of this object.</summary>
  [DispId(117478413)]
  object Parent { [DispId(117478413), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(117454081)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DrawingStandardStyle _Copy([MarshalAs(UnmanagedType.BStr), In] string Name);

  /// <summary>Returns the active ObjectDefaultsStyle object.</summary>
  [DispId(117454082)]
  ObjectDefaultsStyle ActiveObjectDefaults { [DispId(117454082), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117454082), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  [DispId(117454083)]
  bool _InUse { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(117454083), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(117454084)]
  StyleLocationEnum _StyleLocation { [DispId(117454084), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(117454090)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DrawingStandardStyle _ConvertToLocal();

  [DispId(117454085)]
  string _Name { [DispId(117454085), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(117454085), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(117454086)]
  string _InternalName { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(117454086), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(117454087)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _SaveToGlobal();

  [DispId(117454088)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _UpdateFromGlobal();

  [DispId(117454089)]
  bool _UpToDate { [DispId(117454089), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(117454091)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _Delete();

  /// <summary>Gets and sets whether to exclude characters specified in the ExcludeCharacters property from bend tables and its associated tags.</summary>
  [DispId(117454092)]
  bool ApplyExcludeCharactersToBendTables { [DispId(117454092), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117454092), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to exclude characters specified in the ExcludeCharacters property from hole tables and its associated tags.</summary>
  [DispId(117454093)]
  bool ApplyExcludeCharactersToHoleTables { [DispId(117454093), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117454093), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to exclude characters specified in the ExcludeCharacters property from revision tables and its associated tags.</summary>
  [DispId(117454094)]
  bool ApplyExcludeCharactersToRevisionTables { [DispId(117454094), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117454094), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to exclude characters specified in the ExcludeCharacters property from view names.</summary>
  [DispId(117454095)]
  bool ApplyExcludeCharactersToViewNames { [DispId(117454095), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117454095), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the character to use as a decimal marker.</summary>
  [DispId(117454096)]
  DecimalMarkerTypeEnum DecimalMarkerType { [DispId(117454096), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117454096), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets comma separated list of characters to be excluded from automatic alphabetical indexing.</summary>
  [DispId(117454097)]
  string ExcludeCharacters { [DispId(117454097), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(117454097), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets and sets whether the projection type is first angle or third angle projection.</summary>
  [DispId(117454098)]
  bool FirstAngleProjection { [DispId(117454098), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117454098), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the viewing plane to use as front view when creating a drawing view.</summary>
  [DispId(117454099)]
  FrontViewPlaneEnum FrontViewPlane { [DispId(117454099), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117454099), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that returns the drawing view label defaults for the specified view type.</summary>
  /// <param name="ViewType">
  ///     <summary>Input DrawingViewTypeEnum value that specifies the drawing view type for which to return the label defaults.</summary>
  /// </param>
  /// <param name="Prefix">
  ///     <summary>Output String that returns the default view label prefix.</summary>
  /// </param>
  /// <param name="Visible">
  ///     <summary>Output Boolean that returns whether the label should be displayed by default.</summary>
  /// </param>
  /// <param name="FormattedText">
  ///     <summary>Output String that returns the content of the view label. See the documentation of the DrawingViewLabel.FormattedText property for details, or see the list of XML text formatting tags under Reference Topics in the Overviews section.</summary>
  /// </param>
  /// <param name="ConstrainToBorder">
  ///     <summary>Output Boolean that returns whether the view label is constrained to the view. If a value of True is returned, the view label maintains its relative position to the view boundary as the boundary changes in size or position due to a modeling change, changing a view's assembly representation, or changing the view scale.</summary>
  /// </param>
  /// <param name="PlaceBelowView">
  ///     <summary>Output Boolean that returns whether to place the label below or above the drawing view.</summary>
  /// </param>
  /// <returns />
  [DispId(117454100)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetViewLabelDefaults(
    [In] DrawingViewTypeEnum ViewType,
    [MarshalAs(UnmanagedType.BStr)] out string Prefix,
    out bool Visible,
    [MarshalAs(UnmanagedType.BStr)] out string FormattedText,
    out bool ConstrainToBorder,
    out bool PlaceBelowView);

  /// <summary>Method that sets the drawing view label defaults for the specified view type.</summary>
  /// <param name="ViewType">
  ///     <summary>Input DrawingViewTypeEnum value that specifies the drawing view type for which to set the label defaults.</summary>
  /// </param>
  /// <param name="Prefix">
  ///     <summary>Input String that specifies the default view label prefix.</summary>
  /// </param>
  /// <param name="Visible">
  ///     <summary>Input Boolean that specifies whether the label should be displayed by default.</summary>
  /// </param>
  /// <param name="FormattedText">
  ///     <summary>Input String that sets the content of the view label. See the documentation of the DrawingViewLabel.FormattedText property for details, or see the list of XML text formatting tags under Reference Topics in the Overviews section.</summary>
  /// </param>
  /// <param name="ConstrainToBorder">
  ///     <summary>Input Boolean that specifies whether the view label is constrained to the view. If set to True, the view label maintains its relative position to the view boundary as the boundary changes in size or position due to a modeling change, changing a view's assembly representation, or changing the view scale.</summary>
  /// </param>
  /// <param name="PlaceBelowView">
  ///     <summary>Input Boolean that specifies whether to place the label below or above the drawing view.</summary>
  /// </param>
  /// <returns />
  [DispId(117454101)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetViewLabelDefaults(
    [In] DrawingViewTypeEnum ViewType,
    [MarshalAs(UnmanagedType.BStr), In] string Prefix,
    [In] bool Visible,
    [MarshalAs(UnmanagedType.BStr), In] string FormattedText,
    [In] bool ConstrainToBorder,
    [In] bool PlaceBelowView);

  /// <summary>Gets and sets the line scale for all line styles in the drawing.</summary>
  [DispId(117454102)]
  double GlobalLineScale { [DispId(117454102), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117454102), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the International Standard on which this standard style is based.</summary>
  [DispId(117454103)]
  DraftingStandardEnum InternationalStandardReference { [DispId(117454103), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the units of length measure.</summary>
  [DispId(117454104)]
  UnitsTypeEnum LinearUnits { [DispId(117454104), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117454104), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets thread edge display type for sectional views.</summary>
  [DispId(117454105)]
  bool PartialSectionThreadEnd { [DispId(117454105), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117454105), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets thread edge display type for top views.</summary>
  [DispId(117454106)]
  bool PartialCircularThreadEdge { [DispId(117454106), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117454106), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets an array of Doubles that specify the set of default values for line weights.</summary>
  [DispId(117454107)]
  object PresetLineWeights { [DispId(117454107), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(117454107), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Gets and sets an array of Strings that specify the set of default values for drawing view scales.</summary>
  [DispId(117454108)]
  object PresetScales { [DispId(117454108), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(117454108), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Gets and sets an array of Doubles that specify the set of default values for text heights.</summary>
  [DispId(117454109)]
  object PresetTextHeights { [DispId(117454109), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(117454109), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Gets and sets an array of Doubles that specify the set of default values for section view hatch angles.</summary>
  [DispId(117454110)]
  object PresetSectionHatchAngles { [DispId(117454110), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(117454110), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }
}
