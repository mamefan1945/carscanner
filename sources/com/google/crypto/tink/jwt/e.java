package com.google.crypto.tink.jwt;

import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.proto.JwtHmacAlgorithm;
import com.google.crypto.tink.util.Bytes;
import defpackage.my1;
import defpackage.qo0;
import defpackage.xo0;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class e {
    public static final ParametersSerializer a;
    public static final ParametersParser b;
    public static final KeySerializer c;
    public static final KeyParser d;

    static {
        Bytes bytesFromPrintableAscii = Util.toBytesFromPrintableAscii("type.googleapis.com/google.crypto.tink.JwtHmacKey");
        a = ParametersSerializer.create(new qo0((byte) 10), JwtHmacParameters.class, ProtoParametersSerialization.class);
        b = ParametersParser.create(new qo0((byte) 11), bytesFromPrintableAscii, ProtoParametersSerialization.class);
        c = KeySerializer.create(new qo0((byte) 12), JwtHmacKey.class, ProtoKeySerialization.class);
        d = KeyParser.create(new qo0((byte) 13), bytesFromPrintableAscii, ProtoKeySerialization.class);
    }

    public static JwtHmacParameters.Algorithm a(JwtHmacAlgorithm jwtHmacAlgorithm) throws GeneralSecurityException {
        int i = xo0.a[jwtHmacAlgorithm.ordinal()];
        if (i == 1) {
            return JwtHmacParameters.Algorithm.HS256;
        }
        if (i == 2) {
            return JwtHmacParameters.Algorithm.HS384;
        }
        if (i == 3) {
            return JwtHmacParameters.Algorithm.HS512;
        }
        throw new GeneralSecurityException("Unable to parse HashType: " + jwtHmacAlgorithm.getNumber());
    }

    public static JwtHmacAlgorithm b(JwtHmacParameters.Algorithm algorithm) throws GeneralSecurityException {
        if (JwtHmacParameters.Algorithm.HS256.equals(algorithm)) {
            return JwtHmacAlgorithm.HS256;
        }
        if (JwtHmacParameters.Algorithm.HS384.equals(algorithm)) {
            return JwtHmacAlgorithm.HS384;
        }
        if (JwtHmacParameters.Algorithm.HS512.equals(algorithm)) {
            return JwtHmacAlgorithm.HS512;
        }
        my1.i(algorithm, "Unable to serialize HashType ");
        return null;
    }
}
