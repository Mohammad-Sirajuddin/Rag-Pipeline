// Decompiled with JetBrains decompiler
// Type: Inventor.MarkDefinition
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

/// <summary>MarkDefinition Object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("910D3E57-6268-4F91-99EA-AEE6DBE81E8C")]
[ComImport]
public interface MarkDefinition : IEnumerable
{
  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  MarkFeature Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that creates a copy of this MarkDefinition object.</summary>
  /// <returns />
  [DispId(84082946)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MarkDefinition Copy();

  /// <summary>Property returns the number of mark geometry sets currently defined in the definition.</summary>
  [DispId(84082947)]
  int MarkGeometrySetCount { [DispId(84082947), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that creates a new mark geometry set.</summary>
  /// <param name="Geometries">
  ///     <summary>Input ObjectCollection object that specifies the sketch geometries to create mark feature.</summary>
  /// </param>
  /// <param name="pStyle">
  ///     <summary>Input MarkStyle object that specifies mark style.</summary>
  /// </param>
  /// <returns />
  [DispId(84082945)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MarkGeometrySet AddGeometrySet([MarshalAs(UnmanagedType.Interface), In] ObjectCollection Geometries, [MarshalAs(UnmanagedType.Interface)] MarkStyle pStyle);

  /// <summary>Method that returns the specified MarkGeometrySet object from the collection.</summary>
  /// <param name="Index">
  ///     <summary>Input Long value that specifies the index of the MarkGeometrySet to return.</summary>
  /// </param>
  /// <returns />
  [DispId(84082948)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MarkGeometrySet MarkGeometrySetItem([In] int Index);

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Read-write property that gets and sets the extent direction. Set this to kSymmetricExtentDirection is invalid when the method is set to kWrapToFaceMethodType.</summary>
  [DispId(84082949)]
  PartFeatureExtentDirectionEnum Direction { [DispId(84082949), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84082949), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that sets the mark method type.</summary>
  /// <param name="Method">
  ///     <summary>Input MarkMethodTypeEnum value that indicates which method is applied. When any MarkGeometrySet in this definition sets Mark Through style then the valid method is kProjectionMethodType.</summary>
  /// </param>
  /// <param name="Faces">
  ///     <summary>Optional input the FaceCollection object. This is required if the method is set to kWrapToFaceMethodType.</summary>
  /// </param>
  /// <param name="chain">
  ///     <summary>Optional input Boolean value that specifies whether or not to perform chaining of tangent continuous faces. This is ignored if the method is not set to kWrapToFaceMethodType.</summary>
  /// </param>
  /// <returns />
  [DispId(84082951)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetMethod([In] MarkMethodTypeEnum Method, [MarshalAs(UnmanagedType.Struct), In, Optional] object Faces, [MarshalAs(UnmanagedType.Struct), In, Optional] object chain);

  /// <summary>Method that returns the mark method type info.</summary>
  /// <param name="Method">
  ///     <summary>Output MarkMethodTypeEnum value that indicates which method is applied.</summary>
  /// </param>
  /// <param name="pFaces">
  ///     <summary>Optional output the FaceCollection object. This returns the wrap to face if the method is kWrapToFaceMethodType.</summary>
  /// </param>
  /// <param name="chain">
  ///     <summary>Optional output Boolean value that indicates whether the automatic face chain is applied or not. This is ignored if the method is kWrapToFaceMethodType.</summary>
  /// </param>
  /// <returns />
  [DispId(84082950)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetMethod(out MarkMethodTypeEnum Method, [MarshalAs(UnmanagedType.Struct), Optional] out object pFaces, [MarshalAs(UnmanagedType.Struct), Optional] out object chain);
}
