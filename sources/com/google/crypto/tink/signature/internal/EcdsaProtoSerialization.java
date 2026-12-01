package com.google.crypto.tink.signature.internal;

import com.google.crypto.tink.internal.BigIntegerEncoding;
import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.MutableSerializationRegistry;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.proto.EcdsaParams;
import com.google.crypto.tink.proto.EcdsaSignatureEncoding;
import com.google.crypto.tink.proto.EllipticCurveType;
import com.google.crypto.tink.proto.HashType;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.signature.EcdsaParameters;
import com.google.crypto.tink.signature.EcdsaPrivateKey;
import com.google.crypto.tink.signature.EcdsaPublicKey;
import com.google.crypto.tink.signature.SignatureConfig;
import com.google.crypto.tink.util.Bytes;
import defpackage.cs;
import defpackage.l20;
import defpackage.my1;
import java.security.GeneralSecurityException;
import java.security.spec.ECPoint;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class EcdsaProtoSerialization {
    public static final ParametersSerializer a;
    public static final ParametersParser b;
    public static final KeySerializer c;
    public static final KeyParser d;
    public static final KeySerializer e;
    public static final KeyParser f;

    static {
        Bytes bytesFromPrintableAscii = Util.toBytesFromPrintableAscii(SignatureConfig.ECDSA_PRIVATE_KEY_TYPE_URL);
        Bytes bytesFromPrintableAscii2 = Util.toBytesFromPrintableAscii(SignatureConfig.ECDSA_PUBLIC_KEY_TYPE_URL);
        a = ParametersSerializer.create(new cs((byte) 17), EcdsaParameters.class, ProtoParametersSerialization.class);
        b = ParametersParser.create(new cs((byte) 18), bytesFromPrintableAscii, ProtoParametersSerialization.class);
        c = KeySerializer.create(new cs((byte) 19), EcdsaPublicKey.class, ProtoKeySerialization.class);
        d = KeyParser.create(new cs((byte) 20), bytesFromPrintableAscii2, ProtoKeySerialization.class);
        e = KeySerializer.create(new cs((byte) 21), EcdsaPrivateKey.class, ProtoKeySerialization.class);
        f = KeyParser.create(new cs((byte) 22), bytesFromPrintableAscii, ProtoKeySerialization.class);
    }

    private EcdsaProtoSerialization() {
    }

    public static int a(EcdsaParameters.CurveType curveType) {
        if (EcdsaParameters.CurveType.NIST_P256.equals(curveType)) {
            return 33;
        }
        if (EcdsaParameters.CurveType.NIST_P384.equals(curveType)) {
            return 49;
        }
        if (EcdsaParameters.CurveType.NIST_P521.equals(curveType)) {
            return 67;
        }
        my1.i(curveType, "Unable to serialize CurveType ");
        return 0;
    }

    public static EcdsaParams b(EcdsaParameters ecdsaParameters) throws GeneralSecurityException {
        HashType hashType;
        EllipticCurveType ellipticCurveType;
        EcdsaSignatureEncoding ecdsaSignatureEncoding;
        EcdsaParams.Builder builderNewBuilder = EcdsaParams.newBuilder();
        EcdsaParameters.HashType hashType2 = ecdsaParameters.getHashType();
        if (EcdsaParameters.HashType.SHA256.equals(hashType2)) {
            hashType = HashType.SHA256;
        } else if (EcdsaParameters.HashType.SHA384.equals(hashType2)) {
            hashType = HashType.SHA384;
        } else {
            if (!EcdsaParameters.HashType.SHA512.equals(hashType2)) {
                my1.i(hashType2, "Unable to serialize HashType ");
                return null;
            }
            hashType = HashType.SHA512;
        }
        EcdsaParams.Builder hashType3 = builderNewBuilder.setHashType(hashType);
        EcdsaParameters.CurveType curveType = ecdsaParameters.getCurveType();
        if (EcdsaParameters.CurveType.NIST_P256.equals(curveType)) {
            ellipticCurveType = EllipticCurveType.NIST_P256;
        } else if (EcdsaParameters.CurveType.NIST_P384.equals(curveType)) {
            ellipticCurveType = EllipticCurveType.NIST_P384;
        } else {
            if (!EcdsaParameters.CurveType.NIST_P521.equals(curveType)) {
                my1.i(curveType, "Unable to serialize CurveType ");
                return null;
            }
            ellipticCurveType = EllipticCurveType.NIST_P521;
        }
        EcdsaParams.Builder curve = hashType3.setCurve(ellipticCurveType);
        EcdsaParameters.SignatureEncoding signatureEncoding = ecdsaParameters.getSignatureEncoding();
        if (EcdsaParameters.SignatureEncoding.IEEE_P1363.equals(signatureEncoding)) {
            ecdsaSignatureEncoding = EcdsaSignatureEncoding.IEEE_P1363;
        } else {
            if (!EcdsaParameters.SignatureEncoding.DER.equals(signatureEncoding)) {
                my1.i(signatureEncoding, "Unable to serialize SignatureEncoding ");
                return null;
            }
            ecdsaSignatureEncoding = EcdsaSignatureEncoding.DER;
        }
        return curve.setEncoding(ecdsaSignatureEncoding).build();
    }

    public static com.google.crypto.tink.proto.EcdsaPublicKey c(EcdsaPublicKey ecdsaPublicKey) {
        int iA = a(ecdsaPublicKey.getParameters().getCurveType());
        ECPoint publicPoint = ecdsaPublicKey.getPublicPoint();
        return com.google.crypto.tink.proto.EcdsaPublicKey.newBuilder().setParams(b(ecdsaPublicKey.getParameters())).setX(ByteString.copyFrom(BigIntegerEncoding.toBigEndianBytesOfFixedLength(publicPoint.getAffineX(), iA))).setY(ByteString.copyFrom(BigIntegerEncoding.toBigEndianBytesOfFixedLength(publicPoint.getAffineY(), iA))).build();
    }

    public static EcdsaParameters.CurveType d(EllipticCurveType ellipticCurveType) throws GeneralSecurityException {
        int i = l20.c[ellipticCurveType.ordinal()];
        if (i == 1) {
            return EcdsaParameters.CurveType.NIST_P256;
        }
        if (i == 2) {
            return EcdsaParameters.CurveType.NIST_P384;
        }
        if (i == 3) {
            return EcdsaParameters.CurveType.NIST_P521;
        }
        throw new GeneralSecurityException("Unable to parse EllipticCurveType: " + ellipticCurveType.getNumber());
    }

    public static EcdsaParameters.HashType e(HashType hashType) throws GeneralSecurityException {
        int i = l20.a[hashType.ordinal()];
        if (i == 1) {
            return EcdsaParameters.HashType.SHA256;
        }
        if (i == 2) {
            return EcdsaParameters.HashType.SHA384;
        }
        if (i == 3) {
            return EcdsaParameters.HashType.SHA512;
        }
        throw new GeneralSecurityException("Unable to parse HashType: " + hashType.getNumber());
    }

    public static OutputPrefixType f(EcdsaParameters.Variant variant) throws GeneralSecurityException {
        if (EcdsaParameters.Variant.TINK.equals(variant)) {
            return OutputPrefixType.TINK;
        }
        if (EcdsaParameters.Variant.CRUNCHY.equals(variant)) {
            return OutputPrefixType.CRUNCHY;
        }
        if (EcdsaParameters.Variant.NO_PREFIX.equals(variant)) {
            return OutputPrefixType.RAW;
        }
        if (EcdsaParameters.Variant.LEGACY.equals(variant)) {
            return OutputPrefixType.LEGACY;
        }
        my1.i(variant, "Unable to serialize variant: ");
        return null;
    }

    public static EcdsaParameters.SignatureEncoding g(EcdsaSignatureEncoding ecdsaSignatureEncoding) throws GeneralSecurityException {
        int i = l20.d[ecdsaSignatureEncoding.ordinal()];
        if (i == 1) {
            return EcdsaParameters.SignatureEncoding.IEEE_P1363;
        }
        if (i == 2) {
            return EcdsaParameters.SignatureEncoding.DER;
        }
        throw new GeneralSecurityException("Unable to parse EcdsaSignatureEncoding: " + ecdsaSignatureEncoding.getNumber());
    }

    public static EcdsaParameters.Variant h(OutputPrefixType outputPrefixType) throws GeneralSecurityException {
        int i = l20.b[outputPrefixType.ordinal()];
        if (i == 1) {
            return EcdsaParameters.Variant.TINK;
        }
        if (i == 2) {
            return EcdsaParameters.Variant.CRUNCHY;
        }
        if (i == 3) {
            return EcdsaParameters.Variant.LEGACY;
        }
        if (i == 4) {
            return EcdsaParameters.Variant.NO_PREFIX;
        }
        throw new GeneralSecurityException("Unable to parse OutputPrefixType: " + outputPrefixType.getNumber());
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
