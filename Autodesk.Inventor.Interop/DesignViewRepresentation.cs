// Decompiled with JetBrains decompiler
// Type: Inventor.DesignViewRepresentation
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The DesignViewRepresentation object represents a design view representation in the assembly.</summary>
[Guid("4E1C27BA-D992-411F-9DE2-BD630285E4B3")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface DesignViewRepresentation
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent RepresentationsManager object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  RepresentationsManager Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the name of the DesignViewRepresentation.&amp;nbsp;The name must be unique with respect to all other DesignViewRepresentation objects in the document, or an error will occur. Setting this property returns an error if the DesignViewType is kMasterDesignVi.</summary>
  [DispId(100679425)]
  string Name { [DispId(100679425), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(100679425), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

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

  /// <summary>Property that returns the design view representation type. This can return kPrimaryDesignViewType, kPrivateDesignViewType, kPublicDesignViewType and kTransientDesignViewType.</summary>
  [DispId(100679426)]
  DesignViewTypeEnum DesignViewType { [DispId(100679426), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that activates the design view representation.</summary>
  /// <returns />
  [DispId(100679427)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Activate();

  /// <summary>Method that creates a copy of the DesignViewRepresentation. The new created DesignViewRepresentation is returned.</summary>
  /// <param name="NewName">
  ///     <summary>Optional input string that specifies the name of the design view representation to create. If not specified, Inventor assigns a name to the representation.</summary>
  /// </param>
  /// <returns />
  [DispId(100679428)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DesignViewRepresentation Copy([MarshalAs(UnmanagedType.BStr), In] string NewName = "");

  /// <summary>Method that deletes the DesignViewRepresentation. The method returns an error if the DesignViewType is kMasterDesignViewType.</summary>
  /// <returns />
  [DispId(100679429)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Gets and sets whether this design view representation is locked.&amp;nbsp;If a representation is locked, changes made to it will not be saved to the document.&amp;nbsp;Setting this property will fail if the DesignViewType is kMasterDesignViewType or kPrivateDesignViewType.</summary>
  [DispId(100679430)]
  bool Locked { [DispId(100679430), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100679430), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that makes all components invisible in this representation.</summary>
  /// <returns />
  [DispId(100679431)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void HideAll();

  /// <summary>Method that makes all components visible in this representation.</summary>
  /// <returns />
  [DispId(100679432)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ShowAll();

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(100679433)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RemoveColorOverrides();

  /// <summary>Property that returns the design view representation information as a String containing XML formatted data. This is applicable for assembly documents only. For more information on the XML format see More XML Design View Info...</summary>
  [DispId(100679434)]
  string DesignViewInfo { [DispId(100679434), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(100679435)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  LevelOfDetailRepresentation CopyToLevelOfDetail([MarshalAs(UnmanagedType.BStr), In] string NewName = "");

  /// <summary>Method that sets the visibility of a collection of occurrences.&amp;nbsp;If occurrences within a subassembly are specified and the owning subassembly occurrence is associative to a design view representation, the associativity will be turned off.</summary>
  /// <param name="Occurrences">
  ///     <summary>Input ObjectCollection that contains the ComponentOccurrence objects to set the visibility on.  The collection can contain both top-level occurrences and those in subassemblies (ComponentOccurrenceProxy objects).</summary>
  /// </param>
  /// <param name="Visible">
  ///     <summary>Input Boolean that indicates if the set of occurrences should have the visibility turned off or on.  A value of True indicates that their visibility will be turned on.</summary>
  /// </param>
  /// <returns />
  [DispId(100679436)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetVisibilityOfOccurrences([MarshalAs(UnmanagedType.Interface), In] ObjectCollection Occurrences, [In] bool Visible);

  /// <summary>Resets all components to their default appearance.</summary>
  /// <returns />
  [DispId(100679437)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RemoveAppearanceOverrides();

  /// <summary>Gets and sets weather the design view representations camera is saved automatically.</summary>
  [DispId(100679438)]
  bool AutoSaveCamera { [DispId(100679438), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100679438), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that saves the camera of the active view to the design view.</summary>
  /// <returns />
  [DispId(100679439)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SaveCurrentCamera();

  /// <summary>Method that changes the camera of the active view to the camera stored with the design view.</summary>
  /// <returns />
  [DispId(100679440)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RestoreCamera();

  /// <summary>Gets and sets the design view representations model annotation scale.</summary>
  [DispId(100679441)]
  double ModelAnnotationScale { [DispId(100679441), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100679441), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the camera associated with this design view.</summary>
  [DispId(100679442)]
  Camera Camera { [DispId(100679442), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(100679442), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Sets a section view in the design view.</summary>
  /// <param name="SectionViewType">
  ///     <summary>Input SectionViewTypeEnum that specifies the section view type you want to set.</summary>
  /// </param>
  /// <param name="FirstSectionPlane">
  ///     <summary>Optinoal input a Plane object that specifies the first section plane for quarter or three quarter section view and the section plane for the half section view. The normal of the section plane defines the section direction.</summary>
  /// </param>
  /// <param name="SecondSectionPlane">
  ///     <summary>Optinoal input a Plane object that specifies the second section plane for quarter or three quarter section view. The normal of the section plane defines the section direction. If the SectionViewType is not equal to the kQuarterSectionViewType or kThreeQuarterSectionViewType this argument will be ignored.</summary>
  /// </param>
  /// <returns />
  [DispId(100679443)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetSectionView(
    [In] SectionViewTypeEnum SectionViewType,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object FirstSectionPlane,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object SecondSectionPlane);

  /// <summary>Gets the current section view info in the design view.</summary>
  /// <param name="SectionViewType">
  ///     <summary>Output SectionViewTypeEnum that indicates the current section view type.</summary>
  /// </param>
  /// <param name="FirstSectionPlane">
  ///     <summary>Output a Plane object that indicates the first section plane for quarter or three quarter section view and the section plane for the half section view. The normal of the section plane indicates the section direction. This returns Nothing if the SectionViewType is equal to kNoSectionViewType.</summary>
  /// </param>
  /// <param name="SecondSectionPlane">
  ///     <summary>Output a Plane object that indicates the second section plane for quarter or three quarter section view. The normal of the section plane indicates the section direction. This returns Nothing if the SectionViewType is not equal to kQuarterSectionViewType or kThreeQuarterSectionViewType.</summary>
  /// </param>
  /// <returns />
  [DispId(100679444)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetSectionViewInfo(
    out SectionViewTypeEnum SectionViewType,
    [MarshalAs(UnmanagedType.Interface)] out Plane FirstSectionPlane,
    [MarshalAs(UnmanagedType.Interface)] out Plane SecondSectionPlane);

  /// <summary>Gets and sets the design view representations model annotation scale mode.</summary>
  [DispId(100679445)]
  bool ModelAnnotationAutoScale { [DispId(100679445), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100679445), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether this design view representation is published.</summary>
  [DispId(100679446)]
  bool Publish { [DispId(100679446), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100679446), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Create a new ModelState based on the visibility of components as defined by the design view. The new created ModelState is returned.</summary>
  /// <param name="NewName">
  ///     <summary>Optional input string that specifies the name of the model state to create.  If not specified, Inventor assigns a name to the mode state.  If specified, the name must be unique with respect to the other model states in the document</summary>
  /// </param>
  /// <returns />
  [DispId(100679447)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ModelState CopyComponentVisibilityToSuppression([MarshalAs(UnmanagedType.BStr), In] string NewName = "");

  /// <summary>Method that sets the visibility of all content center components.</summary>
  /// <param name="Visible">
  ///     <summary>Input Boolean value that specifies whether all the content center components are visible or not.</summary>
  /// </param>
  /// <returns />
  [DispId(100679448)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetAllContentCenterComponentsVisibility([In] bool Visible);

  /// <summary>Gets and sets whether section view in this design view is suppressed or not. Set this to True will suppress the section view in this design view. The GetSectionViewInfo can be used to determine whether there is a section view or not.</summary>
  [DispId(100679449)]
  bool IsSectionViewSuppressed { [DispId(100679449), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100679449), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
}
