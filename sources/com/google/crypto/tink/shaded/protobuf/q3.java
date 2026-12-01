package com.google.crypto.tink.shaded.protobuf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class q3 {
    public UnknownFieldSetLite a(Object obj) {
        GeneratedMessageLite generatedMessageLite = (GeneratedMessageLite) obj;
        UnknownFieldSetLite unknownFieldSetLite = generatedMessageLite.unknownFields;
        if (unknownFieldSetLite != UnknownFieldSetLite.getDefaultInstance()) {
            return unknownFieldSetLite;
        }
        UnknownFieldSetLite unknownFieldSetLiteE = UnknownFieldSetLite.e();
        generatedMessageLite.unknownFields = unknownFieldSetLiteE;
        return unknownFieldSetLiteE;
    }

    public final boolean b(int i, r rVar, Object obj) throws InvalidProtocolBufferException {
        CodedInputStream codedInputStream = rVar.a;
        int i2 = rVar.b;
        int tagFieldNumber = WireFormat.getTagFieldNumber(i2);
        int tagWireType = WireFormat.getTagWireType(i2);
        if (tagWireType == 0) {
            rVar.x(0);
            ((UnknownFieldSetLite) obj).f(tagFieldNumber << 3, Long.valueOf(codedInputStream.readInt64()));
            return true;
        }
        if (tagWireType == 1) {
            rVar.x(1);
            ((UnknownFieldSetLite) obj).f((tagFieldNumber << 3) | 1, Long.valueOf(codedInputStream.readFixed64()));
            return true;
        }
        if (tagWireType == 2) {
            ((UnknownFieldSetLite) obj).f((tagFieldNumber << 3) | 2, rVar.e());
            return true;
        }
        if (tagWireType != 3) {
            if (tagWireType == 4) {
                return false;
            }
            if (tagWireType != 5) {
                throw InvalidProtocolBufferException.d();
            }
            rVar.x(5);
            ((UnknownFieldSetLite) obj).f(5 | (tagFieldNumber << 3), Integer.valueOf(codedInputStream.readFixed32()));
            return true;
        }
        UnknownFieldSetLite unknownFieldSetLiteE = UnknownFieldSetLite.e();
        int i3 = tagFieldNumber << 3;
        int i4 = i3 | 4;
        int i5 = i + 1;
        if (i5 >= 100) {
            throw new InvalidProtocolBufferException("Protocol message had too many levels of nesting.  May be malicious.  Use setRecursionLimit() to increase the recursion depth limit.");
        }
        while (rVar.a() != Integer.MAX_VALUE && b(i5, rVar, unknownFieldSetLiteE)) {
        }
        if (i4 != rVar.b) {
            throw InvalidProtocolBufferException.a();
        }
        unknownFieldSetLiteE.makeImmutable();
        ((UnknownFieldSetLite) obj).f(i3 | 3, unknownFieldSetLiteE);
        return true;
    }

    public void c(Object obj, Object obj2) {
        ((GeneratedMessageLite) obj).unknownFields = (UnknownFieldSetLite) obj2;
    }
}
