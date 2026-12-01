package com.google.crypto.tink.hybrid.internal;

import com.google.crypto.tink.TinkProtoParametersFormat;
import com.google.crypto.tink.hybrid.EciesParameters;
import com.google.crypto.tink.hybrid.EciesPrivateKey;
import com.google.crypto.tink.hybrid.EciesPublicKey;
import com.google.crypto.tink.hybrid.HybridConfig;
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
import com.google.crypto.tink.proto.EcPointFormat;
import com.google.crypto.tink.proto.EciesAeadDemParams;
import com.google.crypto.tink.proto.EciesAeadHkdfParams;
import com.google.crypto.tink.proto.EciesAeadHkdfPublicKey;
import com.google.crypto.tink.proto.EciesHkdfKemParams;
import com.google.crypto.tink.proto.EllipticCurveType;
import com.google.crypto.tink.proto.HashType;
import com.google.crypto.tink.proto.KeyTemplate;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.shaded.protobuf.ExtensionRegistryLite;
import com.google.crypto.tink.shaded.protobuf.InvalidProtocolBufferException;
import com.google.crypto.tink.util.Bytes;
import defpackage.kq0;
import defpackage.my1;
import defpackage.p5;
import defpackage.v20;
import java.security.GeneralSecurityException;
import java.security.spec.ECPoint;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class EciesProtoSerialization {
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
        Bytes bytesFromPrintableAscii = Util.toBytesFromPrintableAscii(HybridConfig.ECIES_AEAD_HKDF_PRIVATE_KEY_TYPE_URL);
        Bytes bytesFromPrintableAscii2 = Util.toBytesFromPrintableAscii(HybridConfig.ECIES_AEAD_HKDF_PUBLIC_KEY_TYPE_URL);
        a = ParametersSerializer.create(new v20((byte) 0), EciesParameters.class, ProtoParametersSerialization.class);
        b = ParametersParser.create(new v20((byte) 1), bytesFromPrintableAscii, ProtoParametersSerialization.class);
        c = KeySerializer.create(new v20((byte) 2), EciesPublicKey.class, ProtoKeySerialization.class);
        d = KeyParser.create(new v20((byte) 3), bytesFromPrintableAscii2, ProtoKeySerialization.class);
        e = KeySerializer.create(new v20((byte) 4), EciesPrivateKey.class, ProtoKeySerialization.class);
        f = KeyParser.create(new v20((byte) 5), bytesFromPrintableAscii, ProtoKeySerialization.class);
        EnumTypeProtoConverter.Builder builderAdd = EnumTypeProtoConverter.builder().add(OutputPrefixType.RAW, EciesParameters.Variant.NO_PREFIX).add(OutputPrefixType.TINK, EciesParameters.Variant.TINK);
        OutputPrefixType outputPrefixType = OutputPrefixType.LEGACY;
        EciesParameters.Variant variant = EciesParameters.Variant.CRUNCHY;
        g = builderAdd.add(outputPrefixType, variant).add(OutputPrefixType.CRUNCHY, variant).build();
        h = EnumTypeProtoConverter.builder().add(HashType.SHA1, EciesParameters.HashType.SHA1).add(HashType.SHA224, EciesParameters.HashType.SHA224).add(HashType.SHA256, EciesParameters.HashType.SHA256).add(HashType.SHA384, EciesParameters.HashType.SHA384).add(HashType.SHA512, EciesParameters.HashType.SHA512).build();
        i = EnumTypeProtoConverter.builder().add(EllipticCurveType.NIST_P256, EciesParameters.CurveType.NIST_P256).add(EllipticCurveType.NIST_P384, EciesParameters.CurveType.NIST_P384).add(EllipticCurveType.NIST_P521, EciesParameters.CurveType.NIST_P521).add(EllipticCurveType.CURVE25519, EciesParameters.CurveType.X25519).build();
        j = EnumTypeProtoConverter.builder().add(EcPointFormat.UNCOMPRESSED, EciesParameters.PointFormat.UNCOMPRESSED).add(EcPointFormat.COMPRESSED, EciesParameters.PointFormat.COMPRESSED).add(EcPointFormat.DO_NOT_USE_CRUNCHY_UNCOMPRESSED, EciesParameters.PointFormat.LEGACY_UNCOMPRESSED).build();
    }

    private EciesProtoSerialization() {
    }

    public static EciesParameters a(OutputPrefixType outputPrefixType, EciesAeadHkdfParams eciesAeadHkdfParams) {
        KeyTemplate keyTemplateBuild = KeyTemplate.newBuilder().setTypeUrl(eciesAeadHkdfParams.getDemParams().getAeadDem().getTypeUrl()).setOutputPrefixType(OutputPrefixType.RAW).setValue(eciesAeadHkdfParams.getDemParams().getAeadDem().getValue()).build();
        EciesParameters.Builder salt = EciesParameters.builder().setVariant((EciesParameters.Variant) g.fromProtoEnum(outputPrefixType)).setCurveType((EciesParameters.CurveType) i.fromProtoEnum(eciesAeadHkdfParams.getKemParams().getCurveType())).setHashType((EciesParameters.HashType) h.fromProtoEnum(eciesAeadHkdfParams.getKemParams().getHkdfHashType())).setDemParameters(TinkProtoParametersFormat.parse(keyTemplateBuild.toByteArray())).setSalt(Bytes.copyFrom(eciesAeadHkdfParams.getKemParams().getHkdfSalt().toByteArray()));
        if (!eciesAeadHkdfParams.getKemParams().getCurveType().equals(EllipticCurveType.CURVE25519)) {
            salt.setNistCurvePointFormat((EciesParameters.PointFormat) j.fromProtoEnum(eciesAeadHkdfParams.getEcPointFormat()));
        } else if (!eciesAeadHkdfParams.getEcPointFormat().equals(EcPointFormat.COMPRESSED)) {
            p5.j("For CURVE25519 EcPointFormat must be compressed");
            return null;
        }
        return salt.build();
    }

    public static int b(EciesParameters.CurveType curveType) {
        if (EciesParameters.CurveType.NIST_P256.equals(curveType)) {
            return 33;
        }
        if (EciesParameters.CurveType.NIST_P384.equals(curveType)) {
            return 49;
        }
        if (EciesParameters.CurveType.NIST_P521.equals(curveType)) {
            return 67;
        }
        my1.i(curveType, "Unable to serialize CurveType ");
        return 0;
    }

    public static EciesAeadHkdfParams c(EciesParameters eciesParameters) throws GeneralSecurityException {
        EciesHkdfKemParams.Builder hkdfHashType = EciesHkdfKemParams.newBuilder().setCurveType((EllipticCurveType) i.toProtoEnum(eciesParameters.getCurveType())).setHkdfHashType((HashType) h.toProtoEnum(eciesParameters.getHashType()));
        if (eciesParameters.getSalt() != null && eciesParameters.getSalt().size() > 0) {
            hkdfHashType.setHkdfSalt(ByteString.copyFrom(eciesParameters.getSalt().toByteArray()));
        }
        EciesHkdfKemParams eciesHkdfKemParamsBuild = hkdfHashType.build();
        try {
            KeyTemplate from = KeyTemplate.parseFrom(TinkProtoParametersFormat.serialize(eciesParameters.getDemParameters()), ExtensionRegistryLite.getEmptyRegistry());
            EciesAeadDemParams eciesAeadDemParamsBuild = EciesAeadDemParams.newBuilder().setAeadDem(KeyTemplate.newBuilder().setTypeUrl(from.getTypeUrl()).setOutputPrefixType(OutputPrefixType.TINK).setValue(from.getValue()).build()).build();
            EciesParameters.PointFormat nistCurvePointFormat = eciesParameters.getNistCurvePointFormat();
            if (nistCurvePointFormat == null) {
                nistCurvePointFormat = EciesParameters.PointFormat.COMPRESSED;
            }
            return EciesAeadHkdfParams.newBuilder().setKemParams(eciesHkdfKemParamsBuild).setDemParams(eciesAeadDemParamsBuild).setEcPointFormat((EcPointFormat) j.toProtoEnum(nistCurvePointFormat)).build();
        } catch (InvalidProtocolBufferException e2) {
            kq0.m("Parsing EciesParameters failed: ", e2);
            return null;
        }
    }

    public static EciesAeadHkdfPublicKey d(EciesPublicKey eciesPublicKey) throws GeneralSecurityException {
        if (eciesPublicKey.getParameters().getCurveType().equals(EciesParameters.CurveType.X25519)) {
            return EciesAeadHkdfPublicKey.newBuilder().setVersion(0).setParams(c(eciesPublicKey.getParameters())).setX(ByteString.copyFrom(eciesPublicKey.getX25519CurvePointBytes().toByteArray())).setY(ByteString.EMPTY).build();
        }
        int iB = b(eciesPublicKey.getParameters().getCurveType());
        ECPoint nistCurvePoint = eciesPublicKey.getNistCurvePoint();
        if (nistCurvePoint != null) {
            return EciesAeadHkdfPublicKey.newBuilder().setVersion(0).setParams(c(eciesPublicKey.getParameters())).setX(ByteString.copyFrom(BigIntegerEncoding.toBigEndianBytesOfFixedLength(nistCurvePoint.getAffineX(), iB))).setY(ByteString.copyFrom(BigIntegerEncoding.toBigEndianBytesOfFixedLength(nistCurvePoint.getAffineY(), iB))).build();
        }
        p5.j("NistCurvePoint was null for NIST curve");
        return null;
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
