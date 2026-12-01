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
import com.google.crypto.tink.proto.RsaSsaPssParams;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.signature.RsaSsaPssParameters;
import com.google.crypto.tink.signature.RsaSsaPssPrivateKey;
import com.google.crypto.tink.signature.RsaSsaPssPublicKey;
import com.google.crypto.tink.signature.SignatureConfig;
import com.google.crypto.tink.util.Bytes;
import com.google.crypto.tink.util.SecretBigInteger;
import defpackage.jj1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class RsaSsaPssProtoSerialization {
    public static final ParametersSerializer a;
    public static final ParametersParser b;
    public static final KeySerializer c;
    public static final KeyParser d;
    public static final KeySerializer e;
    public static final KeyParser f;
    public static final EnumTypeProtoConverter g;
    public static final EnumTypeProtoConverter h;

    static {
        Bytes bytesFromPrintableAscii = Util.toBytesFromPrintableAscii(SignatureConfig.RSA_PSS_PRIVATE_KEY_TYPE_URL);
        Bytes bytesFromPrintableAscii2 = Util.toBytesFromPrintableAscii(SignatureConfig.RSA_PSS_PUBLIC_KEY_TYPE_URL);
        a = ParametersSerializer.create(new jj1((byte) 18), RsaSsaPssParameters.class, ProtoParametersSerialization.class);
        b = ParametersParser.create(new jj1((byte) 19), bytesFromPrintableAscii, ProtoParametersSerialization.class);
        c = KeySerializer.create(new jj1((byte) 20), RsaSsaPssPublicKey.class, ProtoKeySerialization.class);
        d = KeyParser.create(new jj1((byte) 21), bytesFromPrintableAscii2, ProtoKeySerialization.class);
        e = KeySerializer.create(new jj1((byte) 22), RsaSsaPssPrivateKey.class, ProtoKeySerialization.class);
        f = KeyParser.create(new jj1((byte) 23), bytesFromPrintableAscii, ProtoKeySerialization.class);
        g = EnumTypeProtoConverter.builder().add(OutputPrefixType.RAW, RsaSsaPssParameters.Variant.NO_PREFIX).add(OutputPrefixType.TINK, RsaSsaPssParameters.Variant.TINK).add(OutputPrefixType.CRUNCHY, RsaSsaPssParameters.Variant.CRUNCHY).add(OutputPrefixType.LEGACY, RsaSsaPssParameters.Variant.LEGACY).build();
        h = EnumTypeProtoConverter.builder().add(HashType.SHA256, RsaSsaPssParameters.HashType.SHA256).add(HashType.SHA384, RsaSsaPssParameters.HashType.SHA384).add(HashType.SHA512, RsaSsaPssParameters.HashType.SHA512).build();
    }

    private RsaSsaPssProtoSerialization() {
    }

    public static SecretBigInteger a(ByteString byteString, SecretKeyAccess secretKeyAccess) {
        return SecretBigInteger.fromBigInteger(BigIntegerEncoding.fromUnsignedBigEndianBytes(byteString.toByteArray()), secretKeyAccess);
    }

    public static ByteString b(SecretBigInteger secretBigInteger, SecretKeyAccess secretKeyAccess) {
        return ByteString.copyFrom(BigIntegerEncoding.toBigEndianBytes(secretBigInteger.getBigInteger(secretKeyAccess)));
    }

    public static RsaSsaPssParams c(RsaSsaPssParameters rsaSsaPssParameters) {
        RsaSsaPssParams.Builder builderNewBuilder = RsaSsaPssParams.newBuilder();
        RsaSsaPssParameters.HashType sigHashType = rsaSsaPssParameters.getSigHashType();
        EnumTypeProtoConverter enumTypeProtoConverter = h;
        return builderNewBuilder.setSigHash((HashType) enumTypeProtoConverter.toProtoEnum(sigHashType)).setMgf1Hash((HashType) enumTypeProtoConverter.toProtoEnum(rsaSsaPssParameters.getMgf1HashType())).setSaltLength(rsaSsaPssParameters.getSaltLengthBytes()).build();
    }

    public static com.google.crypto.tink.proto.RsaSsaPssPublicKey d(RsaSsaPssPublicKey rsaSsaPssPublicKey) {
        return com.google.crypto.tink.proto.RsaSsaPssPublicKey.newBuilder().setParams(c(rsaSsaPssPublicKey.getParameters())).setN(ByteString.copyFrom(BigIntegerEncoding.toBigEndianBytes(rsaSsaPssPublicKey.getModulus()))).setE(ByteString.copyFrom(BigIntegerEncoding.toBigEndianBytes(rsaSsaPssPublicKey.getParameters().getPublicExponent()))).setVersion(0).build();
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
