package com.google.crypto.tink.signature.internal;

import com.google.crypto.tink.SecretKeyAccess;
import com.google.crypto.tink.internal.BigIntegerEncoding;
import com.google.crypto.tink.internal.EnumTypeProtoConverter;
import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.MutableSerializationRegistry;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.proto.HashType;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.proto.RsaSsaPkcs1Params;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.signature.RsaSsaPkcs1Parameters;
import com.google.crypto.tink.signature.RsaSsaPkcs1PrivateKey;
import com.google.crypto.tink.signature.RsaSsaPkcs1PublicKey;
import com.google.crypto.tink.signature.SignatureConfig;
import com.google.crypto.tink.util.Bytes;
import com.google.crypto.tink.util.SecretBigInteger;
import defpackage.jj1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class RsaSsaPkcs1ProtoSerialization {
    public static final ParametersSerializer a;
    public static final ParametersParser b;
    public static final KeySerializer c;
    public static final KeyParser d;
    public static final KeySerializer e;
    public static final KeyParser f;
    public static final EnumTypeProtoConverter g;
    public static final EnumTypeProtoConverter h;

    static {
        Bytes bytesFromPrintableAscii = Util.toBytesFromPrintableAscii(SignatureConfig.RSA_PKCS1_PRIVATE_KEY_TYPE_URL);
        Bytes bytesFromPrintableAscii2 = Util.toBytesFromPrintableAscii(SignatureConfig.RSA_PKCS1_PUBLIC_KEY_TYPE_URL);
        a = ParametersSerializer.create(new jj1((byte) 8), RsaSsaPkcs1Parameters.class, ProtoParametersSerialization.class);
        b = ParametersParser.create(new jj1((byte) 9), bytesFromPrintableAscii, ProtoParametersSerialization.class);
        c = KeySerializer.create(new jj1((byte) 10), RsaSsaPkcs1PublicKey.class, ProtoKeySerialization.class);
        d = KeyParser.create(new jj1((byte) 11), bytesFromPrintableAscii2, ProtoKeySerialization.class);
        e = KeySerializer.create(new jj1((byte) 12), RsaSsaPkcs1PrivateKey.class, ProtoKeySerialization.class);
        f = KeyParser.create(new jj1((byte) 13), bytesFromPrintableAscii, ProtoKeySerialization.class);
        g = EnumTypeProtoConverter.builder().add(OutputPrefixType.RAW, RsaSsaPkcs1Parameters.Variant.NO_PREFIX).add(OutputPrefixType.TINK, RsaSsaPkcs1Parameters.Variant.TINK).add(OutputPrefixType.CRUNCHY, RsaSsaPkcs1Parameters.Variant.CRUNCHY).add(OutputPrefixType.LEGACY, RsaSsaPkcs1Parameters.Variant.LEGACY).build();
        h = EnumTypeProtoConverter.builder().add(HashType.SHA256, RsaSsaPkcs1Parameters.HashType.SHA256).add(HashType.SHA384, RsaSsaPkcs1Parameters.HashType.SHA384).add(HashType.SHA512, RsaSsaPkcs1Parameters.HashType.SHA512).build();
    }

    private RsaSsaPkcs1ProtoSerialization() {
    }

    public static SecretBigInteger a(ByteString byteString, SecretKeyAccess secretKeyAccess) {
        return SecretBigInteger.fromBigInteger(BigIntegerEncoding.fromUnsignedBigEndianBytes(byteString.toByteArray()), secretKeyAccess);
    }

    public static ByteString b(SecretBigInteger secretBigInteger, SecretKeyAccess secretKeyAccess) {
        return ByteString.copyFrom(BigIntegerEncoding.toBigEndianBytes(secretBigInteger.getBigInteger(secretKeyAccess)));
    }

    public static com.google.crypto.tink.proto.RsaSsaPkcs1PublicKey c(RsaSsaPkcs1PublicKey rsaSsaPkcs1PublicKey) {
        return com.google.crypto.tink.proto.RsaSsaPkcs1PublicKey.newBuilder().setParams(RsaSsaPkcs1Params.newBuilder().setHashType((HashType) h.toProtoEnum(rsaSsaPkcs1PublicKey.getParameters().getHashType())).build()).setN(ByteString.copyFrom(BigIntegerEncoding.toBigEndianBytes(rsaSsaPkcs1PublicKey.getModulus()))).setE(ByteString.copyFrom(BigIntegerEncoding.toBigEndianBytes(rsaSsaPkcs1PublicKey.getParameters().getPublicExponent()))).build();
    }

    public static void register(MutableSerializationRegistry mutableSerializationRegistry) {
        mutableSerializationRegistry.registerParametersSerializer(a);
        mutableSerializationRegistry.registerParametersParser(b);
        mutableSerializationRegistry.registerKeySerializer(c);
        mutableSerializationRegistry.registerKeyParser(d);
        mutableSerializationRegistry.registerKeySerializer(e);
        mutableSerializationRegistry.registerKeyParser(f);
    }

    public static void register() {
        register(MutableSerializationRegistry.globalInstance());
    }
}
