// Decompiled with JetBrains decompiler
// Type: Inventor.UnwrapDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>UnwrapDefinition Object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("95E4A10F-0335-4C06-8B61-065A485AE9C8")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface UnwrapDefinition
{
  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  UnwrapFeature Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write Property that gets and sets whether or not to use all tangentially connected faces. A value of True indicates that automatic face chaining of tangentially connected faces should be performed.</summary>
  [DispId(84076801)]
  bool AutomaticFaceChain { [DispId(84076801), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84076801), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets whether merge the result body or not.</summary>
  [DispId(84076806)]
  bool MergeResultBody { [DispId(84076806), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84076806), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the faces to unwrap.</summary>
  [DispId(84076803)]
  FaceCollection InputFaces { [DispId(84076803), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84076803), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets an EdgeCollection that specifies a set of consecutive edges to become a single colinear segment in the result. The edges should be from the faces in the Faces property and only outer edges that enclose the faces are valid.</summary>
  [DispId(84076804)]
  EdgeCollection LinearResult { [DispId(84076804), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84076804), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets an EdgeCollection that specifies a set of consecutive planar edges to remain undeformed.</summary>
  [DispId(84076805)]
  EdgeCollection RigidResult { [DispId(84076805), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84076805), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets alignment of the deformed result.</summary>
  [DispId(84076807)]
  UnwrapResultAlignmentEnum ResultAlignment { [DispId(84076807), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84076807), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the vertex as origin.</summary>
  [DispId(84076808)]
  Vertex Origin { [DispId(84076808), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84076808), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Method that creates a copy of this UnwrapDefinition object.&amp;nbsp;The new UnwrapDefinition object is independent of any feature.&amp;nbsp;It can edited and used as input to edit an existing feature or to create a new unwrap feature.
  /// One typical use of this method is when you need to make several changes to an existing unwrap feature.&amp;nbsp;If you edit the UnwrapDefinition object associated with the unwrap feature, the feature will recompute after each edit.&amp;nbsp;It’s more efficient to make a copy, edit the copy, and then assign the copy to the feature.&amp;nbsp;This will result in a single recompute.&amp;nbsp;
  /// The UnwrapFeatures.CreateDefinition method can also be used to create an independent UnwrapDefinition object.&amp;nbsp;The difference is that one created with the Copy method will have the same initial values as the object is was copied from.&amp;nbsp;One that’s created with the CreateDefinition method will be initialized to predefined default values.</summary>
  /// <returns />
  [DispId(84076802)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  UnwrapDefinition Copy();
}
