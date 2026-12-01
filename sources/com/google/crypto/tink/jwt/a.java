package com.google.crypto.tink.jwt;

import com.google.crypto.tink.internal.BigIntegerEncoding;
import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.proto.JwtEcdsaAlgorithm;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.util.Bytes;
import defpackage.gi0;
import defpackage.my1;
import defpackage.p5;
import defpackage.po0;
import defpackage.qo0;
import java.security.GeneralSecurityException;
import java.security.spec.ECPoint;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class a {
    public static final ParametersSerializer a;
    public static final ParametersParser b;
    public static final KeySerializer c;
    public static final KeyParser d;
    public static final KeySerializer e;
    public static final KeyParser f;

    static {
        Bytes bytesFromPrintableAscii = Util.toBytesFromPrintableAscii("type.googleapis.com/google.crypto.tink.JwtEcdsaPrivateKey");
        Bytes bytesFromPrintableAscii2 = Util.toBytesFromPrintableAscii("type.googleapis.com/google.crypto.tink.JwtEcdsaPublicKey");
        a = ParametersSerializer.create(new gi0((byte) 28), JwtEcdsaParameters.class, ProtoParametersSerialization.class);
        b = ParametersParser.create(new gi0((byte) 29), bytesFromPrintableAscii, ProtoParametersSerialization.class);
        c = KeySerializer.create(new qo0((byte) 0), JwtEcdsaPublicKey.class, ProtoKeySerialization.class);
        d = KeyParser.create(new qo0((byte) 1), bytesFromPrintableAscii2, ProtoKeySerialization.class);
        e = KeySerializer.create(new qo0((byte) 2), JwtEcdsaPrivateKey.class, ProtoKeySerialization.class);
        f = KeyParser.create(new qo0((byte) 3), bytesFromPrintableAscii, ProtoKeySerialization.class);
    }

    public static int a(JwtEcdsaParameters.Algorithm algorithm) throws GeneralSecurityException {
        if (algorithm.equals(JwtEcdsaParameters.Algorithm.ES256)) {
            return 33;
        }
        if (algorithm == JwtEcdsaParameters.Algorithm.ES384) {
            return 49;
        }
        if (algorithm == JwtEcdsaParameters.Algorithm.ES512) {
            return 67;
        }
        my1.i(algorithm, "Unknown algorithm: ");
        return 0;
    }

    public static JwtEcdsaPublicKey b(com.google.crypto.tink.proto.JwtEcdsaPublicKey jwtEcdsaPublicKey, OutputPrefixType outputPrefixType, Integer num) throws GeneralSecurityException {
        if (jwtEcdsaPublicKey.getVersion() != 0) {
            p5.j("Only version 0 keys are accepted");
            return null;
        }
        JwtEcdsaParameters.Builder builder = JwtEcdsaParameters.builder();
        JwtEcdsaPublicKey.Builder builder2 = JwtEcdsaPublicKey.builder();
        if (outputPrefixType.equals(OutputPrefixType.TINK)) {
            if (jwtEcdsaPublicKey.hasCustomKid()) {
                p5.j("Keys serialized with OutputPrefixType TINK should not have a custom kid");
                return null;
            }
            if (num == null) {
                p5.j("Keys serialized with OutputPrefixType TINK need an ID Requirement");
                return null;
            }
            builder.setKidStrategy(JwtEcdsaParameters.KidStrategy.BASE64_ENCODED_KEY_ID);
            builder2.setIdRequirement(num);
        } else if (outputPrefixType.equals(OutputPrefixType.RAW)) {
            if (jwtEcdsaPublicKey.hasCustomKid()) {
                builder.setKidStrategy(JwtEcdsaParameters.KidStrategy.CUSTOM);
                builder2.setCustomKid(jwtEcdsaPublicKey.getCustomKid().getValue());
            } else {
                builder.setKidStrategy(JwtEcdsaParameters.KidStrategy.IGNORED);
            }
        }
        builder.setAlgorithm(d(jwtEcdsaPublicKey.getAlgorithm()));
        builder2.setPublicPoint(new ECPoint(BigIntegerEncoding.fromUnsignedBigEndianBytes(jwtEcdsaPublicKey.getX().toByteArray()), BigIntegerEncoding.fromUnsignedBigEndianBytes(jwtEcdsaPublicKey.getY().toByteArray())));
        return builder2.setParameters(builder.build()).build();
    }

    public static com.google.crypto.tink.proto.JwtEcdsaPublicKey c(JwtEcdsaPublicKey jwtEcdsaPublicKey) throws GeneralSecurityException {
        int iA = a(jwtEcdsaPublicKey.getParameters().getAlgorithm());
        ECPoint publicPoint = jwtEcdsaPublicKey.getPublicPoint();
        com.google.crypto.tink.proto.JwtEcdsaPublicKey.Builder y = com.google.crypto.tink.proto.JwtEcdsaPublicKey.newBuilder().setVersion(0).setAlgorithm(e(jwtEcdsaPublicKey.getParameters().getAlgorithm())).setX(ByteString.copyFrom(BigIntegerEncoding.toBigEndianBytesOfFixedLength(publicPoint.getAffineX(), iA))).setY(ByteString.copyFrom(BigIntegerEncoding.toBigEndianBytesOfFixedLength(publicPoint.getAffineY(), iA)));
        if (jwtEcdsaPublicKey.getParameters().getKidStrategy().equals(JwtEcdsaParameters.KidStrategy.CUSTOM)) {
            y.setCustomKid(com.google.crypto.tink.proto.JwtEcdsaPublicKey.CustomKid.newBuilder().setValue((String) jwtEcdsaPublicKey.getKid().get()).build());
        }
        return y.build();
    }

    public static JwtEcdsaParameters.Algorithm d(JwtEcdsaAlgorithm jwtEcdsaAlgorithm) throws GeneralSecurityException {
        int i = po0.a[jwtEcdsaAlgorithm.ordinal()];
        if (i == 1) {
            return JwtEcdsaParameters.Algorithm.ES256;
        }
        if (i == 2) {
            return JwtEcdsaParameters.Algorithm.ES384;
        }
        if (i == 3) {
            return JwtEcdsaParameters.Algorithm.ES512;
        }
        throw new GeneralSecurityException("Unable to parse algorithm: " + jwtEcdsaAlgorithm.getNumber());
    }

    public static JwtEcdsaAlgorithm e(JwtEcdsaParameters.Algorithm algorithm) throws GeneralSecurityException {
        if (JwtEcdsaParameters.Algorithm.ES256.equals(algorithm)) {
            return JwtEcdsaAlgorithm.ES256;
        }
        if (JwtEcdsaParameters.Algorithm.ES384.equals(algorithm)) {
            return JwtEcdsaAlgorithm.ES384;
        }
        if (JwtEcdsaParameters.Algorithm.ES512.equals(algorithm)) {
            return JwtEcdsaAlgorithm.ES512;
        }
        my1.i(algorithm, "Unable to serialize algorithm: ");
        return null;
    }
}
