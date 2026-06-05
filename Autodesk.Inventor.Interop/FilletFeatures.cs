// Decompiled with JetBrains decompiler
// Type: Inventor.FilletFeatures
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

/// <summary>The FilletFeatures collection object provides access to all of the objects in a component definition and provides methods to create additional FilletFeature objects.</summary>
[Guid("94ABF5D8-E979-494E-84D3-883672074BD4")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface FilletFeatures : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  FilletFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new constant radius fillet where all fillets have the same radius. For more complex fillet features, the Add method of the FilletFeatures collection can be used.</summary>
  /// <param name="Edges">
  ///     <summary>Input object that contains the edges to be filleted.</summary>
  /// </param>
  /// <param name="Radius">
  ///     <summary>Input Variant that defines the radius of the fillet. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current distance units of the document.</summary>
  /// </param>
  /// <param name="AllFillets">
  ///     <summary>Optional input Boolean that specifies if all concave edges of the body are to be considered part of this edge set. True indicates all concave edges will be filleted. The default is False.</summary>
  /// </param>
  /// <param name="AllRounds">
  ///     <summary>Optional input Boolean that specifies if all convex edges of the body are to be considered part of this edge set. True indicates all convex edges will be filleted. The default is False.</summary>
  /// </param>
  /// <param name="AutomaticEdgeChain">
  ///     <summary>Optional input Boolean that defines if automatic edge chaining along tangentially connected edges should be performed. The default is True.</summary>
  /// </param>
  /// <param name="RollAlongSharpEdges">
  ///     <summary>Optional input Boolean that sets the solution method for fillets when the specified radius would cause adjacent faces to be extended. When True, the radius will be varied when necessary to preserve the edges of adjacent faces. When False, a constant radius will be maintained and adjacent faces extended as needed. The default is False.</summary>
  /// </param>
  /// <param name="RollingBallWherePossible">
  ///     <summary>Optional input Boolean that sets the corner style for the fillet. When True, the fillet will be defined as if a ball had been rolled along the edge and around the corners. When False, a continuous tangent transition between fillets in sharp corners is created. The default is True.</summary>
  /// </param>
  /// <param name="PreserveAllFeatures">
  ///     <summary>Optional input Boolean that specifies if all features that intersect with the fillet are checked and their intersections calculated during the fillet operation. If False, only the edges that are part of the fillet operation are calculated during the operation. The default is False.</summary>
  /// </param>
  /// <returns />
  [DispId(83911939)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FilletFeature AddSimple(
    [MarshalAs(UnmanagedType.Interface), In] EdgeCollection Edges,
    [MarshalAs(UnmanagedType.Struct), In] object Radius,
    [In] bool AllFillets = false,
    [In] bool AllRounds = false,
    [In] bool AutomaticEdgeChain = true,
    [In] bool RollAlongSharpEdges = false,
    [In] bool RollingBallWherePossible = true,
    [In] bool PreserveAllFeatures = false);

  /// <summary>Method that creates a new FilletFeature. This method may be used to create fillet features of constant radius, variable radius or a combination of constant and variable radius. Setbacks may also be specified. The new FilletFeature is returned.</summary>
  /// <param name="FilletDefinition">
  ///     <summary>Input object that defines the input definition for the fillet feature. The object defines the edges, radii, and setbacks.</summary>
  /// </param>
  /// <param name="AutomaticEdgeChain">
  ///     <summary>Optional input Boolean that defines if automatic edge chaining along tangentially connected edges should be performed. The default is True.</summary>
  /// </param>
  /// <param name="SmoothRadiusTransition">
  ///     <summary>Optional input Boolean that applies only to variable radius fillets and defines whether the transition between different radii is to be smooth. For a smooth transition there is a gradual blending transition between the defined radius points and the transitions are tangent. Without a smooth transition, a linear transition is used between radius points. The default is True for a smooth transition.</summary>
  /// </param>
  /// <param name="RollAlongSharpEdges">
  ///     <summary>Optional input Boolean that sets the solution method for fillets when the specified radius would cause adjacent faces to be extended. When True, the radius will be varied when necessary to preserve the edges of adjacent faces. When False, a constant radius will be maintained and adjacent faces extended as needed. The default is False.</summary>
  /// </param>
  /// <param name="RollingBallWherePossible">
  ///     <summary>Optional input Boolean that sets the corner style for the fillet. When True, the fillet will be defined as if a ball had been rolled along the edge and around the corners. When False, a continuous tangent transition between fillets in sharp corners is created. The default is True.</summary>
  /// </param>
  /// <param name="PreserveAllFeatures">
  ///     <summary>Optional input Boolean that specifies if all features that intersect with the fillet are checked and their intersections calculated during the fillet operation. If False, only the edges that are part of the fillet operation are calculated during the operation. The default is False.</summary>
  /// </param>
  /// <returns />
  [DispId(83911937)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FilletFeature Add(
    [MarshalAs(UnmanagedType.Interface), In] FilletDefinition FilletDefinition,
    [In] bool AutomaticEdgeChain = true,
    [In] bool SmoothRadiusTransition = true,
    [In] bool RollAlongSharpEdges = false,
    [In] bool RollingBallWherePossible = true,
    [In] bool PreserveAllFeatures = false);

  /// <summary>Method that creates a new FilletDefinition object. The object returned by this method is used to define the inputs for a fillet feature and is provided as the argument to the Add method of the FilletFeatures collection.</summary>
  /// <returns />
  [DispId(83911938)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FilletDefinition CreateFilletDefinition();
}
