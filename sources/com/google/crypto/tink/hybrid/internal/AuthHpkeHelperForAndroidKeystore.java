package com.google.crypto.tink.hybrid.internal;

import com.google.crypto.tink.hybrid.HpkeParameters;
import com.google.crypto.tink.hybrid.HpkePublicKey;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.subtle.Bytes;
import com.google.crypto.tink.subtle.EllipticCurves;
import com.google.errorprone.annotations.Immutable;
import defpackage.aj0;
import defpackage.l40;
import defpackage.p5;
import defpackage.v61;
import defpackage.xi0;
import defpackage.zi0;
import java.nio.charset.Charset;
import java.security.GeneralSecurityException;
import java.security.spec.ECPoint;
import javax.crypto.Mac;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class AuthHpkeHelperForAndroidKeystore {
    public static final byte[] f = new byte[0];
    public final HpkeKem a;
    public final HpkeKdf b;
    public final HpkeAead c;
    public final byte[] d;
    public final byte[] e;

    public AuthHpkeHelperForAndroidKeystore(HpkeKem hpkeKem, HpkeKdf hpkeKdf, HpkeAead hpkeAead, byte[] bArr, byte[] bArr2) {
        this.a = hpkeKem;
        this.b = hpkeKdf;
        this.c = hpkeAead;
        this.d = bArr;
        this.e = bArr2;
    }

    public static AuthHpkeHelperForAndroidKeystore create(HpkePublicKey hpkePublicKey, HpkePublicKey hpkePublicKey2) throws GeneralSecurityException {
        if (!hpkePublicKey.getParameters().equals(hpkePublicKey2.getParameters())) {
            p5.j("ourPublicKey.getParameters() must be equal to theirPublicKey.getParameters()");
            return null;
        }
        HpkeParameters parameters = hpkePublicKey.getParameters();
        aj0 aj0Var = parameters.a;
        xi0 xi0Var = parameters.c;
        zi0 zi0Var = parameters.b;
        if (!aj0Var.equals(aj0.DHKEM_P256_HKDF_SHA256)) {
            p5.j("AuthHpkeHelperForAndroidKeystore currently only supports KemId.DHKEM_P256_HKDF_SHA256.");
            return null;
        }
        if (!zi0Var.equals(zi0.HKDF_SHA256)) {
            p5.j("AuthHpkeHelperForAndroidKeystore currently only supports KdfId.HKDF_SHA256.");
            return null;
        }
        if (!xi0Var.equals(xi0.AES_128_GCM)) {
            p5.j("AuthHpkeHelperForAndroidKeystore currently only supports AeadId.AES_128_GCM.");
            return null;
        }
        if (parameters.getVariant().equals(HpkeParameters.Variant.NO_PREFIX)) {
            return new AuthHpkeHelperForAndroidKeystore(HpkePrimitiveFactory.createKem(parameters.a), HpkePrimitiveFactory.createKdf(zi0Var), HpkePrimitiveFactory.createAead(xi0Var), hpkePublicKey.getPublicKeyBytes().toByteArray(), hpkePublicKey2.getPublicKeyBytes().toByteArray());
        }
        p5.j("AuthHpkeHelperForAndroidKeystore currently only supports Variant.NO_PREFIX");
        return null;
    }

    public byte[] decryptAuthenticatedWithEncapsulatedKeyAndP256SharedSecret(byte[] bArr, byte[] bArr2, byte[] bArr3, byte[] bArr4, int i, byte[] bArr5) throws GeneralSecurityException {
        byte[] bArrConcat = Bytes.concat(bArr2, bArr3);
        v61 v61VarF = v61.f(EllipticCurves.CurveType.NIST_P256);
        byte[] bArrConcat2 = Bytes.concat(bArr, this.d, this.e);
        byte[] bArrConcat3 = Bytes.concat(HpkeUtil.a, v61VarF.e());
        l40 l40Var = v61VarF.b;
        int macLength = Mac.getInstance(l40Var.a).getMacLength();
        byte[] bArr6 = HpkeUtil.c;
        Charset charset = Util.UTF_8;
        return HpkeContext.b(HpkeUtil.AUTH_MODE, bArr, l40Var.f(l40Var.g(Bytes.concat(bArr6, bArrConcat3, "eae_prk".getBytes(charset), bArrConcat), null), macLength, Bytes.concat(HpkeUtil.intToByteArray(2, macLength), bArr6, bArrConcat3, "shared_secret".getBytes(charset), bArrConcat2)), this.a, this.b, this.c, bArr5).open(bArr4, i, f);
    }

    public byte[] encryptAuthenticatedWithEncapsulatedKeyAndP256SharedSecret(ECPoint eCPoint, byte[] bArr, byte[] bArr2, byte[] bArr3, byte[] bArr4) throws GeneralSecurityException {
        EllipticCurves.CurveType curveType = EllipticCurves.CurveType.NIST_P256;
        byte[] bArrPointEncode = EllipticCurves.pointEncode(curveType, EllipticCurves.PointFormatType.UNCOMPRESSED, eCPoint);
        byte[] bArrConcat = Bytes.concat(bArr, bArr2);
        v61 v61VarF = v61.f(curveType);
        byte[] bArrConcat2 = Bytes.concat(bArrPointEncode, this.e, this.d);
        byte[] bArrConcat3 = Bytes.concat(HpkeUtil.a, v61VarF.e());
        l40 l40Var = v61VarF.b;
        int macLength = Mac.getInstance(l40Var.a).getMacLength();
        byte[] bArr5 = HpkeUtil.c;
        Charset charset = Util.UTF_8;
        return Bytes.concat(bArrPointEncode, HpkeContext.b(HpkeUtil.AUTH_MODE, bArrPointEncode, l40Var.f(l40Var.g(Bytes.concat(bArr5, bArrConcat3, "eae_prk".getBytes(charset), bArrConcat), null), macLength, Bytes.concat(HpkeUtil.intToByteArray(2, macLength), bArr5, bArrConcat3, "shared_secret".getBytes(charset), bArrConcat2)), this.a, this.b, this.c, bArr4).seal(bArr3, f));
    }
}
