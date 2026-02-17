namespace PipeWireSharp;

#pragma warning disable CS1591

/// <summary>
/// Specifies a PipeWire audio format.
/// </summary>
public enum SpaAudioFormat
{
	Unknown,
	Encoded,

	S8 = 0x101,
	U8,
	S16_LE,
	S16_BE,
	U16_LE,
	U16_BE,
	S24_32_LE,
	S24_32_BE,
	U24_32_LE,
	U24_32_BE,
	S32_LE,
	S32_BE,
	U32_LE,
	U32_BE,
	S24_LE,
	S24_BE,
	U24_LE,
	U24_BE,
	S20_LE,
	S20_BE,
	U20_LE,
	U20_BE,
	S18_LE,
	S18_BE,
	U18_LE,
	U18_BE,
	F32_LE,
	F32_BE,
	F64_LE,
	F64_BE,

	ULAW,
	ALAW,

	U8P = 0x201,
	S16P,
	S24_32P,
	S32P,
	S24P,
	F32P,
	F64P,
	S8P
}
