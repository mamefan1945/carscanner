package com.google.crypto.tink.aead.internal;

import com.google.crypto.tink.Aead;
import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.aead.XChaCha20Poly1305Key;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.subtle.Random;
import com.google.errorprone.annotations.Immutable;
import defpackage.cs;
import defpackage.p5;
import defpackage.vk;
import java.security.GeneralSecurityException;
import java.security.InvalidKeyException;
import java.util.Arrays;
import javax.crypto.Cipher;
import javax.crypto.spec.IvParameterSpec;
import javax.crypto.spec.SecretKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class XChaCha20Poly1305Jce implements Aead {
    public static final TinkFipsUtil.AlgorithmFipsCompatibility c = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_NOT_FIPS;
    public final byte[] a;
    public final byte[] b;

    public XChaCha20Poly1305Jce(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        if (!c.isCompatible()) {
            p5.j("Can not use ChaCha20Poly1305 in FIPS-mode.");
            throw null;
        }
        if (!isSupported()) {
            p5.j("JCE does not support algorithm: ChaCha20-Poly1305");
            throw null;
        }
        if (bArr.length != 32) {
            throw new InvalidKeyException("The key length in bytes must be 32.");
        }
        this.a = bArr;
        this.b = bArr2;
    }

    public static Aead create(XChaCha20Poly1305Key xChaCha20Poly1305Key) {
        return new XChaCha20Poly1305Jce(xChaCha20Poly1305Key.getKeyBytes().toByteArray(InsecureSecretKeyAccess.get()), xChaCha20Poly1305Key.getOutputPrefix().toByteArray());
    }

    public static boolean isSupported() {
        return ChaCha20Poly1305Jce.a() != null;
    }

    @Override // com.google.crypto.tink.Aead
    public byte[] decrypt(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        if (bArr == null) {
            cs.h("ciphertext is null");
            return null;
        }
        int length = bArr.length;
        byte[] bArr3 = this.b;
        if (length < bArr3.length + 40) {
            p5.j("ciphertext too short");
            return null;
        }
        if (!Util.isPrefix(bArr3, bArr)) {
            p5.j("Decryption failed (OutputPrefix mismatch).");
            return null;
        }
        byte[] bArr4 = new byte[24];
        System.arraycopy(bArr, bArr3.length, bArr4, 0, 24);
        SecretKeySpec secretKeySpec = new SecretKeySpec(vk.a(this.a, bArr4), "ChaCha20");
        byte[] bArr5 = new byte[12];
        System.arraycopy(bArr4, 16, bArr5, 4, 8);
        IvParameterSpec ivParameterSpec = new IvParameterSpec(bArr5);
        Cipher cipherA = ChaCha20Poly1305Jce.a();
        cipherA.init(2, secretKeySpec, ivParameterSpec);
        if (bArr2 != null && bArr2.length != 0) {
            cipherA.updateAAD(bArr2);
        }
        return cipherA.doFinal(bArr, bArr3.length + 24, (bArr.length - bArr3.length) - 24);
    }

    @Override // com.google.crypto.tink.Aead
    public byte[] encrypt(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        if (bArr == null) {
            cs.h("plaintext is null");
            return null;
        }
        byte[] bArrRandBytes = Random.randBytes(24);
        SecretKeySpec secretKeySpec = new SecretKeySpec(vk.a(this.a, bArrRandBytes), "ChaCha20");
        byte[] bArr3 = new byte[12];
        System.arraycopy(bArrRandBytes, 16, bArr3, 4, 8);
        IvParameterSpec ivParameterSpec = new IvParameterSpec(bArr3);
        Cipher cipherA = ChaCha20Poly1305Jce.a();
        cipherA.init(1, secretKeySpec, ivParameterSpec);
        if (bArr2 != null && bArr2.length != 0) {
            cipherA.updateAAD(bArr2);
        }
        int outputSize = cipherA.getOutputSize(bArr.length);
        byte[] bArr4 = this.b;
        if (outputSize > 2147483623 - bArr4.length) {
            p5.j("plaintext too long");
            return null;
        }
        byte[] bArrCopyOf = Arrays.copyOf(bArr4, bArr4.length + 24 + outputSize);
        System.arraycopy(bArrRandBytes, 0, bArrCopyOf, bArr4.length, 24);
        if (cipherA.doFinal(bArr, 0, bArr.length, bArrCopyOf, bArr4.length + 24) == outputSize) {
            return bArrCopyOf;
        }
        p5.j("not enough data written");
        return null;
    }
}
