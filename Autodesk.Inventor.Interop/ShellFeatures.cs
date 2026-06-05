// Decompiled with JetBrains decompiler
// Type: Inventor.ShellFeatures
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

/// <summary>The ShellFeatures collection object provides access to all of the objects in a component definition and provides methods to create additional ShellFeatures.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("3B4B3DE9-7B05-47A7-975A-2C370BBBF974")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface ShellFeatures : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  ShellFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new ShellFeature. The new created ShellFeature is returned.</summary>
  /// <param name="Definition">
  ///     <summary>Property that returns the object which defines the various input that was used to create the shell feature.</summary>
  /// </param>
  /// <returns />
  [DispId(83915521)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ShellFeature Add([MarshalAs(UnmanagedType.Interface), In] ShellDefinition Definition);

  /// <summary>Method that creates a new ShellDefinition object. The object returned by this method is used to define the inputs for a shell feature and is provided as the argument to the Add method of the ShellFeatures collection.</summary>
  /// <param name="InputFaces">
  ///     <summary>Optional input FaceCollection object that defines the part faces to remove, leaving the remaining faces as shell walls. If no faces are specified, the shell creates a hollow part.</summary>
  /// </param>
  /// <param name="Thickness">
  ///     <summary>Optional input Variant that specifies the thickness to be applied uniformly to shell walls. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current distance units of the document.</summary>
  /// </param>
  /// <param name="Direction">
  ///     <summary>Optional input enum that specifies the shell boundary relative to the part face. Valid inputs are kInside that offsets the shell wall to the part interior, kOutside that offsets the shell wall to the exterior of the part, and kBothSides that offsets the shell wall equal distances to inside and outside the part. The default value is kInside.</summary>
  /// </param>
  /// <returns />
  [DispId(83915522)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ShellDefinition CreateShellDefinition(
    [MarshalAs(UnmanagedType.Struct), In, Optional] object InputFaces,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object Thickness,
    [In] ShellDirectionEnum Direction = ShellDirectionEnum.kInsideShellDirection);
}
