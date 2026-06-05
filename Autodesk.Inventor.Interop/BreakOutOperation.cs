// Decompiled with JetBrains decompiler
// Type: Inventor.BreakOutOperation
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>A BreakOutOperation object represents a break out applied to a drawing view. Editing or deleting this BreakOutOperation object will modify all affected views.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("5D175430-8A8D-47F7-AABE-50C2E9B65D89")]
[ComImport]
public interface BreakOutOperation
{
  /// <summary>Property that returns all the DrawingView objects affected by this break out operation. Multiple drawing views can be affected by a break out operation if children views inherit break outs.</summary>
  [DispId(117492225)]
  ObjectsEnumerator AllAffectedViews { [DispId(117492225), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the AttributeSets collection object associated with this object.</summary>
  [DispId(2130706452)]
  AttributeSets AttributeSets { [DispId(2130706452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that deletes the break out operation from the drawing view. The break out is deleted from all other affected drawing views as well.</summary>
  /// <returns />
  [DispId(117490946)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Property returns how the depth of the break out is defined. To change to another type use the DepthSource property.</summary>
  [DispId(117490947)]
  BreakOutDepthTypeEnum DepthType { [DispId(117490947), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that returns the information controlling the depth of the break out.</summary>
  /// <param name="DepthSource">
  ///                 <summary>Graphic object that defines the depth of the break out. Several different types of objects can be returned depending on how the depth of the break out has been defined. The DepthType property can be used to know what type(s) of objects will be returned by this method. Based on the depth type here are the object types you can expect to be returned.
  /// kFromPointBreakOutType * An Edge or Vertex object from the model being displayed in the view is returned. This is different than the GeometryIntent object that would have been provided during creation. Model geometry is returned in this case because in many cases the drawing curve that defines the depth is not visible, and so does not exist in the view containing the break out. * The DepthValue argument is applicable in this case and gives the offset from this point.
  /// kToSketchBreakOutType * A DrawingSketch object which is associated with a dependant projected view.
  /// kToHoleBreakOutType * A DrawingCurve object that is used to specify a 'hole'. A hole in this case is defined as any geometry from a HoleFeature object or any cylinder or cone in the model. The axis of the hole, cylinder, or cone is parallel to the sheet plane and defines the depth of the hole.
  /// kThroughPartBreakOutType * A PartComponentDefinition object indicates that the entire part is cut. This is only applicable when the drawing view contains a part, not an assembly. * A ComponentOccurrence (or a ComponentOccurrenceProxy) object in the context of the parent drawing view. The depth is defined by the depth of the associated part. * An ObjectCollection containing multiple ComponentOccurrence (or ComponentOccurrenceProxy) objects. The depth is defined by the depths of the associated parts.</summary>
  ///             </param>
  /// <param name="DepthValue">
  ///     <summary>This argument is only applicable when the DepthType is kFromPointBreakOutType otherwise it should be ignored. The depth value is always returned as centimeters.</summary>
  /// </param>
  /// <returns />
  [DispId(117490948)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetDepth([MarshalAs(UnmanagedType.IDispatch)] out object DepthSource, out double DepthValue);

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

  /// <summary>Property that returns the parent drawing view from which this BreakOutOperation was retrieved.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  DrawingView Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that gets and sets the sketch profile used for the break out.</summary>
  [DispId(117490949)]
  Profile Profile { [DispId(117490949), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117490949), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets whether to section all parts in the break out area.</summary>
  [DispId(117490950)]
  bool SectionAllParts { [DispId(117490950), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117490950), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets whether or not to display the components within the section cut.</summary>
  [DispId(117490952)]
  bool DisplayComponentsWithinTheSectionCut { [DispId(117490952), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(117490952), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that sets the depth of the break out.</summary>
  /// <param name="DepthSource">
  ///                 <summary>Graphic object that defines the depth of the break out. This argument is optional in the case where the depth is defined by a point (DepthType property returns kFromPointBreakOutType) and you only want to modify the depth value.
  /// Several different types of objects can be used as input depending on how the depth of the break is to be defined. Here are the various valid inputs. 1. A GeometryIntent object that represents a point. This specifies the starting point of the break out area. In this case, the DepthValue argument must be specified to indicate the depth of the break out area from the specified point. 2. A DrawingSketch object which is associated with a dependant projected view. 3. A DrawingCurve object that is used to specify a 'hole'. A hole in this case is any geometry from a HoleFeature object or any cylinder or cone in the model. The axis of the hole, cylinder, or cone must be parallel to the sheet plane. The axis defines the depth of the hole. 4. A PartComponentDefinition object to indicate that the entire part is to be cut. This is only applicable when the drawing view contains a part. The PartComponentDefinition supplied must be the component definition of the part in the view. 5. A ComponentOccurrence (or a ComponentOccurrenceProxy) object in the context of the parent drawing view. The depth is defined by the depth of the associated part. This is only applicable when the drawing view contains an assembly. 6. An ObjectCollection containing multiple ComponentOccurrence (or ComponentOccurrenceProxy) objects. The depth is defined by the depths of the associated parts. This is only applicable when the drawing view contains an assembly.</summary>
  ///             </param>
  /// <param name="DepthValue">
  ///     <summary>This argument is only applicable when the DepthType is already kFromPointBreakOutType or you're setting the depth type to be measured from a point. If it is already kFromPointBreakOutType and you want to use the existing from point you can just provide a new depth value. If you want set or change the depth point then the DepthSource argument must also be used to define the new from point. In all other cases the value of this argument is ignored. The value is always input as centimeters.</summary>
  /// </param>
  /// <returns />
  [DispId(117490951)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetDepth([MarshalAs(UnmanagedType.Struct), In, Optional] object DepthSource, [In] double DepthValue = 0.0);

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
