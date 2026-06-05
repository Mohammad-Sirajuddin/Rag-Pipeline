// Decompiled with JetBrains decompiler
// Type: Inventor.DerivedPartCoordinateSystemDef
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The DerivedPartCoordinateSystemDef object allows you to query and define the coordinate system for a derived part, as well as to include and exclude elements and characteristics from the base part to the part to be derived.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("E9AFE0F2-46D5-4022-B668-F0AE494C48B1")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface DerivedPartCoordinateSystemDef
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that defines whether all surfaces are included in the derived part. Valid input for this property is kDerivedIncludeAll, kDerivedExcludeAll, and kDerivedIndividualDefined.</summary>
  [DispId(83929602)]
  DerivedComponentOptionEnum IncludeAllSurfaces { [DispId(83929602), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(83929602), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that defines whether exported parameters are included in the derived part. This property is initialized to True when the DerivedPartDefinition object is created.</summary>
  [DispId(83929605)]
  bool IncludeAllParameters { [DispId(83929605), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(83929605), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(83929606)]
  bool IncludeBody { [DispId(83929606), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(83929606), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(83929607)]
  bool BodyAsSolidBody { [DispId(83929607), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(83929607), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that causes all entities within the derived part component to be set to kDerivedIncludeAll.</summary>
  /// <returns />
  [DispId(83929608)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void IncludeAll();

  /// <summary>Method that causes all entities within the derived part component to be set to kDerivedExcludeAll. Description This method should exclude all solids, surfaces, sketches, 3d sketches, sketch blocks, sketch block definitions, workfeatures, parameters and iMate definitions.</summary>
  /// <returns />
  [DispId(83929609)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ExcludeAll();

  /// <summary>Property that gets the collection of surfaces available in the selected part along with the inclusion option for each surface.</summary>
  [DispId(83929614)]
  DerivedPartEntities Surfaces { [DispId(83929614), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that gets the collection of iMates available in the selected part along with the inclusion option for each iMate.</summary>
  [DispId(83929616)]
  DerivedPartEntities iMateDefinitions { [DispId(83929616), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that gets the collection of parameters available in the selected part along with the inclusion option for each parameter.</summary>
  [DispId(83929617)]
  DerivedPartEntities Parameters { [DispId(83929617), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets how bodies are derived. Valid options are kDeriveAsSingleBodyWithSeams, kDeriveAsSingleBodyNoSeams, kDeriveAsMultipleBodies and kDeriveAsWorkSurface.</summary>
  [DispId(83929618)]
  DerivedComponentStyleEnum DeriveStyle { [DispId(83929618), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83929618), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether all solids are included in the derived part.&amp;nbsp;Valid input for this property is kDerivedIncludeAll, kDerivedExcludeAll, and kDerivedIndividualDefined.</summary>
  [DispId(83929619)]
  DerivedComponentOptionEnum IncludeAllSolids { [DispId(83929619), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83929619), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that gets the collection of solids available in the selected part along with the inclusion option for each solid.</summary>
  [DispId(83929620)]
  DerivedPartEntities Solids { [DispId(83929620), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets whether all iMates are included in the derived part.</summary>
  [DispId(83929621)]
  DerivedComponentOptionEnum IncludeAlliMateDefinitions { [DispId(83929621), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83929621), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the name of the active Design View Representation for the derived part. An empty string indicates the Master design view is used.&amp;nbsp;The IsAssociativeDesignView property indicates if an associate link to the design view is created or not.</summary>
  [DispId(83929622)]
  string ActiveDesignViewRepresentation { [DispId(83929622), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(83929622), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Read-write property that gets and sets if there is an associative link to the specified design view.</summary>
  [DispId(83929625)]
  bool IsAssociativeDesignView { [DispId(83929625), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(83929625), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets the Reduced Memory Mode.</summary>
  [DispId(83929623)]
  bool ReducedMemoryMode { [DispId(83929623), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83929623), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(83929624)]
  bool UseColorOverridesFromSource { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83929624), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83929624), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets or sets the name of active model state for the derived part.</summary>
  [DispId(83929626)]
  string ActiveModelState { [DispId(83929626), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(83929626), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Read-write Boolean property that specifies whether to link face color from source component or not.</summary>
  [DispId(83929627)]
  bool LinkFaceColorFromSource { [DispId(83929627), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83929627), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(83929631)]
  bool LinkSheetMetalStyles { [DispId(83929631), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83929631), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write Boolean property that specifies whether to link sketch formatting from source component or not.</summary>
  [DispId(83929628)]
  bool LinkSketchFormattingFromSource { [DispId(83929628), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83929628), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write Boolean property that specifies whether to use the oriented minimum bounding box or orthogonal bounding box for the components that are included as bounding box.</summary>
  [DispId(83929629)]
  bool UseOrientedMinimumBoundingBox { [DispId(83929629), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83929629), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that returns the scale factors along the x, y and z directions.</summary>
  /// <param name="XScale">
  ///     <summary>Output Double that specifies the x scale.</summary>
  /// </param>
  /// <param name="YScale">
  ///     <summary>Output Double that specifies the y scale.</summary>
  /// </param>
  /// <param name="ZScale">
  ///     <summary>Output Double that specifies the z scale.</summary>
  /// </param>
  /// <returns />
  [DispId(83951361)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetScale(out double XScale, out double YScale, out double ZScale);

  /// <summary>Method that sets the scale factors along the x, y and z directions.</summary>
  /// <param name="XScale">
  ///     <summary>Input Double that specifies the x scale.</summary>
  /// </param>
  /// <param name="YScale">
  ///     <summary>Input Double that specifies the y scale.</summary>
  /// </param>
  /// <param name="ZScale">
  ///     <summary>Input Double that specifies the z scale.</summary>
  /// </param>
  /// <returns />
  [DispId(83951362)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetScale([In] double XScale, [In] double YScale, [In] double ZScale);

  /// <summary>Method that returns the coordinate system.</summary>
  /// <param name="Origin">
  ///     <summary>Output that specifies the origin of the coordinate system.</summary>
  /// </param>
  /// <param name="XAxis">
  ///     <summary>Output that specifies the x-axis of the coordinate system.</summary>
  /// </param>
  /// <param name="YAxis">
  ///     <summary>Output that specifies the y-axis of the coordinate system.</summary>
  /// </param>
  /// <param name="ZAxis">
  ///     <summary>Output that specifies the z-axis of the coordinate system.</summary>
  /// </param>
  /// <returns />
  [DispId(83951363)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetCoordinateSystem([MarshalAs(UnmanagedType.Interface)] out Point Origin, [MarshalAs(UnmanagedType.Interface)] out Vector XAxis, [MarshalAs(UnmanagedType.Interface)] out Vector YAxis, [MarshalAs(UnmanagedType.Interface)] out Vector ZAxis);

  /// <summary>Method that sets the coordinate system.</summary>
  /// <param name="Origin">
  ///     <summary>Input that specifies the origin of the coordinate system.</summary>
  /// </param>
  /// <param name="XAxis">
  ///     <summary>Input that specifies the x-axis of the coordinate system.</summary>
  /// </param>
  /// <param name="YAxis">
  ///     <summary>Input that specifies the y-axis of the coordinate system.</summary>
  /// </param>
  /// <returns />
  [DispId(83951364)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetCoordinateSystem([MarshalAs(UnmanagedType.Interface), In] Point Origin, [MarshalAs(UnmanagedType.Interface), In] Vector XAxis, [MarshalAs(UnmanagedType.Interface), In] Vector YAxis);

  /// <summary>Sets the plane about which the base part will be mirrored to create the derived part.</summary>
  [DispId(83951366)]
  DerivedPartMirrorPlaneEnum MirrorPlane { [DispId(83951366), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(83951366), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
