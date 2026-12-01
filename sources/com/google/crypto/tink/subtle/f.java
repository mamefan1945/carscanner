package com.google.crypto.tink.subtle;

import com.google.crypto.tink.PublicKeySign;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import defpackage.my1;
import defpackage.p5;
import java.math.BigInteger;
import java.security.GeneralSecurityException;
import java.security.MessageDigest;
import java.security.interfaces.RSAPrivateCrtKey;
import java.security.interfaces.RSAPublicKey;
import java.security.spec.RSAPublicKeySpec;
import javax.crypto.Cipher;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class f implements PublicKeySign {
    public final RSAPrivateCrtKey a;
    public final RSAPublicKey b;
    public final Enums.HashType c;
    public final Enums.HashType d;
    public final int e;
    public final byte[] f;
    public final byte[] g;

    public f(RSAPrivateCrtKey rSAPrivateCrtKey, Enums.HashType hashType, Enums.HashType hashType2, int i, byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        if (TinkFipsUtil.useOnlyFips()) {
            p5.j("Can not use RSA PSS in FIPS-mode, as BoringCrypto module is not available.");
            throw null;
        }
        Validators.validateSignatureHash(hashType);
        if (!hashType.equals(hashType2)) {
            p5.j("sigHash and mgf1Hash must be the same");
            throw null;
        }
        Validators.validateRsaModulusSize(rSAPrivateCrtKey.getModulus().bitLength());
        Validators.validateRsaPublicExponent(rSAPrivateCrtKey.getPublicExponent());
        this.a = rSAPrivateCrtKey;
        this.b = (RSAPublicKey) EngineFactory.KEY_FACTORY.getInstance("RSA").generatePublic(new RSAPublicKeySpec(rSAPrivateCrtKey.getModulus(), rSAPrivateCrtKey.getPublicExponent()));
        this.c = hashType;
        this.d = hashType2;
        this.e = i;
        this.f = bArr;
        this.g = bArr2;
    }

    @Override // com.google.crypto.tink.PublicKeySign
    public final byte[] sign(byte[] bArr) throws GeneralSecurityException {
        int i;
        RSAPublicKey rSAPublicKey = this.b;
        int iBitLength = rSAPublicKey.getModulus().bitLength();
        int i2 = iBitLength - 1;
        Enums.HashType hashType = this.c;
        Validators.validateSignatureHash(hashType);
        MessageDigest engineFactory = EngineFactory.MESSAGE_DIGEST.getInstance(SubtleUtil.toDigestAlgo(hashType));
        engineFactory.update(bArr);
        byte[] bArr2 = this.g;
        if (bArr2.length != 0) {
            engineFactory.update(bArr2);
        }
        byte[] bArrDigest = engineFactory.digest();
        int digestLength = engineFactory.getDigestLength();
        int i3 = 1;
        int i4 = ((iBitLength - 2) / 8) + 1;
        int i5 = this.e;
        if (i4 < digestLength + i5 + 2) {
            p5.j("encoding error");
            return null;
        }
        byte[] bArrRandBytes = Random.randBytes(i5);
        int i6 = digestLength + 8;
        byte[] bArr3 = new byte[i6 + i5];
        System.arraycopy(bArrDigest, 0, bArr3, 8, digestLength);
        System.arraycopy(bArrRandBytes, 0, bArr3, i6, bArrRandBytes.length);
        byte[] bArrDigest2 = engineFactory.digest(bArr3);
        int i7 = (i4 - digestLength) - 1;
        byte[] bArr4 = new byte[i7];
        int i8 = (i4 - i5) - digestLength;
        bArr4[i8 - 2] = 1;
        System.arraycopy(bArrRandBytes, 0, bArr4, i8 - 1, bArrRandBytes.length);
        byte[] bArrMgf1 = SubtleUtil.mgf1(bArrDigest2, i7, this.d);
        byte[] bArr5 = new byte[i7];
        for (int i9 = 0; i9 < i7; i9++) {
            bArr5[i9] = (byte) (bArr4[i9] ^ bArrMgf1[i9]);
        }
        int i10 = 0;
        while (true) {
            i = i3;
            if (i10 >= (((long) i4) * 8) - ((long) i2)) {
                break;
            }
            int i11 = i10 / 8;
            bArr5[i11] = (byte) ((~(i << (7 - (i10 % 8)))) & bArr5[i11]);
            i10++;
            i3 = i;
        }
        int i12 = digestLength + i7;
        byte[] bArr6 = new byte[i12 + 1];
        System.arraycopy(bArr5, 0, bArr6, 0, i7);
        System.arraycopy(bArrDigest2, 0, bArr6, i7, bArrDigest2.length);
        bArr6[i12] = -68;
        EngineFactory<EngineWrapper.TCipher, Cipher> engineFactory2 = EngineFactory.CIPHER;
        Cipher engineFactory3 = engineFactory2.getInstance("RSA/ECB/NOPADDING");
        engineFactory3.init(2, this.a);
        byte[] bArrDoFinal = engineFactory3.doFinal(bArr6);
        Cipher engineFactory4 = engineFactory2.getInstance("RSA/ECB/NOPADDING");
        engineFactory4.init(i, rSAPublicKey);
        if (!new BigInteger(i, bArr6).equals(new BigInteger(i, engineFactory4.doFinal(bArrDoFinal)))) {
            my1.k("Security bug: RSA signature computation error");
            return null;
        }
        byte[] bArr7 = this.f;
        if (bArr7.length == 0) {
            return bArrDoFinal;
        }
        byte[][] bArr8 = new byte[2][];
        bArr8[0] = bArr7;
        bArr8[i] = bArrDoFinal;
        return Bytes.concat(bArr8);
    }
}
