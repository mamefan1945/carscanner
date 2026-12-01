package com.google.crypto.tink.subtle;

import com.google.crypto.tink.HybridEncrypt;
import com.google.crypto.tink.hybrid.EciesParameters;
import com.google.crypto.tink.hybrid.EciesPublicKey;
import com.google.crypto.tink.hybrid.internal.EciesDemHelper;
import com.google.crypto.tink.internal.EllipticCurvesUtil;
import com.google.crypto.tink.internal.EnumTypeProtoConverter;
import defpackage.my1;
import java.security.GeneralSecurityException;
import java.security.interfaces.ECPublicKey;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class EciesAeadHkdfHybridEncrypt implements HybridEncrypt {
    public static final EnumTypeProtoConverter g = EnumTypeProtoConverter.builder().add(EllipticCurves.CurveType.NIST_P256, EciesParameters.CurveType.NIST_P256).add(EllipticCurves.CurveType.NIST_P384, EciesParameters.CurveType.NIST_P384).add(EllipticCurves.CurveType.NIST_P521, EciesParameters.CurveType.NIST_P521).build();
    public static final EnumTypeProtoConverter h = EnumTypeProtoConverter.builder().add(EllipticCurves.PointFormatType.UNCOMPRESSED, EciesParameters.PointFormat.UNCOMPRESSED).add(EllipticCurves.PointFormatType.COMPRESSED, EciesParameters.PointFormat.COMPRESSED).add(EllipticCurves.PointFormatType.DO_NOT_USE_CRUNCHY_UNCOMPRESSED, EciesParameters.PointFormat.LEGACY_UNCOMPRESSED).build();
    public final EciesHkdfSenderKem a;
    public final String b;
    public final byte[] c;
    public final EllipticCurves.PointFormatType d;
    public final EciesDemHelper.Dem e;
    public final byte[] f;

    public EciesAeadHkdfHybridEncrypt(ECPublicKey eCPublicKey, byte[] bArr, String str, EllipticCurves.PointFormatType pointFormatType, EciesDemHelper.Dem dem, byte[] bArr2) {
        EllipticCurvesUtil.checkPointOnCurve(eCPublicKey.getW(), eCPublicKey.getParams().getCurve());
        this.a = new EciesHkdfSenderKem(eCPublicKey);
        this.c = bArr;
        this.b = str;
        this.d = pointFormatType;
        this.e = dem;
        this.f = bArr2;
    }

    public static final String a(EciesParameters.HashType hashType) throws GeneralSecurityException {
        if (hashType.equals(EciesParameters.HashType.SHA1)) {
            return "HmacSha1";
        }
        if (hashType == EciesParameters.HashType.SHA224) {
            return "HmacSha224";
        }
        if (hashType == EciesParameters.HashType.SHA256) {
            return "HmacSha256";
        }
        if (hashType == EciesParameters.HashType.SHA384) {
            return "HmacSha384";
        }
        if (hashType == EciesParameters.HashType.SHA512) {
            return "HmacSha512";
        }
        my1.i(hashType, "hash unsupported for EciesAeadHkdf: ");
        return null;
    }

    public static HybridEncrypt create(EciesPublicKey eciesPublicKey) throws GeneralSecurityException {
        ECPublicKey ecPublicKey = EllipticCurves.getEcPublicKey((EllipticCurves.CurveType) g.toProtoEnum(eciesPublicKey.getParameters().getCurveType()), eciesPublicKey.getNistCurvePoint().getAffineX().toByteArray(), eciesPublicKey.getNistCurvePoint().getAffineY().toByteArray());
        byte[] byteArray = new byte[0];
        if (eciesPublicKey.getParameters().getSalt() != null) {
            byteArray = eciesPublicKey.getParameters().getSalt().toByteArray();
        }
        return new EciesAeadHkdfHybridEncrypt(ecPublicKey, byteArray, a(eciesPublicKey.getParameters().getHashType()), (EllipticCurves.PointFormatType) h.toProtoEnum(eciesPublicKey.getParameters().getNistCurvePointFormat()), EciesDemHelper.getDem(eciesPublicKey.getParameters()), eciesPublicKey.getOutputPrefix().toByteArray());
    }

    @Override // com.google.crypto.tink.HybridEncrypt
    public byte[] encrypt(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        EciesDemHelper.Dem dem = this.e;
        EciesHkdfSenderKem.KemKey kemKeyGenerateKey = this.a.generateKey(this.b, this.c, bArr2, dem.b(), this.d);
        return dem.a(kemKeyGenerateKey.getSymmetricKey(), this.f, kemKeyGenerateKey.getKemBytes(), bArr);
    }
}
