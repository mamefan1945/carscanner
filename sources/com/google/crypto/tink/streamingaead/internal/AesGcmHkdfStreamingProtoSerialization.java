package com.google.crypto.tink.streamingaead.internal;

import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.MutableSerializationRegistry;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.proto.AesGcmHkdfStreamingParams;
import com.google.crypto.tink.proto.HashType;
import com.google.crypto.tink.streamingaead.AesGcmHkdfStreamingKey;
import com.google.crypto.tink.streamingaead.AesGcmHkdfStreamingParameters;
import com.google.crypto.tink.streamingaead.StreamingAeadConfig;
import com.google.crypto.tink.util.Bytes;
import defpackage.h5;
import defpackage.my1;
import defpackage.z4;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesGcmHkdfStreamingProtoSerialization {
    public static final ParametersSerializer a;
    public static final ParametersParser b;
    public static final KeySerializer c;
    public static final KeyParser d;

    static {
        Bytes bytesFromPrintableAscii = Util.toBytesFromPrintableAscii(StreamingAeadConfig.AES_GCM_HKDF_STREAMINGAEAD_TYPE_URL);
        a = ParametersSerializer.create(new z4((byte) 11), AesGcmHkdfStreamingParameters.class, ProtoParametersSerialization.class);
        b = ParametersParser.create(new z4((byte) 12), bytesFromPrintableAscii, ProtoParametersSerialization.class);
        c = KeySerializer.create(new z4((byte) 13), AesGcmHkdfStreamingKey.class, ProtoKeySerialization.class);
        d = KeyParser.create(new z4((byte) 14), bytesFromPrintableAscii, ProtoKeySerialization.class);
    }

    private AesGcmHkdfStreamingProtoSerialization() {
    }

    public static AesGcmHkdfStreamingParameters a(AesGcmHkdfStreamingParams aesGcmHkdfStreamingParams, int i) throws GeneralSecurityException {
        AesGcmHkdfStreamingParameters.HashType hashType;
        AesGcmHkdfStreamingParameters.Builder ciphertextSegmentSizeBytes = AesGcmHkdfStreamingParameters.builder().setKeySizeBytes(i).setDerivedAesGcmKeySizeBytes(aesGcmHkdfStreamingParams.getDerivedKeySize()).setCiphertextSegmentSizeBytes(aesGcmHkdfStreamingParams.getCiphertextSegmentSize());
        HashType hkdfHashType = aesGcmHkdfStreamingParams.getHkdfHashType();
        int i2 = h5.a[hkdfHashType.ordinal()];
        if (i2 == 1) {
            hashType = AesGcmHkdfStreamingParameters.HashType.SHA1;
        } else if (i2 == 2) {
            hashType = AesGcmHkdfStreamingParameters.HashType.SHA256;
        } else {
            if (i2 != 3) {
                throw new GeneralSecurityException("Unable to parse HashType: " + hkdfHashType.getNumber());
            }
            hashType = AesGcmHkdfStreamingParameters.HashType.SHA512;
        }
        return ciphertextSegmentSizeBytes.setHkdfHashType(hashType).build();
    }

    public static AesGcmHkdfStreamingParams b(AesGcmHkdfStreamingParameters aesGcmHkdfStreamingParameters) throws GeneralSecurityException {
        HashType hashType;
        AesGcmHkdfStreamingParams.Builder derivedKeySize = AesGcmHkdfStreamingParams.newBuilder().setCiphertextSegmentSize(aesGcmHkdfStreamingParameters.getCiphertextSegmentSizeBytes()).setDerivedKeySize(aesGcmHkdfStreamingParameters.getDerivedAesGcmKeySizeBytes());
        AesGcmHkdfStreamingParameters.HashType hkdfHashType = aesGcmHkdfStreamingParameters.getHkdfHashType();
        if (AesGcmHkdfStreamingParameters.HashType.SHA1.equals(hkdfHashType)) {
            hashType = HashType.SHA1;
        } else if (AesGcmHkdfStreamingParameters.HashType.SHA256.equals(hkdfHashType)) {
            hashType = HashType.SHA256;
        } else {
            if (!AesGcmHkdfStreamingParameters.HashType.SHA512.equals(hkdfHashType)) {
                my1.i(hkdfHashType, "Unable to serialize HashType ");
                return null;
            }
            hashType = HashType.SHA512;
        }
        return derivedKeySize.setHkdfHashType(hashType).build();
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
