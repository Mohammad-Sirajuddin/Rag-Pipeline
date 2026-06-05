// Decompiled with JetBrains decompiler
// Type: Inventor.RuledSurfaceFeatures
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

/// <summary>Part RuledSurfaceFeatures Collection Object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("721CC25E-D96C-4E25-BED5-04EF710574B4")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface RuledSurfaceFeatures : IEnumerable
{
  /// <summary>Method that creates a new RuledSurfaceFeature Object.</summary>
  /// <param name="Definition">
  ///     <summary>Input RuledSurfaceDefinition object that defines the ruled surface feature you want to create. An RuledSurfaceDefinition object can be created using the RuledSurfaceFeatures.CreateDefinition method. It can also be obtained from an existing RuledSurfaceFeature object.</summary>
  /// </param>
  /// <returns />
  [DispId(84050689)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RuledSurfaceFeature Add([MarshalAs(UnmanagedType.Interface), In] RuledSurfaceDefinition Definition);

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that creates a new RuledSurfaceDefinition Object.</summary>
  /// <param name="RuledSurfaceType">
  ///     <summary>Input RuledSurfaceTypeEnum to specify the type of the ruled surface.</summary>
  /// </param>
  /// <param name="GeneratrixCurves">
  ///     <summary>Input RuledSurfaceEdgeFacePairs object or Path containing the 2D or 3D sketch entities base on which to create the ruled surface. If the RuledSurfaceType is specified as  kNormalRuledSurfaceType or kTangentRuledSurfaceType this property should be a RuledSurfaceEdgeFacePairs object including Edge objects which are connected end-to-end with each other. If the RuledSurfaceType is specified as  kSweepRuledSurfaceType this property can either be a RuledSurfaceEdgeFacePairs object including Edge objects which are connected end-to-end with each other or an Path object  including 2D or 3D sketch curves.</summary>
  /// </param>
  /// <param name="Distance">
  ///     <summary>Input Variant that defines the length of the ruled surface.  This can be either a numeric value or a string.  A parameter for this value will be created and the supplied string or value is assigned to the parameter.  If a value is input, the units are centimeters.  If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="Vector">
  ///                 <summary>Optional input object that defines the extend direction of ruled surface. This is required if the RuledSurfaceType is specified as kSweepRuledSurfaceType, otherwise this argument is ignored.
  /// Valid inputs are Edge, Face, WorkAxis, WorkPlane, SketchLine,  and SketchLine3D .</summary>
  ///             </param>
  /// <returns />
  [DispId(84050690)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RuledSurfaceDefinition CreateDefinition(
    [In] RuledSurfaceTypeEnum RuledSurfaceType,
    [MarshalAs(UnmanagedType.IDispatch), In] object GeneratrixCurves,
    [MarshalAs(UnmanagedType.Struct), In] object Distance,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Vector);

  /// <summary>Method that creates a new RuledSurfaceEdgeFacePairs object.</summary>
  /// <returns />
  [DispId(84050691)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RuledSurfaceEdgeFacePairs CreateRuledSurfaceEdgeFacePairs();

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  RuledSurfaceFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
