// Decompiled with JetBrains decompiler
// Type: Inventor.FaceDraftFeatures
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

/// <summary>The FaceDraftFeatures object represents a collection of face draft features ( objects) on a part.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("C77D9639-C58A-4E5A-BAE0-14966E37DDEE")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface FaceDraftFeatures : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  FaceDraftFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  [DispId(83911425)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FaceDraftFeature _AddFixedEdge(
    [MarshalAs(UnmanagedType.Interface), In] FaceCollection Faces,
    [MarshalAs(UnmanagedType.Interface), In] EdgeCollection FixedEdges,
    [MarshalAs(UnmanagedType.Struct), In] object DraftAngle,
    [MarshalAs(UnmanagedType.IDispatch), In] object PullDirection,
    [In] bool DirectionReversed = false);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83911426)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FaceDraftFeature _AddFixedPlane(
    [MarshalAs(UnmanagedType.Interface), In] FaceCollection Faces,
    [MarshalAs(UnmanagedType.Struct), In] object DraftAngle,
    [MarshalAs(UnmanagedType.IDispatch), In] object FixedPlane,
    [In] bool DirectionReversed = false);

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83911427)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FaceDraftFeature _AddTaperShadow(
    [MarshalAs(UnmanagedType.Interface), In] FaceCollection Faces,
    [MarshalAs(UnmanagedType.Struct), In] object DraftAngle,
    [MarshalAs(UnmanagedType.IDispatch), In] object PullDirection,
    [In] bool DirectionReversed = false);

  /// <summary>Method that creates a new FaceDraft feature.</summary>
  /// <param name="FaceDraftDefinition">
  ///     <summary>Input FaceDraftDefinition object that defines the face draft feature you want to create. An FaceDraftDefinition object can be created using the FaceDraftFeatures.CreateFaceDraftDefinition method. It can also be obtained from an existing FaceDraftFeature object.</summary>
  /// </param>
  /// <returns />
  [DispId(83911428)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FaceDraftFeature Add([MarshalAs(UnmanagedType.Interface), In] FaceDraftDefinition FaceDraftDefinition);

  /// <summary>Method that creates a new FaceDraftDefinition object.</summary>
  /// <returns />
  [DispId(83911429)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FaceDraftDefinition CreateFaceDraftDefinition();
}
