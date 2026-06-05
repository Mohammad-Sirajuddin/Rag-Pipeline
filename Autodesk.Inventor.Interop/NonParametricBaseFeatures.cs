// Decompiled with JetBrains decompiler
// Type: Inventor.NonParametricBaseFeatures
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

/// <summary>The object represented the base solid that was created when a file was imported into Autodesk Inventor.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("59E208A8-BB82-4322-92D6-DA364F8B9AB0")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface NonParametricBaseFeatures : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  NonParametricBaseFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that adds a NonParametricBaseFeature to the collection.</summary>
  /// <param name="SurfaceBody">
  ///     <summary>Input SurfaceBody to create the new NonParametricBaseFeature in the collection.</summary>
  /// </param>
  /// <param name="Transform">
  ///     <summary>Optional input Variant that specifies the transformation for the new NonParametricBaseFeature in the collection.</summary>
  /// </param>
  /// <returns />
  [DispId(83945729)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  NonParametricBaseFeature Add([MarshalAs(UnmanagedType.Interface), In] SurfaceBody SurfaceBody, [MarshalAs(UnmanagedType.Struct), In, Optional] object Transform);

  /// <summary>Method that creates a new NonParametricBaseFeature object.</summary>
  /// <param name="Definition">
  ///     <summary>Input NonParametricBaseFeatureDefinition object that defines all of the input required to create a non-parametric base feature. A NonParametricBaseFeatureDefinition object is created using the CreateDefinition method of the NonParametricBaseFeatures collection object.</summary>
  /// </param>
  /// <returns />
  [DispId(83945730)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  NonParametricBaseFeature AddByDefinition([MarshalAs(UnmanagedType.Interface), In] NonParametricBaseFeatureDefinition Definition);

  /// <summary>Method that creates and returns a NonParametricBaseFeatureDefinition object. This object is not a non-parametric base feature but contains the information that defines one and be used to create a new non-parametric base feature.</summary>
  /// <returns />
  [DispId(83945731)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  NonParametricBaseFeatureDefinition CreateDefinition();
}
