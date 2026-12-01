package com.google.crypto.tink.aead.internal;

import com.google.crypto.tink.aead.AeadConfig;
import com.google.crypto.tink.aead.ChaCha20Poly1305Key;
import com.google.crypto.tink.aead.ChaCha20Poly1305Parameters;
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
import defpackage.uk;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ChaCha20Poly1305ProtoSerialization {
    public static final ParametersSerializer a;
    public static final ParametersParser b;
    public static final KeySerializer c;
    public static final KeyParser d;

    static {
        Bytes bytesFromPrintableAscii = Util.toBytesFromPrintableAscii(AeadConfig.CHACHA20_POLY1305_TYPE_URL);
        a = ParametersSerializer.create(new p5((byte) 21), ChaCha20Poly1305Parameters.class, ProtoParametersSerialization.class);
        b = ParametersParser.create(new p5((byte) 22), bytesFromPrintableAscii, ProtoParametersSerialization.class);
        c = KeySerializer.create(new p5((byte) 23), ChaCha20Poly1305Key.class, ProtoKeySerialization.class);
        d = KeyParser.create(new p5((byte) 24), bytesFromPrintableAscii, ProtoKeySerialization.class);
    }

    private ChaCha20Poly1305ProtoSerialization() {
    }

    public static OutputPrefixType a(ChaCha20Poly1305Parameters.Variant variant) throws GeneralSecurityException {
        if (ChaCha20Poly1305Parameters.Variant.TINK.equals(variant)) {
            return OutputPrefixType.TINK;
        }
        if (ChaCha20Poly1305Parameters.Variant.CRUNCHY.equals(variant)) {
            return OutputPrefixType.CRUNCHY;
        }
        if (ChaCha20Poly1305Parameters.Variant.NO_PREFIX.equals(variant)) {
            return OutputPrefixType.RAW;
        }
        my1.i(variant, "Unable to serialize variant: ");
        return null;
    }

    public static ChaCha20Poly1305Parameters.Variant b(OutputPrefixType outputPrefixType) throws GeneralSecurityException {
        int i = uk.a[outputPrefixType.ordinal()];
        if (i == 1) {
            return ChaCha20Poly1305Parameters.Variant.TINK;
        }
        if (i == 2 || i == 3) {
            return ChaCha20Poly1305Parameters.Variant.CRUNCHY;
        }
        if (i == 4) {
            return ChaCha20Poly1305Parameters.Variant.NO_PREFIX;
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
