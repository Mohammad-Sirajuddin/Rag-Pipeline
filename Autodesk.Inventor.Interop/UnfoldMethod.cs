// Decompiled with JetBrains decompiler
// Type: Inventor.UnfoldMethod
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The UnfoldMethod object provides access to the information associated with a specific unfold method. This object derives from the Style object.</summary>
[Guid("F69435CA-41FA-4FDC-8E07-2D677A30AB2C")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface UnfoldMethod
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706434 /*0x7F000002*/)]
  DrawingStylesManager _Parent { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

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

  /// <summary>Property that returns the type of unfold method used by this UnfoldMethod object. kLinearUnfoldMethod, kBendTableUnfoldMethod, and kCustomEquationUnfoldMethod are possible return values.</summary>
  [DispId(150996482 /*0x09000602*/)]
  UnfoldMethodTypeEnum UnfoldMethodType { [DispId(150996482 /*0x09000602*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets/sets the kFactor associated with this unfold method.</summary>
  [DispId(150996488 /*0x09000608*/)]
  string kFactor { [DispId(150996488 /*0x09000608*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(150996488 /*0x09000608*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Method that writes the bend table information of the UnfoldMethod object into an external file. This method is only valid in the case where UnfoldMethodType is kBendTableUnfoldMethod.</summary>
  /// <param name="FileName">
  ///     <summary>Input String that specifies the name of the file to write bend table information to.</summary>
  /// </param>
  /// <returns />
  [DispId(150996485 /*0x09000605*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void WriteBendTableToFile([MarshalAs(UnmanagedType.BStr), In] string FileName);

  /// <summary>Gets and sets whether the bend or open angle value is to be used for the angle in equations.</summary>
  [DispId(150996489 /*0x09000609*/)]
  BendAngleTypeEnum BendAngleType { [DispId(150996489 /*0x09000609*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(150996489 /*0x09000609*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that deletes the specified equation. An equation unfold method always needs to have at least one equation. Deleting the last equation will cause a default equation to be created.</summary>
  /// <param name="Index">
  ///     <summary>Input Long that specifies which equation to delete. Valid values are 1 to the current value of the UnfoldMethod.EquationCount property.</summary>
  /// </param>
  /// <returns />
  [DispId(150996490 /*0x0900060A*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void DeleteEquation([In] int Index);

  /// <summary>Property that reports the number of equations currently associated with this unfold method. This property is only used in the case where the UnfoldMethodType property returns kCustomEquationUnfoldMethod and will return 0 for other unfold method types.</summary>
  [DispId(150996491 /*0x0900060B*/)]
  int EquationCount { [DispId(150996491 /*0x0900060B*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that specifies the type of equation defined for the unfold method. This property is only valid in the case where the UnfoldMethodType property returns kCustomEquationUnfoldMethod. In all other cases the value of this property should be ignored.</summary>
  [DispId(150996492 /*0x0900060C*/)]
  UnfoldMethodEquationTypeEnum EquationType { [DispId(150996492 /*0x0900060C*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that sets this unfold method to be an equation type of unfold method and defines the associated equation and limits.</summary>
  /// <param name="Index">
  ///     <summary>Input Long that specifies which equation to get. Valid values are 1 to the current value of the UnfoldMethod.EquationCount property.</summary>
  /// </param>
  /// <param name="Equation">
  ///                 <summary>Output String that contains the equation. This String uses xml like syntax to allow the inclusion of predefined variables. The available variables and an example of their use are shown below.
  /// &lt;Angle\&gt; - Variable used to specify the bend angle within an equation (β).
  /// &lt;Thickness\&gt; - Variable used to specify the thickness within an equation (μ).
  /// &lt;Radius\&gt; - Variable used to specify the inner radius within an equation (ρ).
  /// &lt;Pi\&gt; - Variable used to specify pi within an equation (π).
  /// Example:
  /// "&lt;Pi\&gt; * ((180 deg - &lt;Angle\&gt;)/180 deg) * (&lt;Radius\&gt; + (&lt;Thickness\&gt;/2 ul) * (0.65 ul + 0.5 ul * log(&lt;Radius\&gt; / &lt;Thickness\&gt;))) – 2 ul * (&lt;Radius\&gt; + &lt;Thickness\&gt; * tan(( 180 deg - &lt;Angle\&gt;) / 2 ul)" </summary>
  ///             </param>
  /// <param name="MinimumValue">
  ///     <summary>Output String that specifies the minimum value.</summary>
  /// </param>
  /// <param name="MinimumCompareCondition">
  ///     <summary>Output value that specifies the comparison type used for the minimum value. Valid values are kGreaterThanComparisonType, kGreaterThanOrEqualToComparisonType, and kEqualToComparisonType.</summary>
  /// </param>
  /// <param name="BoundedVariable">
  ///     <summary>Output String that specifies the name of the variable whose values are being bounded. Possible returned values are "Angle" (&amp;beta;), "Thickness" (&amp;mu;), and "Radius" (&amp;rho;).</summary>
  /// </param>
  /// <param name="MaximumValue">
  ///     <summary>Output String that specifies the maximum value. If an empty string is returned then no maximum value is defined.</summary>
  /// </param>
  /// <param name="MaximumCompareCondition">
  ///     <summary>Output value that specifies the comparison type used for the maximum value. If the MaximumValue is an empty string the value of this argument should be ignored. Valid values are kLessThanComparisonType or kLessThanOrEqualToComparisonType.</summary>
  /// </param>
  /// <returns />
  [DispId(150996493 /*0x0900060D*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetEquation(
    [In] int Index,
    [MarshalAs(UnmanagedType.BStr)] out string Equation,
    [MarshalAs(UnmanagedType.BStr)] out string MinimumValue,
    out ComparisonTypeEnum MinimumCompareCondition,
    [MarshalAs(UnmanagedType.BStr)] out string BoundedVariable,
    [MarshalAs(UnmanagedType.BStr)] out string MaximumValue,
    out ComparisonTypeEnum MaximumCompareCondition);

  /// <summary>Method that creates or edits an equation associated with this unfold method. Creating the first equation will change the unfold method be to a custom equation type of unfold method.</summary>
  /// <param name="Index">
  ///                 <summary>Input Long that specifies which equation to set. When editing an existing equation, valid values are 1 to the current value of the UnfoldMethod.EquationCount property. Any value outside of this range will cause a new equation to be created.
  /// If a new equation is created it will be positioned within the existing equations depending on how its bounding conditions compare to the other equations. This is the same behavior as in the user-interface.</summary>
  ///             </param>
  /// <param name="EquationType">
  ///     <summary>Input value from UnfoldMethodEquationTypeEnum that specifies the type of equation being defined.</summary>
  /// </param>
  /// <param name="Equation">
  ///                 <summary>Inputt String that contains the equation. This String uses xml like syntax to allow the inclusion of predefined variables. The available variables and an example of their use are shown below.
  /// &lt;Angle\&gt; - Variable used to specify the bend angle within an equation (β).
  /// &lt;Thickness\&gt; - Variable used to specify the thickness within an equation (μ).
  /// &lt;Radius\&gt; - Variable used to specify the inner radius within an equation (ρ).
  /// &lt;Pi\&gt; - Variable used to specify pi within an equation (π).
  /// Example:
  /// "&lt;Pi\&gt; * ((180 deg - &lt;Angle\&gt;)/180 deg) * (&lt;Radius\&gt; + (&lt;Thickness\&gt;/2 ul) * (0.65 ul + 0.5 ul * log(&lt;Radius\&gt; / &lt;Thickness\&gt;))) – 2 ul * (&lt;Radius\&gt; + &lt;Thickness\&gt; * tan(( 180 deg - &lt;Angle\&gt;) / 2 ul)"</summary>
  ///             </param>
  /// <param name="MinimumValue">
  ///     <summary>Optional input String that specifies the minimum value. This can be any valid expression. If this argument is supplied the MinimumCompareCondition and BoundedVariable arguments must also be provided. The maximum value is optional. If this is not supplied then there is no minimum limit to the value.</summary>
  /// </param>
  /// <param name="MinimumCompareCondition">
  ///     <summary>Optional input value from ComparisonTypeEnum that specifies the method used to compare the value to the minimum value. Valid values are kGreaterThanComparisonTypekLessThanComparisonType, kGreaterThanOrEqualToComparisonTypekLessThanOrEqualToComparisonType, or kEqualToComparisonType. If this argument is supplied the MinimumValue and BoundedVariable arguments must also be provided.</summary>
  /// </param>
  /// <param name="BoundedVariable">
  ///     <summary>Optional input String that specifies the name of the variable whose values are being bounded. Possible values are "Angle" (&amp;beta;), "Thickness" (&amp;mu;), and "Radius" (&amp;rho;).</summary>
  /// </param>
  /// <param name="MaximumValue">
  ///     <summary>Optional input String that specifies the maximum value as an expression. This argument is ignored in the case where the MinimumCompareCondition is kEqualToComparisonType.</summary>
  /// </param>
  /// <param name="MaximumCompareCondition">
  ///     <summary>Optional input value from ComparisonTypeEnum that specifies the method used to compare the value to the maximum value. Valid values are kLessThanComparisonType or kLessThanOrEqualToComparisonType. This argument is ignored in the case where the MinimumCompareCondition is kEqualToComparisonType.</summary>
  /// </param>
  /// <returns />
  [DispId(150996494 /*0x0900060E*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetEquation(
    [In] int Index,
    [In] UnfoldMethodEquationTypeEnum EquationType,
    [MarshalAs(UnmanagedType.BStr), In] string Equation,
    [MarshalAs(UnmanagedType.BStr), In] string MinimumValue = "0 deg",
    [In] ComparisonTypeEnum MinimumCompareCondition = ComparisonTypeEnum.kLessThanOrEqualToComparisonType,
    [MarshalAs(UnmanagedType.BStr), In] string BoundedVariable = "Angle",
    [MarshalAs(UnmanagedType.BStr), In] string MaximumValue = "180 deg",
    [In] ComparisonTypeEnum MaximumCompareCondition = ComparisonTypeEnum.kLessThanOrEqualToComparisonType);

  /// <summary>Gets and sets the factor used when unfolding ruled surfaces defined using ellipses and splines.</summary>
  [DispId(150996495 /*0x0900060F*/)]
  string SplineFactor { [DispId(150996495 /*0x0900060F*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(150996495 /*0x0900060F*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }
}
