package com.google.crypto.tink.subtle;

import com.google.crypto.tink.Aead;
import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.aead.AesEaxKey;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.Util;
import defpackage.jj1;
import defpackage.p5;
import defpackage.t4;
import java.security.GeneralSecurityException;
import java.util.Arrays;
import javax.crypto.AEADBadTagException;
import javax.crypto.Cipher;
import javax.crypto.spec.IvParameterSpec;
import javax.crypto.spec.SecretKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesEaxJce implements Aead {
    public static final TinkFipsUtil.AlgorithmFipsCompatibility FIPS = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_NOT_FIPS;
    public static final t4 e = new t4((byte) 1);
    public final byte[] a;
    public final PrfAesCmac b;
    public final SecretKeySpec c;
    public final int d;

    private AesEaxJce(byte[] bArr, int i, byte[] bArr2) throws GeneralSecurityException {
        if (!FIPS.isCompatible()) {
            p5.j("Can not use AES-EAX in FIPS-mode.");
            throw null;
        }
        if (i != 12 && i != 16) {
            jj1.h("IV size should be either 12 or 16 bytes");
            throw null;
        }
        this.d = i;
        Validators.validateAesKeySize(bArr.length);
        this.c = new SecretKeySpec(bArr, "AES");
        this.b = new PrfAesCmac(bArr);
        this.a = bArr2;
    }

    public static Aead create(AesEaxKey aesEaxKey) throws GeneralSecurityException {
        if (!FIPS.isCompatible()) {
            p5.j("Can not use AES-EAX in FIPS-mode.");
            return null;
        }
        if (aesEaxKey.getParameters().getTagSizeBytes() == 16) {
            return new AesEaxJce(aesEaxKey.getKeyBytes().toByteArray(InsecureSecretKeyAccess.get()), aesEaxKey.getParameters().getIvSizeBytes(), aesEaxKey.getOutputPrefix().toByteArray());
        }
        throw new GeneralSecurityException("AesEaxJce only supports 16 byte tag size, not " + aesEaxKey.getParameters().getTagSizeBytes());
    }

    public final byte[] a(int i, byte[] bArr, int i2, int i3) {
        byte[] bArr2 = new byte[i3 + 16];
        bArr2[15] = (byte) i;
        System.arraycopy(bArr, i2, bArr2, 16, i3);
        return this.b.compute(bArr2, 16);
    }

    @Override // com.google.crypto.tink.Aead
    public byte[] decrypt(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        int length = bArr.length;
        byte[] bArr3 = this.a;
        int length2 = length - bArr3.length;
        int i = this.d;
        int i2 = (length2 - i) - 16;
        if (i2 < 0) {
            p5.j("ciphertext too short");
            return null;
        }
        if (!Util.isPrefix(bArr3, bArr)) {
            p5.j("Decryption failed (OutputPrefix mismatch).");
            return null;
        }
        byte[] bArrA = a(0, bArr, bArr3.length, i);
        if (bArr2 == null) {
            bArr2 = new byte[0];
        }
        byte[] bArrA2 = a(1, bArr2, 0, bArr2.length);
        byte[] bArrA3 = a(2, bArr, bArr3.length + i, i2);
        int length3 = bArr.length - 16;
        byte b = 0;
        for (int i3 = 0; i3 < 16; i3++) {
            b = (byte) (b | (((bArr[length3 + i3] ^ bArrA2[i3]) ^ bArrA[i3]) ^ bArrA3[i3]));
        }
        if (b != 0) {
            throw new AEADBadTagException("tag mismatch");
        }
        Cipher cipher = (Cipher) e.get();
        cipher.init(1, this.c, new IvParameterSpec(bArrA));
        return cipher.doFinal(bArr, bArr3.length + i, i2);
    }

    @Override // com.google.crypto.tink.Aead
    public byte[] encrypt(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        int length = bArr.length;
        byte[] bArr3 = this.a;
        int length2 = Integer.MAX_VALUE - bArr3.length;
        int i = this.d;
        if (length > (length2 - i) - 16) {
            p5.j("plaintext too long");
            return null;
        }
        byte[] bArrCopyOf = Arrays.copyOf(bArr3, bArr3.length + i + bArr.length + 16);
        byte[] bArrRandBytes = Random.randBytes(i);
        System.arraycopy(bArrRandBytes, 0, bArrCopyOf, bArr3.length, i);
        byte[] bArrA = a(0, bArrRandBytes, 0, bArrRandBytes.length);
        if (bArr2 == null) {
            bArr2 = new byte[0];
        }
        byte[] bArrA2 = a(1, bArr2, 0, bArr2.length);
        Cipher cipher = (Cipher) e.get();
        cipher.init(1, this.c, new IvParameterSpec(bArrA));
        cipher.doFinal(bArr, 0, bArr.length, bArrCopyOf, bArr3.length + i);
        byte[] bArrA3 = a(2, bArrCopyOf, bArr3.length + i, bArr.length);
        int length3 = bArr3.length + bArr.length + i;
        for (int i2 = 0; i2 < 16; i2++) {
            bArrCopyOf[length3 + i2] = (byte) ((bArrA2[i2] ^ bArrA[i2]) ^ bArrA3[i2]);
        }
        return bArrCopyOf;
    }

    public AesEaxJce(byte[] bArr, int i) {
        this(bArr, i, new byte[0]);
    }
}
