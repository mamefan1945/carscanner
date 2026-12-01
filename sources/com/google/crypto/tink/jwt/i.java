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
import com.google.crypto.tink.proto.JwtRsaSsaPssAlgorithm;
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
public abstract class i {
    public static final ParametersSerializer a;
    public static final ParametersParser b;
    public static final KeySerializer c;
    public static final KeyParser d;
    public static final KeySerializer e;
    public static final KeyParser f;
    public static final EnumTypeProtoConverter g;

    static {
        Bytes bytesFromPrintableAscii = Util.toBytesFromPrintableAscii("type.googleapis.com/google.crypto.tink.JwtRsaSsaPssPrivateKey");
        Bytes bytesFromPrintableAscii2 = Util.toBytesFromPrintableAscii("type.googleapis.com/google.crypto.tink.JwtRsaSsaPssPublicKey");
        a = ParametersSerializer.create(new qo0((byte) 22), JwtRsaSsaPssParameters.class, ProtoParametersSerialization.class);
        b = ParametersParser.create(new qo0((byte) 23), bytesFromPrintableAscii, ProtoParametersSerialization.class);
        c = KeySerializer.create(new qo0((byte) 24), JwtRsaSsaPssPublicKey.class, ProtoKeySerialization.class);
        d = KeyParser.create(new qo0((byte) 25), bytesFromPrintableAscii2, ProtoKeySerialization.class);
        e = KeySerializer.create(new qo0((byte) 26), JwtRsaSsaPssPrivateKey.class, ProtoKeySerialization.class);
        f = KeyParser.create(new qo0((byte) 27), bytesFromPrintableAscii, ProtoKeySerialization.class);
        g = EnumTypeProtoConverter.builder().add(JwtRsaSsaPssAlgorithm.PS256, JwtRsaSsaPssParameters.Algorithm.PS256).add(JwtRsaSsaPssAlgorithm.PS384, JwtRsaSsaPssParameters.Algorithm.PS384).add(JwtRsaSsaPssAlgorithm.PS512, JwtRsaSsaPssParameters.Algorithm.PS512).build();
    }

    public static SecretBigInteger a(ByteString byteString, SecretKeyAccess secretKeyAccess) {
        return SecretBigInteger.fromBigInteger(BigIntegerEncoding.fromUnsignedBigEndianBytes(byteString.toByteArray()), secretKeyAccess);
    }

    public static ByteString b(SecretBigInteger secretBigInteger, SecretKeyAccess secretKeyAccess) {
        return ByteString.copyFrom(BigIntegerEncoding.toBigEndianBytes(secretBigInteger.getBigInteger(secretKeyAccess)));
    }

    public static com.google.crypto.tink.proto.JwtRsaSsaPssPublicKey c(JwtRsaSsaPssPublicKey jwtRsaSsaPssPublicKey) {
        com.google.crypto.tink.proto.JwtRsaSsaPssPublicKey.Builder e2 = com.google.crypto.tink.proto.JwtRsaSsaPssPublicKey.newBuilder().setVersion(0).setAlgorithm((JwtRsaSsaPssAlgorithm) g.toProtoEnum(jwtRsaSsaPssPublicKey.getParameters().getAlgorithm())).setN(ByteString.copyFrom(BigIntegerEncoding.toBigEndianBytes(jwtRsaSsaPssPublicKey.getModulus()))).setE(ByteString.copyFrom(BigIntegerEncoding.toBigEndianBytes(jwtRsaSsaPssPublicKey.getParameters().getPublicExponent())));
        if (jwtRsaSsaPssPublicKey.getParameters().getKidStrategy().equals(JwtRsaSsaPssParameters.KidStrategy.CUSTOM)) {
            e2.setCustomKid(com.google.crypto.tink.proto.JwtRsaSsaPssPublicKey.CustomKid.newBuilder().setValue((String) jwtRsaSsaPssPublicKey.getKid().get()).build());
        }
        return e2.build();
    }

    public static JwtRsaSsaPssPublicKey d(com.google.crypto.tink.proto.JwtRsaSsaPssPublicKey jwtRsaSsaPssPublicKey, OutputPrefixType outputPrefixType, Integer num) {
        e(jwtRsaSsaPssPublicKey.getVersion());
        JwtRsaSsaPssParameters.Builder builder = JwtRsaSsaPssParameters.builder();
        JwtRsaSsaPssPublicKey.Builder builder2 = JwtRsaSsaPssPublicKey.builder();
        if (outputPrefixType.equals(OutputPrefixType.TINK)) {
            if (jwtRsaSsaPssPublicKey.hasCustomKid()) {
                p5.j("Keys serialized with OutputPrefixType TINK should not have a custom kid");
                return null;
            }
            if (num == null) {
                p5.j("Keys serialized with OutputPrefixType TINK need an ID Requirement");
                return null;
            }
            builder.setKidStrategy(JwtRsaSsaPssParameters.KidStrategy.BASE64_ENCODED_KEY_ID);
            builder2.setIdRequirement(num);
        } else if (outputPrefixType.equals(OutputPrefixType.RAW)) {
            if (jwtRsaSsaPssPublicKey.hasCustomKid()) {
                builder.setKidStrategy(JwtRsaSsaPssParameters.KidStrategy.CUSTOM);
                builder2.setCustomKid(jwtRsaSsaPssPublicKey.getCustomKid().getValue());
            } else {
                builder.setKidStrategy(JwtRsaSsaPssParameters.KidStrategy.IGNORED);
            }
        }
        BigInteger bigIntegerFromUnsignedBigEndianBytes = BigIntegerEncoding.fromUnsignedBigEndianBytes(jwtRsaSsaPssPublicKey.getN().toByteArray());
        builder.setAlgorithm((JwtRsaSsaPssParameters.Algorithm) g.fromProtoEnum(jwtRsaSsaPssPublicKey.getAlgorithm())).setPublicExponent(BigIntegerEncoding.fromUnsignedBigEndianBytes(jwtRsaSsaPssPublicKey.getE().toByteArray())).setModulusSizeBits(bigIntegerFromUnsignedBigEndianBytes.bitLength());
        builder2.setModulus(bigIntegerFromUnsignedBigEndianBytes).setParameters(builder.build());
        return builder2.build();
    }

    public static void e(int i) {
        if (i != 0) {
            throw new GeneralSecurityException(b2.j(i, "Parsing failed: unknown version "));
        }
    }
}
