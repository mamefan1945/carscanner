package com.google.crypto.tink.aead.internal;

import com.google.crypto.tink.aead.XAesGcmKey;
import com.google.crypto.tink.aead.XAesGcmParameters;
import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.MutableSerializationRegistry;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.SerializationRegistry;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.util.Bytes;
import defpackage.my1;
import defpackage.qi2;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class XAesGcmProtoSerialization {
    public static final ParametersSerializer a;
    public static final ParametersParser b;
    public static final KeySerializer c;
    public static final KeyParser d;

    static {
        Bytes bytesFromPrintableAscii = Util.toBytesFromPrintableAscii("type.googleapis.com/google.crypto.tink.XAesGcmKey");
        a = ParametersSerializer.create(new my1((byte) 21), XAesGcmParameters.class, ProtoParametersSerialization.class);
        b = ParametersParser.create(new my1((byte) 22), bytesFromPrintableAscii, ProtoParametersSerialization.class);
        c = KeySerializer.create(new my1((byte) 23), XAesGcmKey.class, ProtoKeySerialization.class);
        d = KeyParser.create(new my1((byte) 24), bytesFromPrintableAscii, ProtoKeySerialization.class);
    }

    private XAesGcmProtoSerialization() {
    }

    public static OutputPrefixType a(XAesGcmParameters.Variant variant) throws GeneralSecurityException {
        if (variant == XAesGcmParameters.Variant.TINK) {
            return OutputPrefixType.TINK;
        }
        if (variant == XAesGcmParameters.Variant.NO_PREFIX) {
            return OutputPrefixType.RAW;
        }
        my1.i(variant, "Unable to serialize variant: ");
        return null;
    }

    public static XAesGcmParameters.Variant b(OutputPrefixType outputPrefixType) throws GeneralSecurityException {
        int i = qi2.a[outputPrefixType.ordinal()];
        if (i == 1) {
            return XAesGcmParameters.Variant.TINK;
        }
        if (i == 2) {
            return XAesGcmParameters.Variant.NO_PREFIX;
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

    public static void register(SerializationRegistry.Builder builder) {
        builder.registerParametersSerializer(a);
        builder.registerParametersParser(b);
        builder.registerKeySerializer(c);
        builder.registerKeyParser(d);
    }
}
