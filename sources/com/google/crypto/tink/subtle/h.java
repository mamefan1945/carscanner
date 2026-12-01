package com.google.crypto.tink.subtle;

import com.google.crypto.tink.PublicKeyVerify;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.Util;
import defpackage.p5;
import java.math.BigInteger;
import java.security.GeneralSecurityException;
import java.security.MessageDigest;
import java.security.interfaces.RSAPublicKey;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class h implements PublicKeyVerify {
    public final RSAPublicKey a;
    public final Enums.HashType b;
    public final Enums.HashType c;
    public final int d;
    public final byte[] e;
    public final byte[] f;

    public h(RSAPublicKey rSAPublicKey, Enums.HashType hashType, Enums.HashType hashType2, int i, byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        if (TinkFipsUtil.useOnlyFips()) {
            p5.j("Can not use RSA PSS in FIPS-mode, as BoringCrypto module is not available.");
            throw null;
        }
        Validators.validateSignatureHash(hashType);
        if (!hashType.equals(hashType2)) {
            p5.j("sigHash and mgf1Hash must be the same");
            throw null;
        }
        Validators.validateRsaModulusSize(rSAPublicKey.getModulus().bitLength());
        Validators.validateRsaPublicExponent(rSAPublicKey.getPublicExponent());
        this.a = rSAPublicKey;
        this.b = hashType;
        this.c = hashType2;
        this.d = i;
        this.e = bArr;
        this.f = bArr2;
    }

    public final void a(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        RSAPublicKey rSAPublicKey = this.a;
        BigInteger publicExponent = rSAPublicKey.getPublicExponent();
        BigInteger modulus = rSAPublicKey.getModulus();
        int iBitLength = (modulus.bitLength() + 7) / 8;
        int iBitLength2 = (modulus.bitLength() + 6) / 8;
        if (iBitLength != bArr.length) {
            p5.j("invalid signature's length");
            return;
        }
        BigInteger bigIntegerBytes2Integer = SubtleUtil.bytes2Integer(bArr);
        if (bigIntegerBytes2Integer.compareTo(modulus) >= 0) {
            p5.j("signature out of range");
            return;
        }
        byte[] bArrInteger2Bytes = SubtleUtil.integer2Bytes(bigIntegerBytes2Integer.modPow(publicExponent, modulus), iBitLength2);
        byte b = 1;
        int iBitLength3 = modulus.bitLength() - 1;
        Enums.HashType hashType = this.b;
        Validators.validateSignatureHash(hashType);
        MessageDigest engineFactory = EngineFactory.MESSAGE_DIGEST.getInstance(SubtleUtil.toDigestAlgo(hashType));
        engineFactory.update(bArr2);
        byte[] bArr3 = this.f;
        if (bArr3.length != 0) {
            engineFactory.update(bArr3);
        }
        byte[] bArrDigest = engineFactory.digest();
        int digestLength = engineFactory.getDigestLength();
        int length = bArrInteger2Bytes.length;
        int i = this.d;
        if (length < digestLength + i + 2) {
            p5.j("inconsistent");
            return;
        }
        if (bArrInteger2Bytes[bArrInteger2Bytes.length - 1] != -68) {
            p5.j("inconsistent");
            return;
        }
        int i2 = length - digestLength;
        int i3 = i2 - 1;
        byte[] bArrCopyOf = Arrays.copyOf(bArrInteger2Bytes, i3);
        byte[] bArrCopyOfRange = Arrays.copyOfRange(bArrInteger2Bytes, bArrCopyOf.length, bArrCopyOf.length + digestLength);
        int i4 = 0;
        while (true) {
            int i5 = i4;
            byte b2 = b;
            long j = (((long) length) * 8) - ((long) iBitLength3);
            if (i4 < j) {
                if (((bArrCopyOf[i5 / 8] >> (7 - (i5 % 8))) & 1) != 0) {
                    p5.j("inconsistent");
                    return;
                } else {
                    i4 = i5 + 1;
                    b = b2;
                }
            } else {
                byte[] bArrMgf1 = SubtleUtil.mgf1(bArrCopyOfRange, i3, this.c);
                int length2 = bArrMgf1.length;
                byte[] bArr4 = new byte[length2];
                for (int i6 = 0; i6 < length2; i6++) {
                    bArr4[i6] = (byte) (bArrMgf1[i6] ^ bArrCopyOf[i6]);
                }
                for (int i7 = 0; i7 <= j; i7++) {
                    int i8 = i7 / 8;
                    bArr4[i8] = (byte) ((~(b2 << (7 - (i7 % 8)))) & bArr4[i8]);
                }
                int i9 = 0;
                while (true) {
                    int i10 = (i2 - i) - 2;
                    if (i9 >= i10) {
                        if (bArr4[i10] != b2) {
                            p5.j("inconsistent");
                            return;
                        }
                        byte[] bArrCopyOfRange2 = Arrays.copyOfRange(bArr4, length2 - i, length2);
                        int i11 = digestLength + 8;
                        byte[] bArr5 = new byte[i + i11];
                        System.arraycopy(bArrDigest, 0, bArr5, 8, bArrDigest.length);
                        System.arraycopy(bArrCopyOfRange2, 0, bArr5, i11, bArrCopyOfRange2.length);
                        if (Bytes.equal(engineFactory.digest(bArr5), bArrCopyOfRange)) {
                            return;
                        }
                        p5.j("inconsistent");
                        return;
                    }
                    if (bArr4[i9] != 0) {
                        p5.j("inconsistent");
                        return;
                    }
                    i9++;
                }
            }
        }
    }

    @Override // com.google.crypto.tink.PublicKeyVerify
    public final void verify(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        byte[] bArr3 = this.e;
        if (bArr3.length == 0) {
            a(bArr, bArr2);
        } else if (Util.isPrefix(bArr3, bArr)) {
            a(Arrays.copyOfRange(bArr, bArr3.length, bArr.length), bArr2);
        } else {
            p5.j("Invalid signature (output prefix mismatch)");
        }
    }
}
