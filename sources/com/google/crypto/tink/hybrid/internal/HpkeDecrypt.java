package com.google.crypto.tink.hybrid.internal;

import com.google.crypto.tink.HybridDecrypt;
import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.hybrid.HpkeParameters;
import com.google.crypto.tink.hybrid.HpkePrivateKey;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.util.Bytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.aj0;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class HpkeDecrypt implements HybridDecrypt {
    public static final byte[] g = new byte[0];
    public final HpkeKemPrivateKey a;
    public final HpkeKem b;
    public final HpkeKdf c;
    public final HpkeAead d;
    public final int e;
    public final byte[] f;

    public HpkeDecrypt(HpkeKemPrivateKey hpkeKemPrivateKey, HpkeKem hpkeKem, HpkeKdf hpkeKdf, HpkeAead hpkeAead, int i, Bytes bytes) {
        this.a = hpkeKemPrivateKey;
        this.b = hpkeKem;
        this.c = hpkeKdf;
        this.d = hpkeAead;
        this.e = i;
        this.f = bytes.toByteArray();
    }

    public static HybridDecrypt create(HpkePrivateKey hpkePrivateKey) throws GeneralSecurityException {
        int i;
        HpkeParameters parameters = hpkePrivateKey.a.getParameters();
        HpkeKem hpkeKemCreateKem = HpkePrimitiveFactory.createKem(parameters.a);
        HpkeKdf hpkeKdfCreateKdf = HpkePrimitiveFactory.createKdf(parameters.b);
        HpkeAead hpkeAeadCreateAead = HpkePrimitiveFactory.createAead(parameters.c);
        aj0 aj0Var = parameters.a;
        aj0 aj0Var2 = aj0.DHKEM_X25519_HKDF_SHA256;
        if (aj0Var.equals(aj0Var2)) {
            i = 32;
        } else if (aj0Var == aj0.DHKEM_P256_HKDF_SHA256) {
            i = 65;
        } else if (aj0Var == aj0.DHKEM_P384_HKDF_SHA384) {
            i = 97;
        } else {
            if (aj0Var != aj0.DHKEM_P521_HKDF_SHA512) {
                p5.j("Unrecognized HPKE KEM identifier");
                return null;
            }
            i = 133;
        }
        aj0 aj0Var3 = hpkePrivateKey.a.getParameters().a;
        if (aj0Var3.equals(aj0Var2) || aj0Var3 == aj0.DHKEM_P256_HKDF_SHA256 || aj0Var3 == aj0.DHKEM_P384_HKDF_SHA384 || aj0Var3 == aj0.DHKEM_P521_HKDF_SHA512) {
            return new HpkeDecrypt(new HpkeKemPrivateKey(Bytes.copyFrom(hpkePrivateKey.getPrivateKeyBytes().toByteArray(InsecureSecretKeyAccess.get())), hpkePrivateKey.getPublicKey().getPublicKeyBytes()), hpkeKemCreateKem, hpkeKdfCreateKdf, hpkeAeadCreateAead, i, hpkePrivateKey.getOutputPrefix());
        }
        p5.j("Unrecognized HPKE KEM identifier");
        return null;
    }

    @Override // com.google.crypto.tink.HybridDecrypt
    public byte[] decrypt(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        byte[] bArr3 = this.f;
        int length = bArr3.length + this.e;
        if (bArr.length < length) {
            p5.j("Ciphertext is too short.");
            return null;
        }
        if (!Util.isPrefix(bArr3, bArr)) {
            p5.j("Invalid ciphertext (output prefix mismatch)");
            return null;
        }
        if (bArr2 == null) {
            bArr2 = new byte[0];
        }
        byte[] bArr4 = bArr2;
        return HpkeContext.createRecipientContext(Arrays.copyOfRange(bArr, bArr3.length, length), this.a, this.b, this.c, this.d, bArr4).open(bArr, length, g);
    }
}
