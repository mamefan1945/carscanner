package com.google.crypto.tink.prf.internal;

import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.MutableSerializationRegistry;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.prf.HmacPrfKey;
import com.google.crypto.tink.prf.HmacPrfParameters;
import com.google.crypto.tink.proto.HashType;
import com.google.crypto.tink.proto.HmacPrfParams;
import com.google.crypto.tink.util.Bytes;
import defpackage.gi0;
import defpackage.li0;
import defpackage.my1;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class HmacPrfProtoSerialization {
    public static final ParametersSerializer a;
    public static final ParametersParser b;
    public static final KeySerializer c;
    public static final KeyParser d;

    static {
        Bytes bytesFromPrintableAscii = Util.toBytesFromPrintableAscii("type.googleapis.com/google.crypto.tink.HmacPrfKey");
        a = ParametersSerializer.create(new gi0((byte) 4), HmacPrfParameters.class, ProtoParametersSerialization.class);
        b = ParametersParser.create(new gi0((byte) 5), bytesFromPrintableAscii, ProtoParametersSerialization.class);
        c = KeySerializer.create(new gi0((byte) 6), HmacPrfKey.class, ProtoKeySerialization.class);
        d = KeyParser.create(new gi0((byte) 7), bytesFromPrintableAscii, ProtoKeySerialization.class);
    }

    private HmacPrfProtoSerialization() {
    }

    public static HmacPrfParams a(HmacPrfParameters hmacPrfParameters) throws GeneralSecurityException {
        HashType hashType;
        HmacPrfParams.Builder builderNewBuilder = HmacPrfParams.newBuilder();
        HmacPrfParameters.HashType hashType2 = hmacPrfParameters.getHashType();
        if (HmacPrfParameters.HashType.SHA1.equals(hashType2)) {
            hashType = HashType.SHA1;
        } else if (HmacPrfParameters.HashType.SHA224.equals(hashType2)) {
            hashType = HashType.SHA224;
        } else if (HmacPrfParameters.HashType.SHA256.equals(hashType2)) {
            hashType = HashType.SHA256;
        } else if (HmacPrfParameters.HashType.SHA384.equals(hashType2)) {
            hashType = HashType.SHA384;
        } else {
            if (!HmacPrfParameters.HashType.SHA512.equals(hashType2)) {
                my1.i(hashType2, "Unable to serialize HashType ");
                return null;
            }
            hashType = HashType.SHA512;
        }
        return builderNewBuilder.setHash(hashType).build();
    }

    public static HmacPrfParameters.HashType b(HashType hashType) throws GeneralSecurityException {
        int i = li0.a[hashType.ordinal()];
        if (i == 1) {
            return HmacPrfParameters.HashType.SHA1;
        }
        if (i == 2) {
            return HmacPrfParameters.HashType.SHA224;
        }
        if (i == 3) {
            return HmacPrfParameters.HashType.SHA256;
        }
        if (i == 4) {
            return HmacPrfParameters.HashType.SHA384;
        }
        if (i == 5) {
            return HmacPrfParameters.HashType.SHA512;
        }
        throw new GeneralSecurityException("Unable to parse HashType: " + hashType.getNumber());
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
