package com.google.crypto.tink.aead.internal;

import com.google.crypto.tink.aead.AeadConfig;
import com.google.crypto.tink.aead.XChaCha20Poly1305Key;
import com.google.crypto.tink.aead.XChaCha20Poly1305Parameters;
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
import defpackage.my1;
import defpackage.ti2;
import defpackage.ui2;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class XChaCha20Poly1305ProtoSerialization {
    public static final ParametersSerializer a;
    public static final ParametersParser b;
    public static final KeySerializer c;
    public static final KeyParser d;

    static {
        Bytes bytesFromPrintableAscii = Util.toBytesFromPrintableAscii(AeadConfig.XCHACHA20_POLY1305_TYPE_URL);
        a = ParametersSerializer.create(new my1((byte) 28), XChaCha20Poly1305Parameters.class, ProtoParametersSerialization.class);
        b = ParametersParser.create(new my1((byte) 29), bytesFromPrintableAscii, ProtoParametersSerialization.class);
        c = KeySerializer.create(new ui2(), XChaCha20Poly1305Key.class, ProtoKeySerialization.class);
        d = KeyParser.create(new ui2(), bytesFromPrintableAscii, ProtoKeySerialization.class);
    }

    private XChaCha20Poly1305ProtoSerialization() {
    }

    public static OutputPrefixType a(XChaCha20Poly1305Parameters.Variant variant) throws GeneralSecurityException {
        if (XChaCha20Poly1305Parameters.Variant.TINK.equals(variant)) {
            return OutputPrefixType.TINK;
        }
        if (XChaCha20Poly1305Parameters.Variant.CRUNCHY.equals(variant)) {
            return OutputPrefixType.CRUNCHY;
        }
        if (XChaCha20Poly1305Parameters.Variant.NO_PREFIX.equals(variant)) {
            return OutputPrefixType.RAW;
        }
        my1.i(variant, "Unable to serialize variant: ");
        return null;
    }

    public static XChaCha20Poly1305Parameters.Variant b(OutputPrefixType outputPrefixType) throws GeneralSecurityException {
        int i = ti2.a[outputPrefixType.ordinal()];
        if (i == 1) {
            return XChaCha20Poly1305Parameters.Variant.TINK;
        }
        if (i == 2 || i == 3) {
            return XChaCha20Poly1305Parameters.Variant.CRUNCHY;
        }
        if (i == 4) {
            return XChaCha20Poly1305Parameters.Variant.NO_PREFIX;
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

    public static void register(SerializationRegistry.Builder builder) {
        builder.registerParametersSerializer(a);
        builder.registerParametersParser(b);
        builder.registerKeySerializer(c);
        builder.registerKeyParser(d);
    }
}
