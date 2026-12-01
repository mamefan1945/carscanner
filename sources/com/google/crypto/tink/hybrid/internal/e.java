package com.google.crypto.tink.hybrid.internal;

import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.subtle.Bytes;
import defpackage.g9;
import defpackage.l40;
import defpackage.p5;
import java.nio.charset.Charset;
import java.security.GeneralSecurityException;
import java.util.Arrays;
import javax.crypto.Mac;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e implements HpkeKem {
    public final l40 a;
    public final X25519 b;

    public e(l40 l40Var) {
        X25519 dVar;
        this.a = l40Var;
        try {
            dVar = X25519Conscrypt.create();
        } catch (GeneralSecurityException unused) {
            dVar = new d();
        }
        this.b = dVar;
    }

    @Override // com.google.crypto.tink.hybrid.internal.HpkeKem
    public final g9 a(byte[] bArr, HpkeKemPrivateKey hpkeKemPrivateKey) throws GeneralSecurityException {
        X25519 x25519 = this.b;
        X25519.KeyPair keyPairGenerateKeyPair = x25519.generateKeyPair();
        byte[] bArr2 = keyPairGenerateKeyPair.privateKey;
        byte[] bArr3 = keyPairGenerateKeyPair.publicKey;
        byte[] bArrConcat = Bytes.concat(x25519.computeSharedSecret(bArr2, bArr), x25519.computeSharedSecret(hpkeKemPrivateKey.a.toByteArray(), bArr));
        byte[] bArrConcat2 = Bytes.concat(bArr3, bArr, hpkeKemPrivateKey.b.toByteArray());
        byte[] bArrConcat3 = Bytes.concat(HpkeUtil.a, HpkeUtil.X25519_HKDF_SHA256_KEM_ID);
        l40 l40Var = this.a;
        int macLength = Mac.getInstance(l40Var.a).getMacLength();
        byte[] bArr4 = HpkeUtil.c;
        Charset charset = Util.UTF_8;
        return new g9(l40Var.f(l40Var.g(Bytes.concat(bArr4, bArrConcat3, "eae_prk".getBytes(charset), bArrConcat), null), macLength, Bytes.concat(HpkeUtil.intToByteArray(2, macLength), bArr4, bArrConcat3, "shared_secret".getBytes(charset), bArrConcat2)), bArr3, (byte) 12);
    }

    @Override // com.google.crypto.tink.hybrid.internal.HpkeKem
    public final byte[] b(byte[] bArr, HpkeKemPrivateKey hpkeKemPrivateKey, byte[] bArr2) throws GeneralSecurityException {
        byte[] byteArray = hpkeKemPrivateKey.a.toByteArray();
        X25519 x25519 = this.b;
        byte[] bArrConcat = Bytes.concat(x25519.computeSharedSecret(byteArray, bArr), x25519.computeSharedSecret(byteArray, bArr2));
        byte[] bArrConcat2 = Bytes.concat(bArr, hpkeKemPrivateKey.b.toByteArray(), bArr2);
        byte[] bArrConcat3 = Bytes.concat(HpkeUtil.a, HpkeUtil.X25519_HKDF_SHA256_KEM_ID);
        l40 l40Var = this.a;
        int macLength = Mac.getInstance(l40Var.a).getMacLength();
        byte[] bArr3 = HpkeUtil.c;
        Charset charset = Util.UTF_8;
        return l40Var.f(l40Var.g(Bytes.concat(bArr3, bArrConcat3, "eae_prk".getBytes(charset), bArrConcat), null), macLength, Bytes.concat(HpkeUtil.intToByteArray(2, macLength), bArr3, bArrConcat3, "shared_secret".getBytes(charset), bArrConcat2));
    }

    @Override // com.google.crypto.tink.hybrid.internal.HpkeKem
    public final g9 c(byte[] bArr) throws GeneralSecurityException {
        X25519 x25519 = this.b;
        X25519.KeyPair keyPairGenerateKeyPair = x25519.generateKeyPair();
        byte[] bArr2 = keyPairGenerateKeyPair.privateKey;
        byte[] bArr3 = keyPairGenerateKeyPair.publicKey;
        byte[] bArrComputeSharedSecret = x25519.computeSharedSecret(bArr2, bArr);
        byte[] bArrConcat = Bytes.concat(bArr3, bArr);
        byte[] bArrConcat2 = Bytes.concat(HpkeUtil.a, HpkeUtil.X25519_HKDF_SHA256_KEM_ID);
        l40 l40Var = this.a;
        int macLength = Mac.getInstance(l40Var.a).getMacLength();
        byte[] bArr4 = HpkeUtil.c;
        Charset charset = Util.UTF_8;
        return new g9(l40Var.f(l40Var.g(Bytes.concat(bArr4, bArrConcat2, "eae_prk".getBytes(charset), bArrComputeSharedSecret), null), macLength, Bytes.concat(HpkeUtil.intToByteArray(2, macLength), bArr4, bArrConcat2, "shared_secret".getBytes(charset), bArrConcat)), bArr3, (byte) 12);
    }

    @Override // com.google.crypto.tink.hybrid.internal.HpkeKem
    public final byte[] d(byte[] bArr, HpkeKemPrivateKey hpkeKemPrivateKey) throws GeneralSecurityException {
        byte[] bArrComputeSharedSecret = this.b.computeSharedSecret(hpkeKemPrivateKey.a.toByteArray(), bArr);
        byte[] bArrConcat = Bytes.concat(bArr, hpkeKemPrivateKey.b.toByteArray());
        byte[] bArrConcat2 = Bytes.concat(HpkeUtil.a, HpkeUtil.X25519_HKDF_SHA256_KEM_ID);
        l40 l40Var = this.a;
        int macLength = Mac.getInstance(l40Var.a).getMacLength();
        byte[] bArr2 = HpkeUtil.c;
        Charset charset = Util.UTF_8;
        return l40Var.f(l40Var.g(Bytes.concat(bArr2, bArrConcat2, "eae_prk".getBytes(charset), bArrComputeSharedSecret), null), macLength, Bytes.concat(HpkeUtil.intToByteArray(2, macLength), bArr2, bArrConcat2, "shared_secret".getBytes(charset), bArrConcat));
    }

    @Override // com.google.crypto.tink.hybrid.internal.HpkeKem
    public final byte[] e() throws GeneralSecurityException {
        if (Arrays.equals(this.a.b(), HpkeUtil.HKDF_SHA256_KDF_ID)) {
            return HpkeUtil.X25519_HKDF_SHA256_KEM_ID;
        }
        p5.j("Could not determine HPKE KEM ID");
        return null;
    }
}
