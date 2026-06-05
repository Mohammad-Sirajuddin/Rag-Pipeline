// Decompiled with JetBrains decompiler
// Type: Inventor.UnwrapFeatures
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

/// <summary>Part Unwrap Features Collection Object.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("FACF4224-09C8-4856-A2B8-6EAA1BFCB5CA")]
[ComImport]
public interface UnwrapFeatures : IEnumerable
{
  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  UnwrapFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new Unwrap feature.&amp;nbsp;The newly created UnwrapFeature object is returned.</summary>
  /// <param name="Definition">
  ///     <summary>Input UnwrapDefinition object that defins the unwrap feature you want to create.An UnwrapDefinition object can be created using the UnwrapFeatures.CreateDefinition method. It can also be obtained from an existing UnwrapFeature object.</summary>
  /// </param>
  /// <returns />
  [DispId(84076033)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  UnwrapFeature Add([MarshalAs(UnmanagedType.Interface), In] UnwrapDefinition Definition);

  /// <summary>Method that creates a new UnwrapDefinition object.&amp;nbsp;The object created does not represent a Unwrap feature but instead is a representation of the information that defines a Unwrap feature.&amp;nbsp;You can use this object as input to the UnwrapFeatures.Add method to create the actual feature.</summary>
  /// <param name="Faces">
  ///     <summary>Input FaceCollection object that specifies the faces to Unwrap. The faces should be from the same body, otherwise an error would occur.</summary>
  /// </param>
  /// <param name="pOrigin">
  ///     <summary>Optional input a Vertex object that specifies the origin.</summary>
  /// </param>
  /// <param name="Align">
  ///     <summary>Optional input UnwrapResultAlignmentEnum that specifies the alignment of the deformed result. This defaults to kOriginAlignment if it is not specified.</summary>
  /// </param>
  /// <param name="LinearResult">
  ///                 <summary>Optional input EdgeCollection that specifies a set of consecutive edges to become a single colinear segment in the result.
  /// The edges should be from the faces in the InputFaces property and only outer edges that enclose the faces are valid.</summary>
  ///             </param>
  /// <param name="RigidResult">
  ///                 <summary>Optional input EdgeCollection that specifies a set of
  /// consecutive planar edges to remain rigid in the result. The edges should be from the faces in the InputFaces property and only outer edges that enclose the faces are valid.</summary>
  ///             </param>
  /// <param name="AutomaticFaceChain">
  ///     <summary>Optional input Boolean that defines if automatic face chaining along tangentially connected faces should be performed. The default value is True.</summary>
  /// </param>
  /// <param name="MergeResultBody">
  ///     <summary>Optional input Boolean that defines if merge result body or not. The default value is True.</summary>
  /// </param>
  /// <returns />
  [DispId(84076034)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  UnwrapDefinition CreateDefinition(
    [MarshalAs(UnmanagedType.Interface), In] FaceCollection Faces,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object pOrigin,
    [In] UnwrapResultAlignmentEnum Align = UnwrapResultAlignmentEnum.kOriginAlignment,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object LinearResult,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object RigidResult,
    [In] bool AutomaticFaceChain = true,
    [In] bool MergeResultBody = true);
}
