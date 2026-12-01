package com.google.crypto.tink.mac.internal;

import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.MutableSerializationRegistry;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.mac.AesCmacKey;
import com.google.crypto.tink.mac.AesCmacParameters;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.util.Bytes;
import defpackage.i4;
import defpackage.my1;
import defpackage.z3;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesCmacProtoSerialization {
    public static final ParametersSerializer a;
    public static final ParametersParser b;
    public static final KeySerializer c;
    public static final KeyParser d;

    static {
        Bytes bytesFromPrintableAscii = Util.toBytesFromPrintableAscii("type.googleapis.com/google.crypto.tink.AesCmacKey");
        a = ParametersSerializer.create(new z3((byte) 11), AesCmacParameters.class, ProtoParametersSerialization.class);
        b = ParametersParser.create(new z3((byte) 12), bytesFromPrintableAscii, ProtoParametersSerialization.class);
        c = KeySerializer.create(new z3((byte) 13), AesCmacKey.class, ProtoKeySerialization.class);
        d = KeyParser.create(new z3((byte) 14), bytesFromPrintableAscii, ProtoKeySerialization.class);
    }

    private AesCmacProtoSerialization() {
    }

    public static OutputPrefixType a(AesCmacParameters.Variant variant) throws GeneralSecurityException {
        if (AesCmacParameters.Variant.TINK.equals(variant)) {
            return OutputPrefixType.TINK;
        }
        if (AesCmacParameters.Variant.CRUNCHY.equals(variant)) {
            return OutputPrefixType.CRUNCHY;
        }
        if (AesCmacParameters.Variant.NO_PREFIX.equals(variant)) {
            return OutputPrefixType.RAW;
        }
        if (AesCmacParameters.Variant.LEGACY.equals(variant)) {
            return OutputPrefixType.LEGACY;
        }
        my1.i(variant, "Unable to serialize variant: ");
        return null;
    }

    public static AesCmacParameters.Variant b(OutputPrefixType outputPrefixType) throws GeneralSecurityException {
        int i = i4.a[outputPrefixType.ordinal()];
        if (i == 1) {
            return AesCmacParameters.Variant.TINK;
        }
        if (i == 2) {
            return AesCmacParameters.Variant.CRUNCHY;
        }
        if (i == 3) {
            return AesCmacParameters.Variant.LEGACY;
        }
        if (i == 4) {
            return AesCmacParameters.Variant.NO_PREFIX;
        }
        throw new GeneralSecurityException("Unable to parse OutputPrefixType: " + outputPrefixType.getNumber());
    }

    public static void register(MutableSerializationRegistry mutableSerializationRegistry) {
        mutableSerializationRegistry.registerParametersSerializer(a);
        mutableSerializationRegistry.registerParametersParser(b);
        mutableSerializationRegistry.registerKeySerializer(c);
        mutableSerializationRegistry.registerKeyParser(d);
    }

    public static void register() {
        register(MutableSerializationRegistry.globalInstance());
    }
}
