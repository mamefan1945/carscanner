package com.google.crypto.tink.subtle;

import com.google.crypto.tink.PublicKeyVerify;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.Util;
import defpackage.my1;
import defpackage.p5;
import java.math.BigInteger;
import java.security.GeneralSecurityException;
import java.security.MessageDigest;
import java.security.interfaces.RSAPublicKey;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d implements PublicKeyVerify {
    public final RSAPublicKey a;
    public final Enums.HashType b;
    public final byte[] c;
    public final byte[] d;

    public d(RSAPublicKey rSAPublicKey, Enums.HashType hashType, byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        if (TinkFipsUtil.useOnlyFips()) {
            p5.j("Conscrypt is not available, and we cannot use Java Implementation of RSA-PKCS1.5 in FIPS-mode.");
            throw null;
        }
        Validators.validateSignatureHash(hashType);
        Validators.validateRsaModulusSize(rSAPublicKey.getModulus().bitLength());
        Validators.validateRsaPublicExponent(rSAPublicKey.getPublicExponent());
        this.a = rSAPublicKey;
        this.b = hashType;
        this.c = bArr;
        this.d = bArr2;
    }

    public final void a(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        byte[] bArrDecode;
        RSAPublicKey rSAPublicKey = this.a;
        BigInteger publicExponent = rSAPublicKey.getPublicExponent();
        BigInteger modulus = rSAPublicKey.getModulus();
        int iBitLength = (modulus.bitLength() + 7) / 8;
        if (iBitLength != bArr.length) {
            p5.j("invalid signature's length");
            return;
        }
        BigInteger bigIntegerBytes2Integer = SubtleUtil.bytes2Integer(bArr);
        if (bigIntegerBytes2Integer.compareTo(modulus) >= 0) {
            p5.j("signature out of range");
            return;
        }
        byte[] bArrInteger2Bytes = SubtleUtil.integer2Bytes(bigIntegerBytes2Integer.modPow(publicExponent, modulus), iBitLength);
        Enums.HashType hashType = this.b;
        Validators.validateSignatureHash(hashType);
        MessageDigest engineFactory = EngineFactory.MESSAGE_DIGEST.getInstance(SubtleUtil.toDigestAlgo(hashType));
        engineFactory.update(bArr2);
        byte[] bArr3 = this.d;
        if (bArr3.length != 0) {
            engineFactory.update(bArr3);
        }
        byte[] bArrDigest = engineFactory.digest();
        int i = c.a[hashType.ordinal()];
        int i2 = 2;
        if (i == 1) {
            bArrDecode = Hex.decode("3031300d060960864801650304020105000420");
        } else if (i == 2) {
            bArrDecode = Hex.decode("3041300d060960864801650304020205000430");
        } else {
            if (i != 3) {
                my1.i(hashType, "Unsupported hash ");
                return;
            }
            bArrDecode = Hex.decode("3051300d060960864801650304020305000440");
        }
        int length = bArrDecode.length + bArrDigest.length;
        if (iBitLength < length + 11) {
            p5.j("intended encoded message length too short");
            return;
        }
        byte[] bArr4 = new byte[iBitLength];
        bArr4[0] = 0;
        bArr4[1] = 1;
        int i3 = 0;
        while (i3 < (iBitLength - length) - 3) {
            bArr4[i2] = -1;
            i3++;
            i2++;
        }
        int i4 = i2 + 1;
        bArr4[i2] = 0;
        System.arraycopy(bArrDecode, 0, bArr4, i4, bArrDecode.length);
        System.arraycopy(bArrDigest, 0, bArr4, i4 + bArrDecode.length, bArrDigest.length);
        if (Bytes.equal(bArrInteger2Bytes, bArr4)) {
            return;
        }
        p5.j("invalid signature");
    }

    @Override // com.google.crypto.tink.PublicKeyVerify
    public final void verify(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        byte[] bArr3 = this.c;
        if (bArr3.length == 0) {
            a(bArr, bArr2);
        } else if (Util.isPrefix(bArr3, bArr)) {
            a(Arrays.copyOfRange(bArr, bArr3.length, bArr.length), bArr2);
        } else {
            p5.j("Invalid signature (output prefix mismatch)");
        }
    }
}
