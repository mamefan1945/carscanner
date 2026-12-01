package com.google.crypto.tink.hybrid.internal;

import com.google.crypto.tink.subtle.EllipticCurves;
import defpackage.aj0;
import defpackage.i5;
import defpackage.jj1;
import defpackage.l40;
import defpackage.qc;
import defpackage.v61;
import defpackage.xi0;
import defpackage.zi0;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class HpkePrimitiveFactory {
    private HpkePrimitiveFactory() {
    }

    public static HpkeAead createAead(byte[] bArr) {
        if (Arrays.equals(bArr, HpkeUtil.AES_128_GCM_AEAD_ID)) {
            return new i5(16);
        }
        if (Arrays.equals(bArr, HpkeUtil.AES_256_GCM_AEAD_ID)) {
            return new i5(32);
        }
        if (Arrays.equals(bArr, HpkeUtil.CHACHA20_POLY1305_AEAD_ID)) {
            return new qc((byte) 3);
        }
        jj1.h("Unrecognized HPKE AEAD identifier");
        return null;
    }

    public static HpkeKdf createKdf(byte[] bArr) {
        if (Arrays.equals(bArr, HpkeUtil.HKDF_SHA256_KDF_ID)) {
            return new l40("HmacSha256");
        }
        if (Arrays.equals(bArr, HpkeUtil.HKDF_SHA384_KDF_ID)) {
            return new l40("HmacSha384");
        }
        if (Arrays.equals(bArr, HpkeUtil.HKDF_SHA512_KDF_ID)) {
            return new l40("HmacSha512");
        }
        jj1.h("Unrecognized HPKE KDF identifier");
        return null;
    }

    public static HpkeKem createKem(byte[] bArr) {
        if (Arrays.equals(bArr, HpkeUtil.X25519_HKDF_SHA256_KEM_ID)) {
            return new e(new l40("HmacSha256"));
        }
        if (Arrays.equals(bArr, HpkeUtil.P256_HKDF_SHA256_KEM_ID)) {
            return v61.f(EllipticCurves.CurveType.NIST_P256);
        }
        if (Arrays.equals(bArr, HpkeUtil.P384_HKDF_SHA384_KEM_ID)) {
            return v61.f(EllipticCurves.CurveType.NIST_P384);
        }
        if (Arrays.equals(bArr, HpkeUtil.P521_HKDF_SHA512_KEM_ID)) {
            return v61.f(EllipticCurves.CurveType.NIST_P521);
        }
        jj1.h("Unrecognized HPKE KEM identifier");
        return null;
    }

    public static HpkeAead createAead(xi0 xi0Var) {
        if (xi0Var == xi0.AES_128_GCM) {
            return new i5(16);
        }
        if (xi0Var == xi0.AES_256_GCM) {
            return new i5(32);
        }
        if (xi0Var == xi0.CHACHA20_POLY1305) {
            return new qc((byte) 3);
        }
        jj1.h("Unrecognized HPKE AEAD identifier");
        return null;
    }

    public static HpkeKdf createKdf(zi0 zi0Var) {
        if (zi0Var == zi0.HKDF_SHA256) {
            return new l40("HmacSha256");
        }
        if (zi0Var == zi0.HKDF_SHA384) {
            return new l40("HmacSha384");
        }
        if (zi0Var == zi0.HKDF_SHA512) {
            return new l40("HmacSha512");
        }
        jj1.h("Unrecognized HPKE KDF identifier");
        return null;
    }

    public static HpkeKem createKem(aj0 aj0Var) {
        if (aj0Var == aj0.DHKEM_X25519_HKDF_SHA256) {
            return new e(new l40("HmacSha256"));
        }
        if (aj0Var == aj0.DHKEM_P256_HKDF_SHA256) {
            return v61.f(EllipticCurves.CurveType.NIST_P256);
        }
        if (aj0Var == aj0.DHKEM_P384_HKDF_SHA384) {
            return v61.f(EllipticCurves.CurveType.NIST_P384);
        }
        if (aj0Var == aj0.DHKEM_P521_HKDF_SHA512) {
            return v61.f(EllipticCurves.CurveType.NIST_P521);
        }
        jj1.h("Unrecognized HPKE KEM identifier");
        return null;
    }
}
