package com.google.crypto.tink.internal;

import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.util.Bytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.p5;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class ProtoKeySerialization implements Serialization {
    public final String a;
    public final Bytes b;
    public final ByteString c;
    public final KeyData.KeyMaterialType d;
    public final OutputPrefixType e;
    public final Integer f;

    public ProtoKeySerialization(String str, Bytes bytes, ByteString byteString, KeyData.KeyMaterialType keyMaterialType, OutputPrefixType outputPrefixType, Integer num) {
        this.a = str;
        this.b = bytes;
        this.c = byteString;
        this.d = keyMaterialType;
        this.e = outputPrefixType;
        this.f = num;
    }

    public static ProtoKeySerialization create(String str, ByteString byteString, KeyData.KeyMaterialType keyMaterialType, OutputPrefixType outputPrefixType, @Nullable Integer num) {
        if (outputPrefixType == OutputPrefixType.RAW) {
            if (num != null) {
                p5.j("Keys with output prefix type raw should not have an id requirement.");
                return null;
            }
        } else if (num == null) {
            p5.j("Keys with output prefix type different from raw should have an id requirement.");
            return null;
        }
        return new ProtoKeySerialization(str, Util.checkedToBytesFromPrintableAscii(str), byteString, keyMaterialType, outputPrefixType, num);
    }

    @Nullable
    public Integer getIdRequirementOrNull() {
        return this.f;
    }

    public KeyData.KeyMaterialType getKeyMaterialType() {
        return this.d;
    }

    @Override // com.google.crypto.tink.internal.Serialization
    public Bytes getObjectIdentifier() {
        return this.b;
    }

    public OutputPrefixType getOutputPrefixType() {
        return this.e;
    }

    public String getTypeUrl() {
        return this.a;
    }

    public ByteString getValue() {
        return this.c;
    }
}
