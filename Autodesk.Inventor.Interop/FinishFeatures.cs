// Decompiled with JetBrains decompiler
// Type: Inventor.FinishFeatures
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

/// <summary>Finish Features Object.</summary>
[Guid("CEC6353F-68B1-4219-B58B-10B875EC19A7")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface FinishFeatures : IEnumerable
{
  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  FinishFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new finish feature. The newly created FinishFeature object is returned.</summary>
  /// <param name="pDefinition">
  ///     <summary>Input FinishDefinition object that defines the finish feature you want to create.  An FinishDefinition object can be created using the FinishFeatures.CreateFinishDefinition method.  It can also be obtained from an existing FinishFeature object.</summary>
  /// </param>
  /// <returns />
  [DispId(84084481)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FinishFeature Add([MarshalAs(UnmanagedType.Interface), In] FinishDefinition pDefinition);

  /// <summary>Method that creates a new FinishDefinition object. The object created does not represent a finish feature but instead is a representation of the information that defines a finish feature. You can use this object as input to the FinishFeatures.Add method to cre.</summary>
  /// <param name="pInputFaces">
  ///     <summary>Input FaceCollection object that specifies the faces to create finish feature.</summary>
  /// </param>
  /// <param name="FinishType">
  ///     <summary>Input FinishTypeEnum value that specifies finish type.</summary>
  /// </param>
  /// <param name="vtProcessName">
  ///     <summary>Optional  input String value that specifies finish process name.</summary>
  /// </param>
  /// <param name="vtAppearance">
  ///     <summary>Optional input Asset object that specifies finish appearance.</summary>
  /// </param>
  /// <returns />
  [DispId(84084482)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FinishDefinition CreateFinishDefinition(
    [MarshalAs(UnmanagedType.Interface), In] FaceCollection pInputFaces,
    [In] FinishTypeEnum FinishType,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object vtProcessName,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object vtAppearance);
}
