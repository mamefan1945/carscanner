package com.google.crypto.tink.daead.internal;

import com.google.crypto.tink.daead.AesSivKey;
import com.google.crypto.tink.daead.AesSivParameters;
import com.google.crypto.tink.daead.DeterministicAeadConfig;
import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.MutableSerializationRegistry;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.util.Bytes;
import defpackage.my1;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Collections;
import java.util.EnumMap;
import java.util.HashMap;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesSivProtoSerialization {
    public static final ParametersSerializer a;
    public static final ParametersParser b;
    public static final KeySerializer c;
    public static final KeyParser d;
    public static final Map e;
    public static final Map f;

    static {
        Bytes bytesFromPrintableAscii = Util.toBytesFromPrintableAscii(DeterministicAeadConfig.AES_SIV_TYPE_URL);
        a = ParametersSerializer.create(new p5((byte) 5), AesSivParameters.class, ProtoParametersSerialization.class);
        b = ParametersParser.create(new p5((byte) 6), bytesFromPrintableAscii, ProtoParametersSerialization.class);
        c = KeySerializer.create(new p5((byte) 7), AesSivKey.class, ProtoKeySerialization.class);
        d = KeyParser.create(new p5((byte) 8), bytesFromPrintableAscii, ProtoKeySerialization.class);
        HashMap map = new HashMap();
        AesSivParameters.Variant variant = AesSivParameters.Variant.NO_PREFIX;
        OutputPrefixType outputPrefixType = OutputPrefixType.RAW;
        map.put(variant, outputPrefixType);
        AesSivParameters.Variant variant2 = AesSivParameters.Variant.TINK;
        OutputPrefixType outputPrefixType2 = OutputPrefixType.TINK;
        map.put(variant2, outputPrefixType2);
        AesSivParameters.Variant variant3 = AesSivParameters.Variant.CRUNCHY;
        OutputPrefixType outputPrefixType3 = OutputPrefixType.CRUNCHY;
        map.put(variant3, outputPrefixType3);
        e = Collections.unmodifiableMap(map);
        EnumMap enumMap = new EnumMap(OutputPrefixType.class);
        enumMap.put(outputPrefixType, variant);
        enumMap.put(outputPrefixType2, variant2);
        enumMap.put(outputPrefixType3, variant3);
        enumMap.put(OutputPrefixType.LEGACY, variant3);
        f = Collections.unmodifiableMap(enumMap);
    }

    private AesSivProtoSerialization() {
    }

    public static OutputPrefixType a(AesSivParameters.Variant variant) throws GeneralSecurityException {
        Map map = e;
        if (map.containsKey(variant)) {
            return (OutputPrefixType) map.get(variant);
        }
        my1.i(variant, "Unable to serialize variant: ");
        return null;
    }

    public static AesSivParameters.Variant b(OutputPrefixType outputPrefixType) throws GeneralSecurityException {
        Map map = f;
        if (map.containsKey(outputPrefixType)) {
            return (AesSivParameters.Variant) map.get(outputPrefixType);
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
