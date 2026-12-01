package com.google.crypto.tink.streamingaead.internal;

import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.MutableSerializationRegistry;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.proto.AesCtrHmacStreamingParams;
import com.google.crypto.tink.proto.HashType;
import com.google.crypto.tink.proto.HmacParams;
import com.google.crypto.tink.streamingaead.AesCtrHmacStreamingKey;
import com.google.crypto.tink.streamingaead.AesCtrHmacStreamingParameters;
import com.google.crypto.tink.streamingaead.StreamingAeadConfig;
import com.google.crypto.tink.util.Bytes;
import defpackage.my1;
import defpackage.s4;
import defpackage.z3;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesCtrHmacStreamingProtoSerialization {
    public static final ParametersSerializer a;
    public static final ParametersParser b;
    public static final KeySerializer c;
    public static final KeyParser d;

    static {
        Bytes bytesFromPrintableAscii = Util.toBytesFromPrintableAscii(StreamingAeadConfig.AES_CTR_HMAC_STREAMINGAEAD_TYPE_URL);
        a = ParametersSerializer.create(new z3((byte) 25), AesCtrHmacStreamingParameters.class, ProtoParametersSerialization.class);
        b = ParametersParser.create(new z3((byte) 26), bytesFromPrintableAscii, ProtoParametersSerialization.class);
        c = KeySerializer.create(new z3((byte) 27), AesCtrHmacStreamingKey.class, ProtoKeySerialization.class);
        d = KeyParser.create(new z3((byte) 28), bytesFromPrintableAscii, ProtoKeySerialization.class);
    }

    private AesCtrHmacStreamingProtoSerialization() {
    }

    public static AesCtrHmacStreamingParameters.HashType a(HashType hashType) throws GeneralSecurityException {
        int i = s4.a[hashType.ordinal()];
        if (i == 1) {
            return AesCtrHmacStreamingParameters.HashType.SHA1;
        }
        if (i == 2) {
            return AesCtrHmacStreamingParameters.HashType.SHA256;
        }
        if (i == 3) {
            return AesCtrHmacStreamingParameters.HashType.SHA512;
        }
        throw new GeneralSecurityException("Unable to parse HashType: " + hashType.getNumber());
    }

    public static AesCtrHmacStreamingParameters b(AesCtrHmacStreamingParams aesCtrHmacStreamingParams, int i) {
        return AesCtrHmacStreamingParameters.builder().setKeySizeBytes(i).setDerivedKeySizeBytes(aesCtrHmacStreamingParams.getDerivedKeySize()).setCiphertextSegmentSizeBytes(aesCtrHmacStreamingParams.getCiphertextSegmentSize()).setHkdfHashType(a(aesCtrHmacStreamingParams.getHkdfHashType())).setHmacHashType(a(aesCtrHmacStreamingParams.getHmacParams().getHash())).setHmacTagSizeBytes(Integer.valueOf(aesCtrHmacStreamingParams.getHmacParams().getTagSize())).build();
    }

    public static HashType c(AesCtrHmacStreamingParameters.HashType hashType) throws GeneralSecurityException {
        if (AesCtrHmacStreamingParameters.HashType.SHA1.equals(hashType)) {
            return HashType.SHA1;
        }
        if (AesCtrHmacStreamingParameters.HashType.SHA256.equals(hashType)) {
            return HashType.SHA256;
        }
        if (AesCtrHmacStreamingParameters.HashType.SHA512.equals(hashType)) {
            return HashType.SHA512;
        }
        my1.i(hashType, "Unable to serialize HashType ");
        return null;
    }

    public static AesCtrHmacStreamingParams d(AesCtrHmacStreamingParameters aesCtrHmacStreamingParameters) {
        return AesCtrHmacStreamingParams.newBuilder().setCiphertextSegmentSize(aesCtrHmacStreamingParameters.getCiphertextSegmentSizeBytes()).setDerivedKeySize(aesCtrHmacStreamingParameters.getDerivedKeySizeBytes()).setHkdfHashType(c(aesCtrHmacStreamingParameters.getHkdfHashType())).setHmacParams(HmacParams.newBuilder().setHash(c(aesCtrHmacStreamingParameters.getHmacHashType())).setTagSize(aesCtrHmacStreamingParameters.getHmacTagSizeBytes())).build();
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
