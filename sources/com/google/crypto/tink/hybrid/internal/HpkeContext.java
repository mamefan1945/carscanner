package com.google.crypto.tink.hybrid.internal;

import com.google.crypto.tink.hybrid.HpkePublicKey;
import com.google.crypto.tink.internal.BigIntegerEncoding;
import com.google.crypto.tink.subtle.Bytes;
import defpackage.g9;
import java.math.BigInteger;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class HpkeContext {
    public static final byte[] g = new byte[0];
    public final HpkeAead a;
    public final BigInteger b;
    public final byte[] c;
    public final byte[] d;
    public final byte[] e;
    public BigInteger f = BigInteger.ZERO;

    public HpkeContext(byte[] bArr, byte[] bArr2, byte[] bArr3, BigInteger bigInteger, HpkeAead hpkeAead) {
        this.e = bArr;
        this.c = bArr2;
        this.d = bArr3;
        this.b = bigInteger;
        this.a = hpkeAead;
    }

    public static HpkeContext b(byte[] bArr, byte[] bArr2, byte[] bArr3, HpkeKem hpkeKem, HpkeKdf hpkeKdf, HpkeAead hpkeAead, byte[] bArr4) {
        byte[] bArrConcat = Bytes.concat(HpkeUtil.b, hpkeKem.e(), hpkeKdf.b(), hpkeAead.g());
        byte[] bArr5 = HpkeUtil.EMPTY_SALT;
        byte[] bArr6 = g;
        byte[] bArrConcat2 = Bytes.concat(bArr, hpkeKdf.d(bArr5, bArr6, "psk_id_hash", bArrConcat), hpkeKdf.d(bArr5, bArr4, "info_hash", bArrConcat));
        byte[] bArrD = hpkeKdf.d(bArr3, bArr6, "secret", bArrConcat);
        byte[] bArrC = hpkeKdf.c("key", bArrD, bArrConcat2, bArrConcat, hpkeAead.e());
        byte[] bArrC2 = hpkeKdf.c("base_nonce", bArrD, bArrConcat2, bArrConcat, 12);
        BigInteger bigInteger = BigInteger.ONE;
        return new HpkeContext(bArr2, bArrC, bArrC2, bigInteger.shiftLeft(96).subtract(bigInteger), hpkeAead);
    }

    public static HpkeContext createAuthRecipientContext(byte[] bArr, HpkeKemPrivateKey hpkeKemPrivateKey, HpkeKem hpkeKem, HpkeKdf hpkeKdf, HpkeAead hpkeAead, byte[] bArr2, HpkePublicKey hpkePublicKey) {
        return b(HpkeUtil.AUTH_MODE, bArr, hpkeKem.b(bArr, hpkeKemPrivateKey, hpkePublicKey.getPublicKeyBytes().toByteArray()), hpkeKem, hpkeKdf, hpkeAead, bArr2);
    }

    public static HpkeContext createAuthSenderContext(HpkePublicKey hpkePublicKey, HpkeKem hpkeKem, HpkeKdf hpkeKdf, HpkeAead hpkeAead, byte[] bArr, HpkeKemPrivateKey hpkeKemPrivateKey) {
        g9 g9VarA = hpkeKem.a(hpkePublicKey.getPublicKeyBytes().toByteArray(), hpkeKemPrivateKey);
        return b(HpkeUtil.AUTH_MODE, (byte[]) g9VarA.c, (byte[]) g9VarA.b, hpkeKem, hpkeKdf, hpkeAead, bArr);
    }

    public static HpkeContext createRecipientContext(byte[] bArr, HpkeKemPrivateKey hpkeKemPrivateKey, HpkeKem hpkeKem, HpkeKdf hpkeKdf, HpkeAead hpkeAead, byte[] bArr2) {
        return b(HpkeUtil.BASE_MODE, bArr, hpkeKem.d(bArr, hpkeKemPrivateKey), hpkeKem, hpkeKdf, hpkeAead, bArr2);
    }

    public final synchronized byte[] a() {
        byte[] bArrXor;
        byte[] bArr = this.d;
        BigInteger bigInteger = this.f;
        this.a.getClass();
        bArrXor = Bytes.xor(bArr, BigIntegerEncoding.toBigEndianBytesOfFixedLength(bigInteger, 12));
        if (this.f.compareTo(this.b) >= 0) {
            throw new GeneralSecurityException("message limit reached");
        }
        this.f = this.f.add(BigInteger.ONE);
        return bArrXor;
    }

    public byte[] getEncapsulatedKey() {
        return this.e;
    }

    public byte[] open(byte[] bArr, int i, byte[] bArr2) {
        return this.a.a(this.c, a(), bArr, i, bArr2);
    }

    public byte[] seal(byte[] bArr, int i, byte[] bArr2) {
        return this.a.b(this.c, a(), bArr, i, bArr2);
    }

    public byte[] open(byte[] bArr, byte[] bArr2) {
        return open(bArr, 0, bArr2);
    }

    public byte[] seal(byte[] bArr, byte[] bArr2) {
        return this.a.d(this.c, a(), bArr, bArr2);
    }
}
