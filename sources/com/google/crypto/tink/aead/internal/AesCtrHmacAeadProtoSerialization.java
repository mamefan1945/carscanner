package com.google.crypto.tink.aead.internal;

import com.google.crypto.tink.aead.AeadConfig;
import com.google.crypto.tink.aead.AesCtrHmacAeadKey;
import com.google.crypto.tink.aead.AesCtrHmacAeadParameters;
import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.MutableSerializationRegistry;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.proto.HashType;
import com.google.crypto.tink.proto.HmacParams;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.util.Bytes;
import defpackage.m4;
import defpackage.my1;
import defpackage.z3;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesCtrHmacAeadProtoSerialization {
    public static final ParametersSerializer a;
    public static final ParametersParser b;
    public static final KeySerializer c;
    public static final KeyParser d;

    static {
        Bytes bytesFromPrintableAscii = Util.toBytesFromPrintableAscii(AeadConfig.AES_CTR_HMAC_AEAD_TYPE_URL);
        a = ParametersSerializer.create(new z3((byte) 17), AesCtrHmacAeadParameters.class, ProtoParametersSerialization.class);
        b = ParametersParser.create(new z3((byte) 18), bytesFromPrintableAscii, ProtoParametersSerialization.class);
        c = KeySerializer.create(new z3((byte) 19), AesCtrHmacAeadKey.class, ProtoKeySerialization.class);
        d = KeyParser.create(new z3((byte) 20), bytesFromPrintableAscii, ProtoKeySerialization.class);
    }

    private AesCtrHmacAeadProtoSerialization() {
    }

    public static HmacParams a(AesCtrHmacAeadParameters aesCtrHmacAeadParameters) throws GeneralSecurityException {
        HashType hashType;
        HmacParams.Builder tagSize = HmacParams.newBuilder().setTagSize(aesCtrHmacAeadParameters.getTagSizeBytes());
        AesCtrHmacAeadParameters.HashType hashType2 = aesCtrHmacAeadParameters.getHashType();
        if (AesCtrHmacAeadParameters.HashType.SHA1.equals(hashType2)) {
            hashType = HashType.SHA1;
        } else if (AesCtrHmacAeadParameters.HashType.SHA224.equals(hashType2)) {
            hashType = HashType.SHA224;
        } else if (AesCtrHmacAeadParameters.HashType.SHA256.equals(hashType2)) {
            hashType = HashType.SHA256;
        } else if (AesCtrHmacAeadParameters.HashType.SHA384.equals(hashType2)) {
            hashType = HashType.SHA384;
        } else {
            if (!AesCtrHmacAeadParameters.HashType.SHA512.equals(hashType2)) {
                my1.i(hashType2, "Unable to serialize HashType ");
                return null;
            }
            hashType = HashType.SHA512;
        }
        return tagSize.setHash(hashType).build();
    }

    public static AesCtrHmacAeadParameters.HashType b(HashType hashType) throws GeneralSecurityException {
        int i = m4.b[hashType.ordinal()];
        if (i == 1) {
            return AesCtrHmacAeadParameters.HashType.SHA1;
        }
        if (i == 2) {
            return AesCtrHmacAeadParameters.HashType.SHA224;
        }
        if (i == 3) {
            return AesCtrHmacAeadParameters.HashType.SHA256;
        }
        if (i == 4) {
            return AesCtrHmacAeadParameters.HashType.SHA384;
        }
        if (i == 5) {
            return AesCtrHmacAeadParameters.HashType.SHA512;
        }
        throw new GeneralSecurityException("Unable to parse HashType: " + hashType.getNumber());
    }

    public static OutputPrefixType c(AesCtrHmacAeadParameters.Variant variant) throws GeneralSecurityException {
        if (AesCtrHmacAeadParameters.Variant.TINK.equals(variant)) {
            return OutputPrefixType.TINK;
        }
        if (AesCtrHmacAeadParameters.Variant.CRUNCHY.equals(variant)) {
            return OutputPrefixType.CRUNCHY;
        }
        if (AesCtrHmacAeadParameters.Variant.NO_PREFIX.equals(variant)) {
            return OutputPrefixType.RAW;
        }
        my1.i(variant, "Unable to serialize variant: ");
        return null;
    }

    public static AesCtrHmacAeadParameters.Variant d(OutputPrefixType outputPrefixType) throws GeneralSecurityException {
        int i = m4.a[outputPrefixType.ordinal()];
        if (i == 1) {
            return AesCtrHmacAeadParameters.Variant.TINK;
        }
        if (i == 2 || i == 3) {
            return AesCtrHmacAeadParameters.Variant.CRUNCHY;
        }
        if (i == 4) {
            return AesCtrHmacAeadParameters.Variant.NO_PREFIX;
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
