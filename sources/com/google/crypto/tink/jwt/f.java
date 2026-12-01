package com.google.crypto.tink.jwt;

import com.google.crypto.tink.SecretKeyAccess;
import com.google.crypto.tink.internal.BigIntegerEncoding;
import com.google.crypto.tink.internal.EnumTypeProtoConverter;
import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.proto.JwtRsaSsaPkcs1Algorithm;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.util.Bytes;
import com.google.crypto.tink.util.SecretBigInteger;
import defpackage.b2;
import defpackage.p5;
import defpackage.qo0;
import java.math.BigInteger;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class f {
    public static final ParametersSerializer a;
    public static final ParametersParser b;
    public static final KeySerializer c;
    public static final KeyParser d;
    public static final KeySerializer e;
    public static final KeyParser f;
    public static final EnumTypeProtoConverter g;

    static {
        Bytes bytesFromPrintableAscii = Util.toBytesFromPrintableAscii("type.googleapis.com/google.crypto.tink.JwtRsaSsaPkcs1PrivateKey");
        Bytes bytesFromPrintableAscii2 = Util.toBytesFromPrintableAscii("type.googleapis.com/google.crypto.tink.JwtRsaSsaPkcs1PublicKey");
        a = ParametersSerializer.create(new qo0((byte) 14), JwtRsaSsaPkcs1Parameters.class, ProtoParametersSerialization.class);
        b = ParametersParser.create(new qo0((byte) 15), bytesFromPrintableAscii, ProtoParametersSerialization.class);
        c = KeySerializer.create(new qo0((byte) 16), JwtRsaSsaPkcs1PublicKey.class, ProtoKeySerialization.class);
        d = KeyParser.create(new qo0((byte) 17), bytesFromPrintableAscii2, ProtoKeySerialization.class);
        e = KeySerializer.create(new qo0((byte) 18), JwtRsaSsaPkcs1PrivateKey.class, ProtoKeySerialization.class);
        f = KeyParser.create(new qo0((byte) 19), bytesFromPrintableAscii, ProtoKeySerialization.class);
        g = EnumTypeProtoConverter.builder().add(JwtRsaSsaPkcs1Algorithm.RS256, JwtRsaSsaPkcs1Parameters.Algorithm.RS256).add(JwtRsaSsaPkcs1Algorithm.RS384, JwtRsaSsaPkcs1Parameters.Algorithm.RS384).add(JwtRsaSsaPkcs1Algorithm.RS512, JwtRsaSsaPkcs1Parameters.Algorithm.RS512).build();
    }

    public static SecretBigInteger a(ByteString byteString, SecretKeyAccess secretKeyAccess) {
        return SecretBigInteger.fromBigInteger(BigIntegerEncoding.fromUnsignedBigEndianBytes(byteString.toByteArray()), secretKeyAccess);
    }

    public static ByteString b(SecretBigInteger secretBigInteger, SecretKeyAccess secretKeyAccess) {
        return ByteString.copyFrom(BigIntegerEncoding.toBigEndianBytes(secretBigInteger.getBigInteger(secretKeyAccess)));
    }

    public static com.google.crypto.tink.proto.JwtRsaSsaPkcs1PublicKey c(JwtRsaSsaPkcs1PublicKey jwtRsaSsaPkcs1PublicKey) {
        com.google.crypto.tink.proto.JwtRsaSsaPkcs1PublicKey.Builder e2 = com.google.crypto.tink.proto.JwtRsaSsaPkcs1PublicKey.newBuilder().setVersion(0).setAlgorithm((JwtRsaSsaPkcs1Algorithm) g.toProtoEnum(jwtRsaSsaPkcs1PublicKey.getParameters().getAlgorithm())).setN(ByteString.copyFrom(BigIntegerEncoding.toBigEndianBytes(jwtRsaSsaPkcs1PublicKey.getModulus()))).setE(ByteString.copyFrom(BigIntegerEncoding.toBigEndianBytes(jwtRsaSsaPkcs1PublicKey.getParameters().getPublicExponent())));
        if (jwtRsaSsaPkcs1PublicKey.getParameters().getKidStrategy().equals(JwtRsaSsaPkcs1Parameters.KidStrategy.CUSTOM)) {
            e2.setCustomKid(com.google.crypto.tink.proto.JwtRsaSsaPkcs1PublicKey.CustomKid.newBuilder().setValue((String) jwtRsaSsaPkcs1PublicKey.getKid().get()).build());
        }
        return e2.build();
    }

    public static JwtRsaSsaPkcs1PublicKey d(com.google.crypto.tink.proto.JwtRsaSsaPkcs1PublicKey jwtRsaSsaPkcs1PublicKey, OutputPrefixType outputPrefixType, Integer num) {
        e(jwtRsaSsaPkcs1PublicKey.getVersion());
        JwtRsaSsaPkcs1Parameters.Builder builder = JwtRsaSsaPkcs1Parameters.builder();
        JwtRsaSsaPkcs1PublicKey.Builder builder2 = JwtRsaSsaPkcs1PublicKey.builder();
        if (outputPrefixType.equals(OutputPrefixType.TINK)) {
            if (jwtRsaSsaPkcs1PublicKey.hasCustomKid()) {
                p5.j("Keys serialized with OutputPrefixType TINK should not have a custom kid");
                return null;
            }
            if (num == null) {
                p5.j("Keys serialized with OutputPrefixType TINK need an ID Requirement");
                return null;
            }
            builder.setKidStrategy(JwtRsaSsaPkcs1Parameters.KidStrategy.BASE64_ENCODED_KEY_ID);
            builder2.setIdRequirement(num);
        } else if (outputPrefixType.equals(OutputPrefixType.RAW)) {
            if (jwtRsaSsaPkcs1PublicKey.hasCustomKid()) {
                builder.setKidStrategy(JwtRsaSsaPkcs1Parameters.KidStrategy.CUSTOM);
                builder2.setCustomKid(jwtRsaSsaPkcs1PublicKey.getCustomKid().getValue());
            } else {
                builder.setKidStrategy(JwtRsaSsaPkcs1Parameters.KidStrategy.IGNORED);
            }
        }
        BigInteger bigIntegerFromUnsignedBigEndianBytes = BigIntegerEncoding.fromUnsignedBigEndianBytes(jwtRsaSsaPkcs1PublicKey.getN().toByteArray());
        builder.setAlgorithm((JwtRsaSsaPkcs1Parameters.Algorithm) g.fromProtoEnum(jwtRsaSsaPkcs1PublicKey.getAlgorithm())).setPublicExponent(BigIntegerEncoding.fromUnsignedBigEndianBytes(jwtRsaSsaPkcs1PublicKey.getE().toByteArray())).setModulusSizeBits(bigIntegerFromUnsignedBigEndianBytes.bitLength());
        builder2.setModulus(bigIntegerFromUnsignedBigEndianBytes).setParameters(builder.build());
        return builder2.build();
    }

    public static void e(int i) {
        if (i != 0) {
            throw new GeneralSecurityException(b2.j(i, "Parsing failed: unknown version "));
        }
    }
}
