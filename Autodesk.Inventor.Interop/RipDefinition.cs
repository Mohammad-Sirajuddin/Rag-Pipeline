// Decompiled with JetBrains decompiler
// Type: Inventor.RipDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The RipDefinition object represents all of the information that defines a rip feature. The RipDefinition object is used in two ways. First it is used as input when creating a rip feature. Second it is used to query and edit existing rip features.</summary>
[Guid("453A1005-42C9-469C-847E-CEA7D550751B")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface RipDefinition
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent rip definition feature.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  RipFeature Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the face that the rip is defined along.</summary>
  [DispId(151022593)]
  Face RipFace { [DispId(151022593), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(151022593), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that returns the method used to define the type of rip. The valid values for this property are kSinglePointRipType, kPointToPointRipType, and kFaceExtentsRipType.</summary>
  [DispId(151022594)]
  RipTypeEnum RipType { [DispId(151022594), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the RipTypeDefinition object that defines the type of rip.</summary>
  [DispId(151022595)]
  object RipTypeDefinition { [DispId(151022595), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that sets the RipDefinition so that it defines a single point rip.</summary>
  /// <param name="RipFace">
  ///     <summary>The face that the rip is defined along. This must be a face this is valid for defining a rip extent. For example a face along the edge of the part where the thickness of the part is represented is not valid as input.</summary>
  /// </param>
  /// <param name="Point">
  ///     <summary>The point that defines the location of the rip. Valid input includes Vertex, WorkPoint, SketchPoint, and SketchPoint3D objects.</summary>
  /// </param>
  /// <param name="GapSize">
  ///     <summary>Variant that defines the width of the gap. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="GapSide">
  ///     <summary>Input PartFeatureExtentDirectionEnum value to indicate the position of the gap. Valid values are kPositiveExtentDirection, kNegativeExtentDirection, and kSymmetricExtentDirection. kPositiveExtentDirection indicates that the material will be removed from the right from the perspective of the rip point where 'up' is along the normal of the rip face and you're looking towards the other edge of the face where the rip will end.</summary>
  /// </param>
  /// <returns />
  [DispId(151022596)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetSinglePointRipType(
    [MarshalAs(UnmanagedType.Interface), In] Face RipFace,
    [MarshalAs(UnmanagedType.IDispatch), In] object Point,
    [MarshalAs(UnmanagedType.Struct), In] object GapSize,
    [In] PartFeatureExtentDirectionEnum GapSide);

  /// <summary>Method that sets the RipDefinition so that it defines a point to point rip.</summary>
  /// <param name="RipFace">
  ///     <summary>The face that the rip is defined along. This must be a face this is valid for defining a rip extent. For example a face along the edge of the part where the thickness of the part is represented is not valid as input.</summary>
  /// </param>
  /// <param name="PointOne">
  ///     <summary>Point that defines the location of the first rip point. Valid input includes Vertex, WorkPoint, SketchPoint, and SketchPoint3D objects.</summary>
  /// </param>
  /// <param name="PointTwo">
  ///     <summary>Point that defines the location of the second rip point. Valid input includes Vertex, WorkPoint, SketchPoint, and SketchPoint3D objects.</summary>
  /// </param>
  /// <param name="GapSize">
  ///     <summary>Variant that defines the width of the gap. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="GapSide">
  ///     <summary>Input PartFeatureExtentDirectionEnum value to indicate the position of the gap. Valid values are kPositiveExtentDirection, kNegativeExtentDirection, and kSymmetricExtentDirection. kPositiveExtentDirection indicates that the material will be removed from the right from the perspective of the first rip point where 'up' is along the normal of the rip face and you're looking towards the second rip point.</summary>
  /// </param>
  /// <returns />
  [DispId(151022597)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetPointToPointRipType(
    [MarshalAs(UnmanagedType.Interface), In] Face RipFace,
    [MarshalAs(UnmanagedType.IDispatch), In] object PointOne,
    [MarshalAs(UnmanagedType.IDispatch), In] object PointTwo,
    [MarshalAs(UnmanagedType.Struct), In] object GapSize,
    [In] PartFeatureExtentDirectionEnum GapSide);

  /// <summary>Method that sets the RipDefinition so that it defines a rip that uses the entire rip face to determine the extent of the rip.</summary>
  /// <param name="RipFace">
  ///     <summary>The face that defines the extent of the rip. This must be a face this is valid for defining a rip extent. For example a face along the edge of the part where the thickness of the part is represented is not valid as input.</summary>
  /// </param>
  /// <returns />
  [DispId(151022598)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetFaceExtentsRipType([MarshalAs(UnmanagedType.Interface), In] Face RipFace);

  /// <summary>Method that creates a copy of this RipDefinition object. The new RipDefinition object is independent of any feature. It can be edited and used as input to edit an existing feature or to create a new rip feature.</summary>
  /// <returns />
  [DispId(151022599)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RipDefinition Copy();
}
