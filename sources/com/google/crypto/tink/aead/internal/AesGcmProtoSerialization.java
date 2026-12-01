package com.google.crypto.tink.aead.internal;

import com.google.crypto.tink.aead.AeadConfig;
import com.google.crypto.tink.aead.AesGcmKey;
import com.google.crypto.tink.aead.AesGcmParameters;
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
import defpackage.l5;
import defpackage.my1;
import defpackage.z4;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesGcmProtoSerialization {
    public static final ParametersSerializer a;
    public static final ParametersParser b;
    public static final KeySerializer c;
    public static final KeyParser d;

    static {
        Bytes bytesFromPrintableAscii = Util.toBytesFromPrintableAscii(AeadConfig.AES_GCM_TYPE_URL);
        a = ParametersSerializer.create(new z4((byte) 19), AesGcmParameters.class, ProtoParametersSerialization.class);
        b = ParametersParser.create(new z4((byte) 20), bytesFromPrintableAscii, ProtoParametersSerialization.class);
        c = KeySerializer.create(new z4((byte) 21), AesGcmKey.class, ProtoKeySerialization.class);
        d = KeyParser.create(new z4((byte) 22), bytesFromPrintableAscii, ProtoKeySerialization.class);
    }

    private AesGcmProtoSerialization() {
    }

    public static OutputPrefixType a(AesGcmParameters.Variant variant) throws GeneralSecurityException {
        if (AesGcmParameters.Variant.TINK.equals(variant)) {
            return OutputPrefixType.TINK;
        }
        if (AesGcmParameters.Variant.CRUNCHY.equals(variant)) {
            return OutputPrefixType.CRUNCHY;
        }
        if (AesGcmParameters.Variant.NO_PREFIX.equals(variant)) {
            return OutputPrefixType.RAW;
        }
        my1.i(variant, "Unable to serialize variant: ");
        return null;
    }

    public static AesGcmParameters.Variant b(OutputPrefixType outputPrefixType) throws GeneralSecurityException {
        int i = l5.a[outputPrefixType.ordinal()];
        if (i == 1) {
            return AesGcmParameters.Variant.TINK;
        }
        if (i == 2 || i == 3) {
            return AesGcmParameters.Variant.CRUNCHY;
        }
        if (i == 4) {
            return AesGcmParameters.Variant.NO_PREFIX;
        }
        throw new GeneralSecurityException("Unable to parse OutputPrefixType: " + outputPrefixType.getNumber());
    }

    public static void c(AesGcmParameters aesGcmParameters) {
        if (aesGcmParameters.getTagSizeBytes() != 16) {
            throw new GeneralSecurityException(String.format("Invalid tag size in bytes %d. Currently Tink only supports serialization of AES GCM keys with tag size equal to 16 bytes.", Integer.valueOf(aesGcmParameters.getTagSizeBytes())));
        }
        if (aesGcmParameters.getIvSizeBytes() != 12) {
            throw new GeneralSecurityException(String.format("Invalid IV size in bytes %d. Currently Tink only supports serialization of AES GCM keys with IV size equal to 12 bytes.", Integer.valueOf(aesGcmParameters.getIvSizeBytes())));
        }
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
