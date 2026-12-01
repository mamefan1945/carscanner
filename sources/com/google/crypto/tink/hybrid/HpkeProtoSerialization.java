package com.google.crypto.tink.hybrid;

import com.google.crypto.tink.hybrid.internal.HpkeUtil;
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
import com.google.crypto.tink.proto.HpkeAead;
import com.google.crypto.tink.proto.HpkeKdf;
import com.google.crypto.tink.proto.HpkeKem;
import com.google.crypto.tink.proto.HpkeParams;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.util.Bytes;
import defpackage.aj0;
import defpackage.gi0;
import defpackage.p5;
import defpackage.xi0;
import defpackage.zi0;
import java.math.BigInteger;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class HpkeProtoSerialization {
    public static final ParametersSerializer a;
    public static final ParametersParser b;
    public static final KeySerializer c;
    public static final KeyParser d;
    public static final KeySerializer e;
    public static final KeyParser f;
    public static final EnumTypeProtoConverter g;
    public static final EnumTypeProtoConverter h;
    public static final EnumTypeProtoConverter i;
    public static final EnumTypeProtoConverter j;

    static {
        Bytes bytesFromPrintableAscii = Util.toBytesFromPrintableAscii("type.googleapis.com/google.crypto.tink.HpkePrivateKey");
        Bytes bytesFromPrintableAscii2 = Util.toBytesFromPrintableAscii("type.googleapis.com/google.crypto.tink.HpkePublicKey");
        a = ParametersSerializer.create(new gi0((byte) 12), HpkeParameters.class, ProtoParametersSerialization.class);
        b = ParametersParser.create(new gi0((byte) 13), bytesFromPrintableAscii, ProtoParametersSerialization.class);
        c = KeySerializer.create(new gi0((byte) 14), HpkePublicKey.class, ProtoKeySerialization.class);
        d = KeyParser.create(new gi0((byte) 15), bytesFromPrintableAscii2, ProtoKeySerialization.class);
        e = KeySerializer.create(new gi0((byte) 16), HpkePrivateKey.class, ProtoKeySerialization.class);
        f = KeyParser.create(new gi0((byte) 17), bytesFromPrintableAscii, ProtoKeySerialization.class);
        EnumTypeProtoConverter.Builder builderAdd = EnumTypeProtoConverter.builder().add(OutputPrefixType.RAW, HpkeParameters.Variant.NO_PREFIX).add(OutputPrefixType.TINK, HpkeParameters.Variant.TINK);
        OutputPrefixType outputPrefixType = OutputPrefixType.LEGACY;
        HpkeParameters.Variant variant = HpkeParameters.Variant.CRUNCHY;
        g = builderAdd.add(outputPrefixType, variant).add(OutputPrefixType.CRUNCHY, variant).build();
        h = EnumTypeProtoConverter.builder().add(HpkeKem.DHKEM_P256_HKDF_SHA256, aj0.DHKEM_P256_HKDF_SHA256).add(HpkeKem.DHKEM_P384_HKDF_SHA384, aj0.DHKEM_P384_HKDF_SHA384).add(HpkeKem.DHKEM_P521_HKDF_SHA512, aj0.DHKEM_P521_HKDF_SHA512).add(HpkeKem.DHKEM_X25519_HKDF_SHA256, aj0.DHKEM_X25519_HKDF_SHA256).build();
        i = EnumTypeProtoConverter.builder().add(HpkeKdf.HKDF_SHA256, zi0.HKDF_SHA256).add(HpkeKdf.HKDF_SHA384, zi0.HKDF_SHA384).add(HpkeKdf.HKDF_SHA512, zi0.HKDF_SHA512).build();
        j = EnumTypeProtoConverter.builder().add(HpkeAead.AES_128_GCM, xi0.AES_128_GCM).add(HpkeAead.AES_256_GCM, xi0.AES_256_GCM).add(HpkeAead.CHACHA20_POLY1305, xi0.CHACHA20_POLY1305).build();
    }

    private HpkeProtoSerialization() {
    }

    public static Bytes a(aj0 aj0Var, byte[] bArr) throws GeneralSecurityException {
        int i2;
        BigInteger bigIntegerFromUnsignedBigEndianBytes = BigIntegerEncoding.fromUnsignedBigEndianBytes(bArr);
        byte[] bArr2 = HpkeUtil.BASE_MODE;
        if (aj0Var == aj0.DHKEM_X25519_HKDF_SHA256) {
            i2 = 32;
        } else if (aj0Var == aj0.DHKEM_P256_HKDF_SHA256) {
            i2 = 65;
        } else if (aj0Var == aj0.DHKEM_P384_HKDF_SHA384) {
            i2 = 97;
        } else {
            if (aj0Var != aj0.DHKEM_P521_HKDF_SHA512) {
                p5.j("Unrecognized HPKE KEM identifier");
                return null;
            }
            i2 = 133;
        }
        return Bytes.copyFrom(BigIntegerEncoding.toBigEndianBytesOfFixedLength(bigIntegerFromUnsignedBigEndianBytes, i2));
    }

    public static HpkeParameters b(OutputPrefixType outputPrefixType, HpkeParams hpkeParams) {
        HpkeParameters.Builder variant = HpkeParameters.builder().setVariant((HpkeParameters.Variant) g.fromProtoEnum(outputPrefixType));
        variant.a = (aj0) h.fromProtoEnum(hpkeParams.getKem());
        variant.b = (zi0) i.fromProtoEnum(hpkeParams.getKdf());
        variant.c = (xi0) j.fromProtoEnum(hpkeParams.getAead());
        return variant.build();
    }

    public static HpkeParams c(HpkeParameters hpkeParameters) {
        return HpkeParams.newBuilder().setKem((HpkeKem) h.toProtoEnum(hpkeParameters.a)).setKdf((HpkeKdf) i.toProtoEnum(hpkeParameters.b)).setAead((HpkeAead) j.toProtoEnum(hpkeParameters.c)).build();
    }

    public static com.google.crypto.tink.proto.HpkePublicKey d(HpkePublicKey hpkePublicKey) {
        return com.google.crypto.tink.proto.HpkePublicKey.newBuilder().setVersion(0).setParams(c(hpkePublicKey.getParameters())).setPublicKey(ByteString.copyFrom(hpkePublicKey.getPublicKeyBytes().toByteArray())).build();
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
