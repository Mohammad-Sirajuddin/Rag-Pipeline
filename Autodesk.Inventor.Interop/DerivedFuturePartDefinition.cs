// Decompiled with JetBrains decompiler
// Type: Inventor.DerivedFuturePartDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The DerivedFuturePartDefinition object is used to describe which entities within a future part will be used during the creation of the DerivedFuturePartComponent.  It is also used when querying and editing an existing derived future part.  When a DerivedFuturePartDefinition is initially created it is set so all available entities will be included in the derived part. Note: DerivedFuturePartDefinition object will become invalid after it has been set in the DerivedFuturePartComponent object i.e; all the properties will return failure.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("3A6CBA65-5300-4F62-BEB6-4C37C22E10E6")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface DerivedFuturePartDefinition
{
  /// <summary>Read-only property returning kDerivedFuturePartDefinitionObject indicating the type of object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Read-write property that gets and sets the name of the active Design View Representation for the derived part.&amp;nbsp;An empty string indicates the Master design view is used.&amp;nbsp;The IsAssociativeDesignView property indicates if an associate link to the design view is created or not.</summary>
  [DispId(84064257)]
  string ActiveDesignViewRepresentation { [DispId(84064257), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(84064257), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Method that causes all entities within the derived part descriptor to be set to kDerivedExcludeAll.
  /// 
  /// This method excludes all solids, surfaces, sketches, 3d sketches, sketch blocks, sketch block definitions, workfeatures, parameters and iMate definitions.</summary>
  /// <returns />
  [DispId(84064258)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ExcludeAll();

  /// <summary>Read-only property that gets the full filename of the derived document.</summary>
  [DispId(84064259)]
  string FullFileName { [DispId(84064259), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Method that causes all entities within the derived part descriptor to be set to kDerivedIncludeAll.
  /// 
  /// This method includes all solids, surfaces, sketches, 3d sketches, sketch blocks, sketch block definitions, workfeatures, parameters and iMate definitions.</summary>
  /// <returns />
  [DispId(84064260)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void IncludeAll();

  /// <summary>Read-write property that defines whether all solids are included in the derived part.&amp;nbsp;Valid input for this property is kDerivedIncludeAll, kDerivedExcludeAll, and kDerivedIndividualDefined.&amp;nbsp;If set to kDerivedIncludeAll, all solids will be included.&amp;nbsp;If set to kDerivedExcludeAll, no solids will be included.&amp;nbsp;If set to kDerivedIndividualDefined, then the inclusion state of each solid is defined by the solid itself.&amp;nbsp;The available solids are accessed using the Solids property of the DerivedPartDefinition object.</summary>
  [DispId(84064261)]
  DerivedComponentOptionEnum IncludeAllSolids { [DispId(84064261), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84064261), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that defines whether all surfaces are included in the derived part.&amp;nbsp;Valid input for this property is kDerivedIncludeAll, kDerivedExcludeAll, and kDerivedIndividualDefined.&amp;nbsp;If set to kDerivedIncludeAll, all surfaces will be included.&amp;nbsp;If set to kDerivedExcludeAll, no surfaces will be imported.&amp;nbsp;If set to kDerivedIndividualDefined, then the inclusion state of each surface is defined by the surface itself.&amp;nbsp;The available surfaces are accessed using the Surfaces property of the DerivedPartDefinition object.</summary>
  [DispId(84064262)]
  DerivedComponentOptionEnum IncludeAllSurfaces { [DispId(84064262), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(84064262), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets if there is an associative link to the specified design view.&amp;nbsp;When creating a new derived part, setting this property to True (which is the default) will create a derivation that is associative to the design view.&amp;nbsp;This can only be set to True when a design view other than the master design view is specified.</summary>
  [DispId(84064263)]
  bool IsAssociativeDesignView { [DispId(84064263), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84064263), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-only property that gets the collection of solids available in the selected part along with the inclusion option for each solid.</summary>
  [DispId(84064264)]
  DerivedPartEntities Solids { [DispId(84064264), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that gets the collection of surfaces available in the selected part along with the inclusion option for each surface.</summary>
  [DispId(84064265)]
  DerivedPartEntities Surfaces { [DispId(84064265), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
