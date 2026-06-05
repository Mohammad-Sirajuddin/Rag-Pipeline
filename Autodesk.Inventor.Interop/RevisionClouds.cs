// Decompiled with JetBrains decompiler
// Type: Inventor.RevisionClouds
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

/// <summary>RevisionClouds Object.</summary>
[Guid("82C9B3BF-EE73-480E-882C-8EE9E46CD158")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface RevisionClouds : IEnumerable
{
  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  RevisionCloud this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new revision cloud.</summary>
  /// <param name="Definition">
  ///     <summary>Input RevisionCloudDefinition object that defines the revision cloud you want to create.  An RevisionCloudDefinition object can be created using the RevisionClouds.CreateRevisionCloudDefinition method.  It can also be obtained from an existing RevisionCloud object.</summary>
  /// </param>
  /// <param name="Name">
  ///     <summary>Optional  input String value that specifies the name of the new RevisionCloud object. If not specified a default name will be applied.</summary>
  /// </param>
  /// <returns />
  [DispId(117505793)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RevisionCloud Add([MarshalAs(UnmanagedType.Interface), In] RevisionCloudDefinition Definition, [MarshalAs(UnmanagedType.Struct), In, Optional] object Name);

  /// <summary>Method that creates a new RevisionCloudDefinition object.</summary>
  /// <param name="ControlPoints">
  ///     <summary>Input ObjectCollection including Point2d objects that specify the control points to create revision cloud.</summary>
  /// </param>
  /// <param name="Layer">
  ///     <summary>Optional input Layer object that specifies Layer for the revision cloud. If not provided, a default Layer will be used.</summary>
  /// </param>
  /// <param name="Inverted">
  ///     <summary>Optional input Boolean value that specifies whether to invert the  revision cloud or not. If not provided, this defaults to False.</summary>
  /// </param>
  /// <returns />
  [DispId(117505794)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RevisionCloudDefinition CreateRevisionCloudDefinition(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection ControlPoints,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Layer,
    [In] bool Inverted = false);
}
