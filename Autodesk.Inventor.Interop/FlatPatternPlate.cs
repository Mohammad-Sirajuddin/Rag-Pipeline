// Decompiled with JetBrains decompiler
// Type: Inventor.FlatPatternPlate
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>FlatPatternPlate Object.</summary>
[Guid("938A5052-5007-48B1-9629-D00898FD6855")]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface FlatPatternPlate
{
  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  FlatPattern Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that returns a FlatBendResult for this plate. If the plate is Rigid return nothing. For a non-rigid plate this property can return the front or back FlatBendResult.</summary>
  /// <param name="FrontBendResult">
  ///     <summary>Optional input Boolean value that specifies whether to return the bend extent edges from the front face or the back face from the flat pattern plate. If not specified, edges from the front face are returned.</summary>
  /// </param>
  /// <returns />
  [DispId(151024129)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FlatBendResult GetBendResult([In] bool FrontBendResult = true);

  /// <summary>Read-only property that returns the front faces in the flat pattern plate.</summary>
  [DispId(151024131)]
  Faces FrontFaces { [DispId(151024131), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the back faces in the flat pattern plate.</summary>
  [DispId(151024130)]
  Faces BackFaces { [DispId(151024130), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns whether the flat pattern plate is from a rigid partition. This returns False if the plate is from a bend.</summary>
  [DispId(151024133)]
  bool IsRigid { [DispId(151024133), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that returns the bend extent edges.</summary>
  /// <param name="FrontFaceEdges">
  ///     <summary>Optional input Boolean value that specifies whether to return the FlatBendResult from the front face or the back face. If not specified, the FlatBendResult on the front face is returned.</summary>
  /// </param>
  /// <returns />
  [DispId(151024132)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Edges GetBendExtentEdges([In] bool FrontFaceEdges = true);
}
