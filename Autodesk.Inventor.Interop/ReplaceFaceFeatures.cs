// Decompiled with JetBrains decompiler
// Type: Inventor.ReplaceFaceFeatures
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

/// <summary>The ReplaceFaceFeatures collection object represents a collection of objects.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("3CBD2849-0258-4583-9CE0-578A71CB7483")]
[ComImport]
public interface ReplaceFaceFeatures : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  ReplaceFaceFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new ReplaceFaceFeature. The newly created ReplaceFaceFeature is returned.</summary>
  /// <param name="Definition">
  ///     <summary>Input ReplaceFaceDefinition object created using the CreateDefinition method.</summary>
  /// </param>
  /// <returns />
  [DispId(83954945)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ReplaceFaceFeature Add([MarshalAs(UnmanagedType.Interface), In] ReplaceFaceDefinition Definition);

  /// <summary>Method that creates a ReplaceFaceDefinition.</summary>
  /// <param name="ExistingFaces">
  ///                 <summary>Input FaceCollection object that specifies the faces that will be replaced. The faces must be part of a solid SurfaceBody and must all belong to the same SurfaceBody.
  /// 
  /// All faces to be replaced need to be specified. All of the input faces must belong to the same SurfaceBody. The TangentiallyConnectedFaces method of the Face object can be useful in finding the set of faces.</summary>
  ///             </param>
  /// <param name="NewFaces">
  ///     <summary>Input ObjectCollection object that specifies the new faces.  The new faces can be work planes or Face objects, the Face objects can be from multiple SurfaceBody objects</summary>
  /// </param>
  /// <returns />
  [DispId(83954946)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ReplaceFaceDefinition CreateDefinition([MarshalAs(UnmanagedType.Interface), In] FaceCollection ExistingFaces, [MarshalAs(UnmanagedType.Interface), In] ObjectCollection NewFaces);
}
