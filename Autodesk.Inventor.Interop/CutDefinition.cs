// Decompiled with JetBrains decompiler
// Type: Inventor.CutDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The CutDefinition object represents all of the information that defines a cut feature.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("3B809336-2821-4E36-B2A1-31B987537E57")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[DefaultMember("Type")]
[ComImport]
public interface CutDefinition
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns whether this cut feature goes across bends or not.</summary>
  [DispId(151010305)]
  bool CutAcrossBends { [DispId(151010305), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the PartFeatureExtent object that defines how the extent of the feature is defined.</summary>
  [DispId(151010306)]
  PartFeatureExtent Extent { [DispId(151010306), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns an enum value indicating how the extent of the feature is defined.</summary>
  [DispId(151010307)]
  PartFeatureExtentEnum ExtentType { [DispId(151010307), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent CutFeature object of this CutDefinition object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  CutFeature Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the Profile object that defines the shape of the cut.</summary>
  [DispId(151010308)]
  Profile Profile { [DispId(151010308), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(151010308), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that changes the cut to cut across bends.</summary>
  /// <param name="Distance">
  ///     <summary>Input Variant that defines the depth of the cut. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(151010309)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetCutAcrossBendsExtent([MarshalAs(UnmanagedType.Struct), In] object Distance);

  /// <summary>Method that changes the extent to be a 'to' extent.</summary>
  /// <param name="ToFace">
  ///     <summary>Input Object that defines the 'to face'. This can be either a face or work plane. The same limitations for the 'to' face that exist when creating a cut feature interactively through the command exist when using the API to create a cut feature.</summary>
  /// </param>
  /// <param name="ExtendToFace">
  ///     <summary>Input Boolean that defines whether the 'to face' should be extended to contain the extents of the profile.</summary>
  /// </param>
  /// <returns />
  [DispId(151010313)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToExtent([MarshalAs(UnmanagedType.IDispatch), In] object ToFace, [In] bool ExtendToFace);

  /// <summary>Method that changes the extent to be a 'to next' extent.</summary>
  /// <param name="Direction">
  ///     <summary>Input PartFeatureExtentDirectionEnum value to indicate which side of the sketch the cut should be. kPositiveExtentDirection and kNegativeExtentDirection are valid values. The value kPositiveExtentDirection defines the cut direction to be in the same direction as the normal of the sketch plane.</summary>
  /// </param>
  /// <returns />
  [DispId(151010314)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetToNextExtent([In] PartFeatureExtentDirectionEnum Direction);

  /// <summary>Method that changes the extent to be a 'to next' extent.</summary>
  /// <param name="Direction">
  ///     <summary>Input PartFeatureExtentDirectionEnum value to indicate which side of the sketch the cut should be. The value kPositiveExtentDirection defines the cut direction to be in the same direction as the normal of the sketch plane.</summary>
  /// </param>
  /// <returns />
  [DispId(151010312)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetThroughAllExtent([In] PartFeatureExtentDirectionEnum Direction);

  /// <summary>Method that changes the extent to be a 'from to' extent.</summary>
  /// <param name="FromFace">
  ///     <summary>Input Object that defines the 'from face'. This can be either a face or work plane. The same limitations for the 'from' face that exist when creating a cut feature interactively through the command exist when using the API to create a cut feature.</summary>
  /// </param>
  /// <param name="ExtendFromFace">
  ///     <summary>Input Boolean that defines whether the 'from face' should be extended to contain the extents of the profile.</summary>
  /// </param>
  /// <param name="ToFace">
  ///     <summary>Input Object that defines the 'to face'. This can be either a face or work plane. The same limitations for the 'to' plane that exist when creating a cut feature interactively through the command exist when using the API to create a cut feature.</summary>
  /// </param>
  /// <param name="ExtendToFace">
  ///     <summary>Input Boolean that defines whether the 'to face' should be extended to contain the extents of the profile.</summary>
  /// </param>
  /// <returns />
  [DispId(151010311)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetFromToExtent([MarshalAs(UnmanagedType.IDispatch), In] object FromFace, [In] bool ExtendFromFace, [MarshalAs(UnmanagedType.IDispatch), In] object ToFace, [In] bool ExtendToFace);

  /// <summary>Method that changes the extent to be a distance extent.</summary>
  /// <param name="Distance">
  ///     <summary>Input Variant that defines the depth of the cut. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="Direction">
  ///     <summary>Input PartFeatureExtentDirectionEnum value to indicate which side of the sketch the cut should be. The value kPositiveExtentDirection defines the cut direction to be in the same direction as the normal of the sketch plane.</summary>
  /// </param>
  /// <returns />
  [DispId(151010310)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetDistanceExtent([MarshalAs(UnmanagedType.Struct), In] object Distance, [In] PartFeatureExtentDirectionEnum Direction);

  /// <summary>Read-write property that gets and sets whether the side faces of this cut feature are perpendicular to the top/bottom faces of the flat.&amp;nbsp;This simulates most manufacturing processes where the cut is made perpendicular to the sheet stock.</summary>
  [DispId(151010315)]
  bool CutNormalToFlat { [DispId(151010315), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(151010315), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
}
