package com.google.crypto.tink.aead;

import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.util.Bytes;
import defpackage.kq0;
import defpackage.mr0;
import defpackage.my1;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class a {
    public static final ParametersSerializer a;
    public static final ParametersParser b;
    public static final KeySerializer c;
    public static final KeyParser d;

    static {
        Bytes bytesFromPrintableAscii = Util.toBytesFromPrintableAscii(AeadConfig.KMS_AEAD_TYPE_URL);
        a = ParametersSerializer.create(new kq0((byte) 5), LegacyKmsAeadParameters.class, ProtoParametersSerialization.class);
        b = ParametersParser.create(new kq0((byte) 6), bytesFromPrintableAscii, ProtoParametersSerialization.class);
        c = KeySerializer.create(new kq0((byte) 7), LegacyKmsAeadKey.class, ProtoKeySerialization.class);
        d = KeyParser.create(new kq0((byte) 8), bytesFromPrintableAscii, ProtoKeySerialization.class);
    }

    public static OutputPrefixType a(LegacyKmsAeadParameters.Variant variant) throws GeneralSecurityException {
        if (LegacyKmsAeadParameters.Variant.TINK.equals(variant)) {
            return OutputPrefixType.TINK;
        }
        if (LegacyKmsAeadParameters.Variant.NO_PREFIX.equals(variant)) {
            return OutputPrefixType.RAW;
        }
        my1.i(variant, "Unable to serialize variant: ");
        return null;
    }

    public static LegacyKmsAeadParameters.Variant b(OutputPrefixType outputPrefixType) throws GeneralSecurityException {
        int i = mr0.a[outputPrefixType.ordinal()];
        if (i == 1) {
            return LegacyKmsAeadParameters.Variant.TINK;
        }
        if (i == 2) {
            return LegacyKmsAeadParameters.Variant.NO_PREFIX;
        }
        throw new GeneralSecurityException("Unable to parse OutputPrefixType: " + outputPrefixType.getNumber());
    }
}
