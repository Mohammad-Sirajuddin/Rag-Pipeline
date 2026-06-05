// Decompiled with JetBrains decompiler
// Type: Inventor.DimensionStyle
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The DimensionStyle object represents a dimension style in a drawing.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("3697D2E9-C4C2-4FF5-A60D-F5EC68EACD27")]
[ComImport]
public interface DimensionStyle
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

  /// <summary>Gets and sets the character to use as a decimal marker for alternate dimensions.</summary>
  [DispId(117452801 /*0x07003001*/)]
  DecimalMarkerTypeEnum AlternateDecimalMarkerType { [DispId(117452801 /*0x07003001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452801 /*0x07003001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display units for alternate dimensions in the drawing.</summary>
  [DispId(117452802 /*0x07003002*/)]
  bool AlternateDisplayUnitType { [DispId(117452802 /*0x07003002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452802 /*0x07003002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display the leading zeroes for alternate dimensions in the drawing.</summary>
  [DispId(117452803 /*0x07003003*/)]
  bool AlternateLeadingZeroDisplay { [DispId(117452803 /*0x07003003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452803 /*0x07003003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the precision for linear alternate dimensions in the drawing.</summary>
  [DispId(117452804 /*0x07003004*/)]
  LinearPrecisionEnum AlternateLinearPrecision { [DispId(117452804 /*0x07003004*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452804 /*0x07003004*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the units of length measure used for alternate dimensions in the drawing.</summary>
  [DispId(117452805 /*0x07003005*/)]
  UnitsTypeEnum AlternateLinearUnits { [DispId(117452805 /*0x07003005*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452805 /*0x07003005*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(117452806 /*0x07003006*/)]
  DimensionStyleFormatEnum AlternateStyleFormat { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(117452806 /*0x07003006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(117452806 /*0x07003006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display the trailing zeroes for alternate dimensions in the drawing.</summary>
  [DispId(117452807 /*0x07003007*/)]
  bool AlternateTrailingZeroDisplay { [DispId(117452807 /*0x07003007*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452807 /*0x07003007*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(117452808 /*0x07003008*/)]
  bool AlternateUnitsDisplay { [DispId(117452808 /*0x07003008*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452808 /*0x07003008*/), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the precision for angular dimensions in the drawing.</summary>
  [DispId(117452809 /*0x07003009*/)]
  AngularPrecisionEnum AngularPrecision { [DispId(117452809 /*0x07003009*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452809 /*0x07003009*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(117452810 /*0x0700300A*/)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DimensionStyle _Copy([MarshalAs(UnmanagedType.BStr), In] string Name);

  /// <summary>Gets and sets the character to use as a decimal marker for dimensions.</summary>
  [DispId(117452811 /*0x0700300B*/)]
  DecimalMarkerTypeEnum DecimalMarkerType { [DispId(117452811 /*0x0700300B*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452811 /*0x0700300B*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(117452812 /*0x0700300C*/)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _Delete();

  /// <summary>Gets and sets whether to display units for dimensions in the drawing.</summary>
  [DispId(117452813 /*0x0700300D*/)]
  bool DisplayUnitType { [DispId(117452813 /*0x0700300D*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452813 /*0x0700300D*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(117452814 /*0x0700300E*/)]
  bool _InUse { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(117452814 /*0x0700300E*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets whether to display the leading zeroes for dimensions in the drawing.</summary>
  [DispId(117452815 /*0x0700300F*/)]
  bool LeadingZeroDisplay { [DispId(117452815 /*0x0700300F*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452815 /*0x0700300F*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the precision value for linear dimensions in the drawing.</summary>
  [DispId(117452816 /*0x07003010*/)]
  LinearPrecisionEnum LinearPrecision { [DispId(117452816 /*0x07003010*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452816 /*0x07003010*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the units of length measure used for dimensions in the drawing.</summary>
  [DispId(117452817)]
  UnitsTypeEnum LinearUnits { [DispId(117452817), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452817), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(117452818)]
  StyleLocationEnum _StyleLocation { [DispId(117452818), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(117452837)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DimensionStyle _ConvertToLocal();

  [DispId(117452819)]
  string _Name { [DispId(117452819), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(117452819), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets and sets the dimension prefix.</summary>
  [DispId(117452820)]
  string Prefix { [DispId(117452820), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(117452820), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets and sets the location of prefix and suffix.</summary>
  [DispId(117452821)]
  PrefixAndSuffixOrderEnum PrefixAndSuffixOrder { [DispId(117452821), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452821), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the dimension suffix.</summary>
  [DispId(117452822)]
  string Suffix { [DispId(117452822), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(117452822), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets and sets the text style used for the dimension style.</summary>
  [DispId(117452823)]
  TextStyle TextStyle { [DispId(117452823), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117452823), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that returns the Tolerance object. The Tolerance object contains methods and properties to query and modify tolerance types and values.</summary>
  [DispId(117452824)]
  Tolerance Tolerance { [DispId(117452824), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the number of decimal places visible to the right of the decimal marker in tolerance text for alternate dimensions.</summary>
  [DispId(117452825)]
  int ToleranceAlternateUnitPrecision { [DispId(117452825), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452825), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(117452826)]
  int _ToleranceAngularPrecision { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(117452826), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(117452826), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the size of the font used for tolerances.</summary>
  [DispId(117452827)]
  double ToleranceFontSize { [DispId(117452827), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452827), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display the leading zeroes for tolerances.</summary>
  [DispId(117452828)]
  bool ToleranceLeadingZeroDisplay { [DispId(117452828), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452828), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the number of decimal places visible to the right of the decimal marker in tolerance text for linear dimensions.</summary>
  [DispId(117452829)]
  int ToleranceLinearPrecision { [DispId(117452829), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452829), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the text style used for tolerance.</summary>
  [DispId(117452830)]
  TextStyle ToleranceTextStyle { [DispId(117452830), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117452830), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets whether to display the trailing zeroes for tolerances.</summary>
  [DispId(117452831)]
  bool ToleranceTrailingZeroDisplay { [DispId(117452831), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452831), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display the trailing zeroes for dimensions in the drawing.</summary>
  [DispId(117452832 /*0x07003020*/)]
  bool TrailingZeroDisplay { [DispId(117452832 /*0x07003020*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452832 /*0x07003020*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(117452833)]
  string _InternalName { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(117452833), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(117452834)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _SaveToGlobal();

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(117452835)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void _UpdateFromGlobal();

  [DispId(117452836)]
  bool _UpToDate { [DispId(117452836), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the precision of the tolerance text for angular dimensions.</summary>
  [DispId(117452838)]
  AngularPrecisionEnum ToleranceAngularPrecision { [DispId(117452838), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452838), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that gets and sets the leader style used for the dimension style.</summary>
  [DispId(117452839)]
  LeaderStyle LeaderStyle { [DispId(117452839), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; [DispId(117452839), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the display format for all non-angular dimensions.</summary>
  [DispId(117452840)]
  DisplayFormatEnum DisplayFormat { [DispId(117452840), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452840), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the size of the stacked text relative to the default text size. The valid range of values is 0.25 to 1.25.</summary>
  [DispId(117452841)]
  double FractionalTextScale { [DispId(117452841), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452841), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the alternate units display format for all non-angular dimensions.</summary>
  [DispId(117452842)]
  DisplayFormatEnum AlternateDisplayFormat { [DispId(117452842), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452842), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the size of the stacked text relative to the default text size when using alternate units. The valid range of values is 0.25 to 1.25.</summary>
  [DispId(117452843)]
  double AlternateFractionalTextScale { [DispId(117452843), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452843), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the height of the arrowhead relative to the associated line.</summary>
  [DispId(117452844)]
  double ArrowheadHeight { [DispId(117452844), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452844), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the size of the arrowhead.</summary>
  [DispId(117452845)]
  double ArrowheadSize { [DispId(117452845), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452845), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the arrowhead style to use.</summary>
  [DispId(117452846)]
  ArrowheadTypeEnum ArrowheadType { [DispId(117452846), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452846), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the color for the style.</summary>
  [DispId(117452847)]
  Color Color { [DispId(117452847), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117452847), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the distance the extension line is drawn past the dimension line.</summary>
  [DispId(117452848 /*0x07003030*/)]
  double Extension { [DispId(117452848 /*0x07003030*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452848 /*0x07003030*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the distance between the dimension text and the dimension lines.</summary>
  [DispId(117452849)]
  double Gap { [DispId(117452849), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452849), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that returns information regarding the custom line type in use. The method returns a failure if the return value of the LineType property is not kCustomLineType.</summary>
  /// <param name="LineTypeName">
  ///     <summary>Output string that returns the name of the line type.</summary>
  /// </param>
  /// <param name="LineTypeDescription">
  ///     <summary>Output string that returns the description of the line type.</summary>
  /// </param>
  /// <returns />
  [DispId(117452850)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetCustomLineType([MarshalAs(UnmanagedType.BStr)] out string LineTypeName, [MarshalAs(UnmanagedType.BStr)] out string LineTypeDescription);

  /// <summary>Method that sets a custom line type to the style from the specified .lin file. The method automatically changes the value of LineType property to kCustomLineType.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input string that specifies the full file name of the *.lin file containing the custom line types.</summary>
  /// </param>
  /// <param name="LineTypeName">
  ///     <summary>Input string that specifies the name of the line type.</summary>
  /// </param>
  /// <param name="ReplaceExisting">
  ///     <summary>Input Boolean that specifies whether to replace the existing line type if a line type of the same name exists. If set to False, and a line type of the same name exists, this method returns an error.</summary>
  /// </param>
  /// <returns />
  [DispId(117452855)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetCustomLineType([MarshalAs(UnmanagedType.BStr), In] string FullFileName, [MarshalAs(UnmanagedType.BStr), In] string LineTypeName, [In] bool ReplaceExisting);

  /// <summary>Gets and sets the line type override for the style.</summary>
  [DispId(117452851)]
  LineTypeEnum LineType { [DispId(117452851), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452851), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the line weight override for the style.</summary>
  [DispId(117452852)]
  double LineWeight { [DispId(117452852), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452852), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the distance from an edge or point to the endpoint of the extension line.</summary>
  [DispId(117452853)]
  double OriginOffset { [DispId(117452853), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452853), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the distance from the referenced part edge to a parallel dimension line.</summary>
  [DispId(117452854)]
  double PartOffset { [DispId(117452854), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452854), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display break symbols for dimensions on a broken view.</summary>
  [DispId(117452856)]
  bool ShowBreakSymbol { [DispId(117452856), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452856), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display the dimension line when arrowheads are outside the dimension extension lines.</summary>
  [DispId(117452857)]
  bool ShowDimensionLine { [DispId(117452857), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452857), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the distance between the parallel dimension lines.</summary>
  [DispId(117452858)]
  double Spacing { [DispId(117452858), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452858), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the internal arrowhead styles to use for chain dimensions.</summary>
  [DispId(117452859)]
  ArrowheadTypeEnum ArrowheadTypeForChainDimensions { [DispId(117452859), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452859), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display the included zeroes for alternate dimensions in the drawing.</summary>
  [DispId(117452860)]
  bool AlternateIncludedZeroDisplay { [DispId(117452860), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452860), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display the included zeroes for dimensions in the drawing.</summary>
  [DispId(117452861)]
  bool IncludedZeroDisplay { [DispId(117452861), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452861), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display the included zeroes for tolerances in alternate units.</summary>
  [DispId(117452862)]
  bool ToleranceAlternateIncludedZeroDisplay { [DispId(117452862), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452862), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display the leading zeroes for tolerances in alternate units.</summary>
  [DispId(117452863)]
  bool ToleranceAlternateLeadingZeroDisplay { [DispId(117452863), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452863), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display the trailing zeroes for tolerances in alternate units.</summary>
  [DispId(117452864 /*0x07003040*/)]
  bool ToleranceAlternateTrailingZeroDisplay { [DispId(117452864 /*0x07003040*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452864 /*0x07003040*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display the included zeroes for tolerances.</summary>
  [DispId(117452865)]
  bool ToleranceIncludedZeroDisplay { [DispId(117452865), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452865), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the arrowhead type for the origin member of ordinate dimension sets.</summary>
  [DispId(117452866)]
  ArrowheadTypeEnum OrdinateDimensionOriginArrowheadType { [DispId(117452866), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452866), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display angular dimension values as decimal degrees or degrees-minutes-seconds.</summary>
  [DispId(117452867)]
  bool AngularFormatIsDecimalDegrees { [DispId(117452867), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452867), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display the leading zeroes for angular dimensions in the drawing.</summary>
  [DispId(117452868)]
  bool AngularLeadingZeroDisplay { [DispId(117452868), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452868), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to display the trailing zeroes for angular dimensions in the drawing.</summary>
  [DispId(117452869)]
  bool AngularTrailingZeroDisplay { [DispId(117452869), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452869), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the orientation of the text in an aligned dimension.</summary>
  [DispId(117452870)]
  DimensionTextOrientationEnum AlignedDimensionTextOrientation { [DispId(117452870), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452870), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets inside or outside placement of arrows for Angular dimensions.</summary>
  [DispId(117452871)]
  bool AngularArrowsInside { [DispId(117452871), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452871), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets if the first extension line of an angular dimension is hidden.</summary>
  [DispId(117452872)]
  bool AngularHideExtensionLineOne { [DispId(117452872), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452872), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets if the second extension line of an angular dimension is hidden.</summary>
  [DispId(117452873)]
  bool AngularHideExtensionLineTwo { [DispId(117452873), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452873), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the optional modifier that controls the controls the position of text in an angular dimension.</summary>
  [DispId(117452874)]
  DimensionTextModifierEnum AngularTextModifier { [DispId(117452874), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452874), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the orientation of angular dimension text.</summary>
  [DispId(117452875)]
  DimensionTextOrientationEnum AngularTextOrientation { [DispId(117452875), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452875), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether the prefix and suffix are inside or outside the basic dimension box.</summary>
  [DispId(117452876)]
  bool BasicDimensionPrefixSuffixInside { [DispId(117452876), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452876), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the arrangement of the alternate dimension display for bend notes.</summary>
  [DispId(117452877)]
  DimensionStyleFormatEnum BendNoteDualFormat { [DispId(117452877), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452877), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the arrangement of the alternate dimension display for chamfer notes.</summary>
  [DispId(117452878)]
  DimensionStyleFormatEnum ChamferNoteDualFormat { [DispId(117452878), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452878), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets inside or outside placement of arrows for diameter dimensions.</summary>
  [DispId(117452879)]
  bool DiameterArrowsInside { [DispId(117452879), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452879), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets if single or dual diameter dimension lines should be displayed.</summary>
  [DispId(117452880 /*0x07003050*/)]
  bool DiameterDualDimensionLine { [DispId(117452880 /*0x07003050*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452880 /*0x07003050*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the orientation of text in a diameter dimension when the text is external using a leader line.</summary>
  [DispId(117452881)]
  DimensionTextOrientationEnum DiameterExternalTextOrientation { [DispId(117452881), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452881), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the orientation of text in a diameter dimension when the text is within a dimension line.</summary>
  [DispId(117452882)]
  DimensionTextOrientationEnum DiameterInternalTextOrientation { [DispId(117452882), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452882), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets if the leader line of a diameter dimension extends to the center or not.</summary>
  [DispId(117452883)]
  bool DiameterLeaderFromCenter { [DispId(117452883), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452883), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the position of multiple lines of text relative to the landing line in a diameter dimension.&amp;nbsp;Valid values are kFirstLineCenteredOnLandingLine, kAllAboveLandingLine, kAllAboveLandingLineWithUnderline, kFirstLineAboveLandingLine, and kJISAlignment.</summary>
  [DispId(117452884)]
  MultiLineDimensionTextEnum DiameterMultiLineTextOrientation { [DispId(117452884), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(117452884), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets if the diameter symbol should be shown in a diameter dimension.</summary>
  [DispId(117452885)]
  bool DiameterShowDiameterSymbol { [DispId(117452885), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452885), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to use a quadrant or ignore the quadrant angular dimension text.</summary>
  [DispId(117452886)]
  bool AngularUseQuadrant { [DispId(117452886), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452886), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the arrangement of the alternate dimension display for dimensions.</summary>
  [DispId(117452887)]
  DimensionStyleFormatEnum DimensionDualFormat { [DispId(117452887), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(117452887), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets the position of multiple lines of text relative to the landing line in a linear dimension.&amp;nbsp;Valid values are kAllAboveLandingLine and kFirstLineAboveLandingLine.</summary>
  [DispId(117452888)]
  MultiLineDimensionTextEnum LinearMultiLineTextOrientation { [DispId(117452888), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(117452888), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the arrangement of the alternate dimension display for hole notes.</summary>
  [DispId(117452889)]
  DimensionStyleFormatEnum HoleNoteDualFormat { [DispId(117452889), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(117452889), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets the orientation of the text in a horizontal dimension.&amp;nbsp;Valid values are kParallelDimensionText and kInlineHorizontalText.</summary>
  [DispId(117452890)]
  DimensionTextOrientationEnum HorizontalDimensionTextOrientation { [DispId(117452890), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(117452890), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets inside or outside placement of arrows for linear dimensions.</summary>
  [DispId(117452891)]
  bool LinearArrowsInside { [DispId(117452891), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452891), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets if the first extension line of a linear dimension is hidden.</summary>
  [DispId(117452892)]
  bool LinearHideExtensionLineOne { [DispId(117452892), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452892), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets if the second extension line of a linear dimension is hidden.</summary>
  [DispId(117452893)]
  bool LinearHideExtensionLineTwo { [DispId(117452893), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452893), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the type of alignment to use for ordinate dimensions.</summary>
  [DispId(117452894)]
  OrdinateDimensionAlignmentEnum OrdinateAlignment { [DispId(117452894), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452894), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets if the origin indicator is to be hidden or not.</summary>
  [DispId(117452895)]
  bool OrdinateHideOriginIndicator { [DispId(117452895), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452895), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets if jogged leaders for ordinate dimensions is allowed or not.</summary>
  [DispId(117452896 /*0x07003060*/)]
  bool OrdinateJoggingAllowed { [DispId(117452896 /*0x07003060*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452896 /*0x07003060*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets if positive values should be shown in both directions or not for an ordinate dimension.</summary>
  [DispId(117452897)]
  bool OrdinatePositiveBothDirections { [DispId(117452897), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452897), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets if the direction arrow should be shown or not for ordinate dimensions.</summary>
  [DispId(117452898)]
  bool OrdinateShowDirection { [DispId(117452898), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452898), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets if the origin indicator is to be used or not.</summary>
  [DispId(117452899)]
  bool OrdinateUseOriginIndicator { [DispId(117452899), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452899), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the arrangement of the alternate dimension display for punch notes.</summary>
  [DispId(117452900)]
  DimensionStyleFormatEnum PunchNoteDualFormat { [DispId(117452900), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452900), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets inside or outside placement of arrows for radial dimensions.</summary>
  [DispId(117452901)]
  bool RadialArrowsInside { [DispId(117452901), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452901), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets if the leader line of a radial dimension is jogged or not.</summary>
  [DispId(117452902)]
  bool RadialJoggedLeader { [DispId(117452902), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452902), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets if the leader line of a radial dimension extends from the center or not.</summary>
  [DispId(117452903)]
  bool RadialLeaderFromCenter { [DispId(117452903), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452903), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the position of multiple lines of text relative to the landing line in a radial dimension.</summary>
  [DispId(117452904)]
  MultiLineDimensionTextEnum RadialMultiLineTextOrientation { [DispId(117452904), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452904), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the orientation of text in a radial dimension.</summary>
  [DispId(117452905)]
  DimensionTextOrientationEnum RadialTextOrientation { [DispId(117452905), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452905), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the vertical justification of dimension tolerance text.</summary>
  [DispId(117452906)]
  VerticalTextAlignmentEnum ToleranceJustification { [DispId(117452906), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452906), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether to show angles using fractional degrees or minutes and seconds.</summary>
  [DispId(117452907)]
  bool ToleranceShowMinuteSecond { [DispId(117452907), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452907), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets how to display zero tolerances.</summary>
  [DispId(117452908)]
  DimensionZeroToleranceDisplayEnum ToleranceZeroToleranceDisplay { [DispId(117452908), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452908), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the orientation of the text in a vertical dimension.</summary>
  [DispId(117452909)]
  DimensionTextOrientationEnum VerticalDimensionTextOrientation { [DispId(117452909), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117452909), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
}
