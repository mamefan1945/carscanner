package com.google.crypto.tink.prf.internal;

import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.MutableSerializationRegistry;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.prf.AesCmacPrfKey;
import com.google.crypto.tink.prf.AesCmacPrfParameters;
import com.google.crypto.tink.util.Bytes;
import defpackage.z3;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesCmacPrfProtoSerialization {
    public static final ParametersSerializer a;
    public static final ParametersParser b;
    public static final KeySerializer c;
    public static final KeyParser d;

    static {
        Bytes bytesFromPrintableAscii = Util.toBytesFromPrintableAscii("type.googleapis.com/google.crypto.tink.AesCmacPrfKey");
        a = ParametersSerializer.create(new z3((byte) 7), AesCmacPrfParameters.class, ProtoParametersSerialization.class);
        b = ParametersParser.create(new z3((byte) 8), bytesFromPrintableAscii, ProtoParametersSerialization.class);
        c = KeySerializer.create(new z3((byte) 9), AesCmacPrfKey.class, ProtoKeySerialization.class);
        d = KeyParser.create(new z3((byte) 10), bytesFromPrintableAscii, ProtoKeySerialization.class);
    }

    private AesCmacPrfProtoSerialization() {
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
