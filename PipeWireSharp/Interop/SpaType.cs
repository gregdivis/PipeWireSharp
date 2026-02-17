namespace PipeWireSharp.Interop;

internal enum SpaType
{
	None = 1,
	Bool,
	Id,
	Int,
	Long,
	Float,
	Double,
	String,
	Bytes,
	Rectangle,
	Fraction,
	Bitmap,
	Array,
	Struct,
	Object,
	Sequence,
	Pointer,
	Fd,
	Choice,
	Pod,

	Object_PropInfo = 0x40001,
	Object_Props,
	Object_Format,
	Object_ParamBuffers,
	Object_ParamMeta,
	Object_ParamIO,
	Object_ParamProfile,
	Object_ParamPortConfig,
	Object_ParamRoute,
	Object_Profiler,
	Object_ParamLatency,
	Object_ParamProcessLatency,
	Object_ParamTag
};
