// Decompiled with JetBrains decompiler
// Type: Inventor.Features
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

/// <summary>Represents the collection of features in the assembly context. The API does not yet support addition of assembly features.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("89B5C2F2-A577-41F7-953A-916CF31BC7D5")]
[ComImport]
public interface Features : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  PartFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary />
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Property that returns the ChamferFeatures collection object. This collection provides access to existing ChamferFeature objects.</summary>
  [DispId(100675329)]
  ChamferFeatures ChamferFeatures { [DispId(100675329), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the collection object. This collection provides access to existing ExtrudeFeature objects.</summary>
  [DispId(100675330)]
  ExtrudeFeatures ExtrudeFeatures { [DispId(100675330), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the FilletFeatures collection object. This collection provides access to existing FilletFeature objects.</summary>
  [DispId(100675331)]
  FilletFeatures FilletFeatures { [DispId(100675331), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the HoleFeatures collection object. This collection provides access to existing HoleFeature objects.</summary>
  [DispId(100675332)]
  HoleFeatures HoleFeatures { [DispId(100675332), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the RevolveFeatures collection object. This collection provides access to existing RevolveFeature objects.</summary>
  [DispId(100675333)]
  RevolveFeatures RevolveFeatures { [DispId(100675333), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the SweepFeatures collection object. This collection provides access to existing SweepFeature objects.</summary>
  [DispId(100675334)]
  SweepFeatures SweepFeatures { [DispId(100675334), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the RectangularPatternFeatures collection object. This collection provides access to existing RectangularPatternFeature objects.</summary>
  [DispId(100675335)]
  RectangularPatternFeatures RectangularPatternFeatures { [DispId(100675335), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the CircularPatternFeatures collection object. This collection provides access to existing CircularPatternFeature objects.</summary>
  [DispId(100675336)]
  CircularPatternFeatures CircularPatternFeatures { [DispId(100675336), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the MirrorFeatures collection object. This collection provides access to existing MirrorFeature objects.</summary>
  [DispId(100675337)]
  MirrorFeatures MirrorFeatures { [DispId(100675337), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the collection object that besides listing out the subset of features that are SketchDrivenPatterns, allows the creations of new SketchDrivenPatterns.</summary>
  [DispId(100675345)]
  SketchDrivenPatternFeatures SketchDrivenPatternFeatures { [DispId(100675345), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the MoveFaceFeatures collection object. This collection provides access to existing MoveFaceFeatures objects.</summary>
  [DispId(100675338)]
  MoveFaceFeatures MoveFaceFeatures { [DispId(100675338), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the Client Features collection object.</summary>
  [DispId(100675341)]
  ClientFeatures ClientFeatures { [DispId(100675341), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100675342)]
  FaceOffsetFeatures FaceOffsetFeatures { [DispId(100675342), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100675343)]
  MidSurfaceFeatures MidSurfaceFeatures { [DispId(100675343), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that creates a path used to define the shape of several part features such as Sweep, RectangularPattern, Split, etc. All other 2D and 3D curves that are connected to the input curve are obtained and used to create a Path object. The new Path is returned.</summary>
  /// <param name="SketchCurve">
  ///     <summary>Input sketch (planar or 3D) entity. This can be any entity that is part of the desired path. All curves that are end point connected will be found and used to create the path.</summary>
  /// </param>
  /// <returns />
  [DispId(100675339)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Path CreatePath([MarshalAs(UnmanagedType.IDispatch), In] object SketchCurve);

  /// <summary>Method that creates a path used to define the shape of several part features such as Sweep, RectangularPattern, Split, etc. The new Path is returned. This method will fail if the input curves are not connected end to end.</summary>
  /// <param name="SketchCurves">
  ///     <summary>Input (planar or 3D) sketch entities. These are entities that are part of the desired path. The input curves must form a contiguous set.</summary>
  /// </param>
  /// <returns />
  [DispId(100675340)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Path CreateSpecifiedPath([MarshalAs(UnmanagedType.Interface), In] ObjectCollection SketchCurves);

  /// <summary>Gets the collection object that besides listing out the subset of features that are Threads, allows the creations of new Threads.</summary>
  [DispId(100675346)]
  ThreadFeatures ThreadFeatures { [DispId(100675346), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the collection object that besides listing out the subset of features that are FinishFeatures.</summary>
  [DispId(100675347)]
  FinishFeatures FinishFeatures { [DispId(100675347), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
