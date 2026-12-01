package com.google.crypto.tink.subtle;

import com.google.crypto.tink.Aead;
import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.Mac;
import com.google.crypto.tink.aead.AesCtrHmacAeadKey;
import com.google.crypto.tink.internal.Util;
import defpackage.p5;
import java.nio.ByteBuffer;
import java.security.GeneralSecurityException;
import java.util.Arrays;
import javax.crypto.spec.SecretKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class EncryptThenAuthenticate implements Aead {
    public final IndCpaCipher a;
    public final Mac b;
    public final int c;
    public final byte[] d;

    private EncryptThenAuthenticate(IndCpaCipher indCpaCipher, Mac mac, int i, byte[] bArr) {
        this.a = indCpaCipher;
        this.b = mac;
        this.c = i;
        this.d = bArr;
    }

    public static Aead create(AesCtrHmacAeadKey aesCtrHmacAeadKey) {
        return new EncryptThenAuthenticate(new AesCtrJceCipher(aesCtrHmacAeadKey.getAesKeyBytes().toByteArray(InsecureSecretKeyAccess.get()), aesCtrHmacAeadKey.getParameters().getIvSizeBytes()), new PrfMac(new PrfHmacJce("HMAC" + aesCtrHmacAeadKey.getParameters().getHashType(), new SecretKeySpec(aesCtrHmacAeadKey.getHmacKeyBytes().toByteArray(InsecureSecretKeyAccess.get()), "HMAC")), aesCtrHmacAeadKey.getParameters().getTagSizeBytes()), aesCtrHmacAeadKey.getParameters().getTagSizeBytes(), aesCtrHmacAeadKey.getOutputPrefix().toByteArray());
    }

    public static Aead newAesCtrHmac(byte[] bArr, int i, String str, byte[] bArr2, int i2) {
        return new EncryptThenAuthenticate(new AesCtrJceCipher(bArr, i), new PrfMac(new PrfHmacJce(str, new SecretKeySpec(bArr2, "HMAC")), i2), i2);
    }

    @Override // com.google.crypto.tink.Aead
    public byte[] decrypt(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        int length = bArr.length;
        byte[] bArr3 = this.d;
        int length2 = bArr3.length;
        int i = this.c;
        if (length < length2 + i) {
            p5.j("Decryption failed (ciphertext too short).");
            return null;
        }
        if (!Util.isPrefix(bArr3, bArr)) {
            p5.j("Decryption failed (OutputPrefix mismatch).");
            return null;
        }
        byte[] bArrCopyOfRange = Arrays.copyOfRange(bArr, bArr3.length, bArr.length - i);
        byte[] bArrCopyOfRange2 = Arrays.copyOfRange(bArr, bArr.length - i, bArr.length);
        if (bArr2 == null) {
            bArr2 = new byte[0];
        }
        this.b.verifyMac(bArrCopyOfRange2, Bytes.concat(bArr2, bArrCopyOfRange, Arrays.copyOf(ByteBuffer.allocate(8).putLong(((long) bArr2.length) * 8).array(), 8)));
        return this.a.decrypt(bArrCopyOfRange);
    }

    @Override // com.google.crypto.tink.Aead
    public byte[] encrypt(byte[] bArr, byte[] bArr2) {
        byte[] bArrEncrypt = this.a.encrypt(bArr);
        if (bArr2 == null) {
            bArr2 = new byte[0];
        }
        return Bytes.concat(this.d, bArrEncrypt, this.b.computeMac(Bytes.concat(bArr2, bArrEncrypt, Arrays.copyOf(ByteBuffer.allocate(8).putLong(((long) bArr2.length) * 8).array(), 8))));
    }

    public EncryptThenAuthenticate(IndCpaCipher indCpaCipher, Mac mac, int i) {
        this(indCpaCipher, mac, i, new byte[0]);
    }
}
