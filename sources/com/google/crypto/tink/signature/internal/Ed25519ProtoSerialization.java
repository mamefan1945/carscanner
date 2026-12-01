package com.google.crypto.tink.signature.internal;

import com.google.crypto.tink.internal.EnumTypeProtoConverter;
import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.MutableSerializationRegistry;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.signature.Ed25519Parameters;
import com.google.crypto.tink.signature.Ed25519PrivateKey;
import com.google.crypto.tink.signature.Ed25519PublicKey;
import com.google.crypto.tink.signature.SignatureConfig;
import com.google.crypto.tink.util.Bytes;
import defpackage.v20;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Ed25519ProtoSerialization {
    public static final ParametersSerializer a;
    public static final ParametersParser b;
    public static final KeySerializer c;
    public static final KeyParser d;
    public static final KeySerializer e;
    public static final KeyParser f;
    public static final EnumTypeProtoConverter g;

    static {
        Bytes bytesFromPrintableAscii = Util.toBytesFromPrintableAscii(SignatureConfig.ED25519_PRIVATE_KEY_TYPE_URL);
        Bytes bytesFromPrintableAscii2 = Util.toBytesFromPrintableAscii(SignatureConfig.ED25519_PUBLIC_KEY_TYPE_URL);
        a = ParametersSerializer.create(new v20((byte) 8), Ed25519Parameters.class, ProtoParametersSerialization.class);
        b = ParametersParser.create(new v20((byte) 9), bytesFromPrintableAscii, ProtoParametersSerialization.class);
        c = KeySerializer.create(new v20((byte) 10), Ed25519PublicKey.class, ProtoKeySerialization.class);
        d = KeyParser.create(new v20((byte) 11), bytesFromPrintableAscii2, ProtoKeySerialization.class);
        e = KeySerializer.create(new v20((byte) 12), Ed25519PrivateKey.class, ProtoKeySerialization.class);
        f = KeyParser.create(new v20((byte) 13), bytesFromPrintableAscii, ProtoKeySerialization.class);
        g = EnumTypeProtoConverter.builder().add(OutputPrefixType.RAW, Ed25519Parameters.Variant.NO_PREFIX).add(OutputPrefixType.TINK, Ed25519Parameters.Variant.TINK).add(OutputPrefixType.CRUNCHY, Ed25519Parameters.Variant.CRUNCHY).add(OutputPrefixType.LEGACY, Ed25519Parameters.Variant.LEGACY).build();
    }

    private Ed25519ProtoSerialization() {
    }

    public static void register(MutableSerializationRegistry mutableSerializationRegistry) {
        mutableSerializationRegistry.registerParametersSerializer(a);
        mutableSerializationRegistry.registerParametersParser(b);
        mutableSerializationRegistry.registerKeySerializer(c);
        mutableSerializationRegistry.registerKeyParser(d);
        mutableSerializationRegistry.registerKeySerializer(e);
        mutableSerializationRegistry.registerKeyParser(f);
    }

    public static void register() {
        register(MutableSerializationRegistry.globalInstance());
    }
}
