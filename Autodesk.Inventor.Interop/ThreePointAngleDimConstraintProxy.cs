// Decompiled with JetBrains decompiler
// Type: Inventor.ThreePointAngleDimConstraintProxy
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>This is an assembly-context proxy object derived from its native definition-context object.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("C7A68CF9-14FA-11D6-8E01-0010B541CAA8")]
[ComImport]
public interface ThreePointAngleDimConstraintProxy
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent sketch of the object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  Sketch Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the position of the dimension text.</summary>
  [DispId(83907841)]
  Point2d TextPoint { [DispId(83907841), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(83907841), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets whether this dimension constraint is driving the geometry or the geometry is defining the value associated with the constraint.</summary>
  [DispId(83907842)]
  bool Driven { [DispId(83907842), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83907842), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the parameter associated with this dimension constraint. If the Driven property of the constraint is True, this will return a ReferenceParameter object. Otherwise it will return a ModelParameter object.</summary>
  [DispId(83907843)]
  Parameter Parameter { [DispId(83907843), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that deletes the constraint.</summary>
  /// <returns />
  [DispId(83907844)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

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

  [DispId(83907845)]
  double _DisplayValue { [DispId(83907845), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83907845), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(83907846)]
  bool Visible { [DispId(83907846), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83907846), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the center of the dimension line.</summary>
  [DispId(83907847)]
  Point2d DimensionCenterPoint { [DispId(83907847), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the anchor points of dimension.</summary>
  [DispId(83907848)]
  ObjectCollection AnchorPoints { [DispId(83907848), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the first sketch point being constrained.</summary>
  [DispId(83906305)]
  SketchPoint PointOne { [DispId(83906305), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the second sketch point being constrained.</summary>
  [DispId(83906306)]
  SketchPoint PointTwo { [DispId(83906306), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the third sketch point being constrained.</summary>
  [DispId(83906307)]
  SketchPoint PointThree { [DispId(83906307), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the object in the context of the definition instead of the containing assembly.</summary>
  [DispId(67114033)]
  ThreePointAngleDimConstraint NativeObject { [DispId(67114033), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ComponentOccurrence that the native object is being referenced through. The returned occurrence is the containing occurrence.</summary>
  [DispId(67114035)]
  ComponentOccurrence ContainingOccurrence { [DispId(67114035), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
