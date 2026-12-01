package com.google.crypto.tink.hybrid.internal;

import com.google.crypto.tink.hybrid.HpkeParameters;
import com.google.crypto.tink.hybrid.HpkePublicKey;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.subtle.Bytes;
import com.google.crypto.tink.subtle.EllipticCurves;
import defpackage.aj0;
import defpackage.l40;
import defpackage.p5;
import defpackage.v61;
import defpackage.xi0;
import defpackage.zi0;
import java.nio.charset.Charset;
import java.security.GeneralSecurityException;
import javax.crypto.Mac;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class HpkeHelperForAndroidKeystore {
    public static final byte[] e = new byte[0];
    public final HpkeKem a;
    public final HpkeKdf b;
    public final HpkeAead c;
    public final byte[] d;

    public HpkeHelperForAndroidKeystore(HpkeKem hpkeKem, HpkeKdf hpkeKdf, HpkeAead hpkeAead, byte[] bArr) {
        this.a = hpkeKem;
        this.b = hpkeKdf;
        this.c = hpkeAead;
        this.d = bArr;
    }

    public static HpkeHelperForAndroidKeystore create(HpkePublicKey hpkePublicKey) throws GeneralSecurityException {
        HpkeParameters parameters = hpkePublicKey.getParameters();
        aj0 aj0Var = parameters.a;
        xi0 xi0Var = parameters.c;
        zi0 zi0Var = parameters.b;
        if (!aj0Var.equals(aj0.DHKEM_P256_HKDF_SHA256)) {
            p5.j("HpkeHelperForAndroidKeystore currently only supports DHKEM_P256_HKDF_SHA256.");
            return null;
        }
        if (!zi0Var.equals(zi0.HKDF_SHA256)) {
            p5.j("HpkeHelperForAndroidKeystore currently only supports HKDF_SHA256.");
            return null;
        }
        if (!xi0Var.equals(xi0.AES_128_GCM)) {
            p5.j("HpkeHelperForAndroidKeystore currently only supports AES_128_GCM.");
            return null;
        }
        if (parameters.getVariant().equals(HpkeParameters.Variant.NO_PREFIX)) {
            return new HpkeHelperForAndroidKeystore(HpkePrimitiveFactory.createKem(parameters.a), HpkePrimitiveFactory.createKdf(zi0Var), HpkePrimitiveFactory.createAead(xi0Var), hpkePublicKey.getPublicKeyBytes().toByteArray());
        }
        p5.j("HpkeHelperForAndroidKeystore currently only supports Variant.NO_PREFIX");
        return null;
    }

    public byte[] decryptUnauthenticatedWithEncapsulatedKeyAndP256SharedSecret(byte[] bArr, byte[] bArr2, byte[] bArr3, int i, byte[] bArr4) throws GeneralSecurityException {
        byte[] bArr5 = bArr4 == null ? new byte[0] : bArr4;
        v61 v61VarF = v61.f(EllipticCurves.CurveType.NIST_P256);
        byte[] bArrConcat = Bytes.concat(bArr, this.d);
        byte[] bArrConcat2 = Bytes.concat(HpkeUtil.a, v61VarF.e());
        l40 l40Var = v61VarF.b;
        int macLength = Mac.getInstance(l40Var.a).getMacLength();
        byte[] bArr6 = HpkeUtil.c;
        Charset charset = Util.UTF_8;
        return HpkeContext.b(HpkeUtil.BASE_MODE, bArr, l40Var.f(l40Var.g(Bytes.concat(bArr6, bArrConcat2, "eae_prk".getBytes(charset), bArr2), null), macLength, Bytes.concat(HpkeUtil.intToByteArray(2, macLength), bArr6, bArrConcat2, "shared_secret".getBytes(charset), bArrConcat)), this.a, this.b, this.c, bArr5).open(bArr3, i, e);
    }
}
