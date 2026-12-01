package com.google.crypto.tink.subtle;

import com.google.crypto.tink.DeterministicAead;
import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.daead.AesSivKey;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.mac.internal.AesUtil;
import defpackage.b2;
import defpackage.gi;
import defpackage.p5;
import defpackage.t4;
import java.security.GeneralSecurityException;
import java.security.InvalidKeyException;
import java.util.Arrays;
import java.util.List;
import javax.crypto.AEADBadTagException;
import javax.crypto.Cipher;
import javax.crypto.spec.IvParameterSpec;
import javax.crypto.spec.SecretKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesSiv implements DeterministicAead {
    public static final TinkFipsUtil.AlgorithmFipsCompatibility FIPS = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_NOT_FIPS;
    public static final List d = Arrays.asList(64);
    public static final byte[] e = new byte[16];
    public static final byte[] f = {0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1};
    public static final t4 g = new t4((byte) 4);
    public final PrfAesCmac a;
    public final byte[] b;
    public final byte[] c;

    private AesSiv(byte[] bArr, com.google.crypto.tink.util.Bytes bytes) throws GeneralSecurityException {
        if (!FIPS.isCompatible()) {
            p5.j("Can not use AES-SIV in FIPS-mode.");
            throw null;
        }
        if (!d.contains(Integer.valueOf(bArr.length))) {
            throw new InvalidKeyException(b2.r(new StringBuilder("invalid key size: "), " bytes; key must have 64 bytes", bArr.length));
        }
        byte[] bArrCopyOfRange = Arrays.copyOfRange(bArr, 0, bArr.length / 2);
        this.b = Arrays.copyOfRange(bArr, bArr.length / 2, bArr.length);
        this.a = new PrfAesCmac(bArrCopyOfRange);
        this.c = bytes.toByteArray();
    }

    public static DeterministicAead create(AesSivKey aesSivKey) {
        return new AesSiv(aesSivKey.getKeyBytes().toByteArray(InsecureSecretKeyAccess.get()), aesSivKey.getOutputPrefix());
    }

    public final byte[] a(byte[]... bArr) throws GeneralSecurityException {
        int length = bArr.length;
        PrfAesCmac prfAesCmac = this.a;
        if (length == 0) {
            return prfAesCmac.compute(f, 16);
        }
        byte[] bArrCompute = prfAesCmac.compute(e, 16);
        for (int i = 0; i < bArr.length - 1; i++) {
            byte[] bArr2 = bArr[i];
            if (bArr2 == null) {
                bArr2 = new byte[0];
            }
            bArrCompute = Bytes.xor(AesUtil.dbl(bArrCompute), prfAesCmac.compute(bArr2, 16));
        }
        byte[] bArr3 = bArr[bArr.length - 1];
        return prfAesCmac.compute(bArr3.length >= 16 ? Bytes.xorEnd(bArr3, bArrCompute) : Bytes.xor(AesUtil.cmacPad(bArr3), AesUtil.dbl(bArrCompute)), 16);
    }

    @Override // com.google.crypto.tink.DeterministicAead
    public byte[] decryptDeterministically(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        int length = bArr.length;
        byte[] bArr3 = this.c;
        if (length < bArr3.length + 16) {
            p5.j("Ciphertext too short.");
            return null;
        }
        if (!Util.isPrefix(bArr3, bArr)) {
            p5.j("Decryption failed (OutputPrefix mismatch).");
            return null;
        }
        Cipher cipher = (Cipher) g.get();
        byte[] bArrCopyOfRange = Arrays.copyOfRange(bArr, bArr3.length, bArr3.length + 16);
        byte[] bArr4 = (byte[]) bArrCopyOfRange.clone();
        bArr4[8] = (byte) (bArr4[8] & gi.MAX_VALUE);
        bArr4[12] = (byte) (bArr4[12] & gi.MAX_VALUE);
        cipher.init(2, new SecretKeySpec(this.b, "AES"), new IvParameterSpec(bArr4));
        int length2 = bArr3.length + 16;
        int length3 = bArr.length - length2;
        byte[] bArrDoFinal = cipher.doFinal(bArr, length2, length3);
        if (length3 == 0 && bArrDoFinal == null && SubtleUtil.isAndroid()) {
            bArrDoFinal = new byte[0];
        }
        if (Bytes.equal(bArrCopyOfRange, a(bArr2, bArrDoFinal))) {
            return bArrDoFinal;
        }
        throw new AEADBadTagException("Integrity check failed.");
    }

    @Override // com.google.crypto.tink.DeterministicAead
    public byte[] encryptDeterministically(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        int length = bArr.length;
        byte[] bArr3 = this.c;
        if (length > 2147483631 - bArr3.length) {
            p5.j("plaintext too long");
            return null;
        }
        Cipher cipher = (Cipher) g.get();
        byte[] bArrA = a(bArr2, bArr);
        byte[] bArr4 = (byte[]) bArrA.clone();
        bArr4[8] = (byte) (bArr4[8] & gi.MAX_VALUE);
        bArr4[12] = (byte) (bArr4[12] & gi.MAX_VALUE);
        cipher.init(1, new SecretKeySpec(this.b, "AES"), new IvParameterSpec(bArr4));
        byte[] bArrCopyOf = Arrays.copyOf(bArr3, bArr3.length + bArrA.length + bArr.length);
        System.arraycopy(bArrA, 0, bArrCopyOf, bArr3.length, bArrA.length);
        if (cipher.doFinal(bArr, 0, bArr.length, bArrCopyOf, bArr3.length + bArrA.length) == bArr.length) {
            return bArrCopyOf;
        }
        p5.j("not enough data written");
        return null;
    }

    public AesSiv(byte[] bArr) {
        this(bArr, com.google.crypto.tink.util.Bytes.copyFrom(new byte[0]));
    }
}
