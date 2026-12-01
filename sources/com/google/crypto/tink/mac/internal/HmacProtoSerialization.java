package com.google.crypto.tink.mac.internal;

import com.google.crypto.tink.internal.EnumTypeProtoConverter;
import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.MutableSerializationRegistry;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.mac.HmacKey;
import com.google.crypto.tink.mac.HmacParameters;
import com.google.crypto.tink.mac.MacConfig;
import com.google.crypto.tink.proto.HashType;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.util.Bytes;
import defpackage.gi0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class HmacProtoSerialization {
    public static final EnumTypeProtoConverter a;
    public static final EnumTypeProtoConverter b;
    public static final ParametersSerializer c;
    public static final ParametersParser d;
    public static final KeySerializer e;
    public static final KeyParser f;

    static {
        Bytes bytesFromPrintableAscii = Util.toBytesFromPrintableAscii(MacConfig.HMAC_TYPE_URL);
        a = EnumTypeProtoConverter.builder().add(OutputPrefixType.RAW, HmacParameters.Variant.NO_PREFIX).add(OutputPrefixType.TINK, HmacParameters.Variant.TINK).add(OutputPrefixType.LEGACY, HmacParameters.Variant.LEGACY).add(OutputPrefixType.CRUNCHY, HmacParameters.Variant.CRUNCHY).build();
        b = EnumTypeProtoConverter.builder().add(HashType.SHA1, HmacParameters.HashType.SHA1).add(HashType.SHA224, HmacParameters.HashType.SHA224).add(HashType.SHA256, HmacParameters.HashType.SHA256).add(HashType.SHA384, HmacParameters.HashType.SHA384).add(HashType.SHA512, HmacParameters.HashType.SHA512).build();
        c = ParametersSerializer.create(new gi0((byte) 8), HmacParameters.class, ProtoParametersSerialization.class);
        d = ParametersParser.create(new gi0((byte) 9), bytesFromPrintableAscii, ProtoParametersSerialization.class);
        e = KeySerializer.create(new gi0((byte) 10), HmacKey.class, ProtoKeySerialization.class);
        f = KeyParser.create(new gi0((byte) 11), bytesFromPrintableAscii, ProtoKeySerialization.class);
    }

    private HmacProtoSerialization() {
    }

    public static void register(MutableSerializationRegistry mutableSerializationRegistry) {
        mutableSerializationRegistry.registerParametersSerializer(c);
        mutableSerializationRegistry.registerParametersParser(d);
        mutableSerializationRegistry.registerKeySerializer(e);
        mutableSerializationRegistry.registerKeyParser(f);
    }

    public static void register() {
        register(MutableSerializationRegistry.globalInstance());
    }
}
