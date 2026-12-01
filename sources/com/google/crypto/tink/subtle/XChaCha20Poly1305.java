package com.google.crypto.tink.subtle;

import com.google.crypto.tink.Aead;
import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.aead.XChaCha20Poly1305Key;
import com.google.crypto.tink.aead.internal.InsecureNonceXChaCha20Poly1305;
import com.google.crypto.tink.internal.Util;
import defpackage.p5;
import java.nio.ByteBuffer;
import java.security.GeneralSecurityException;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class XChaCha20Poly1305 implements Aead {
    public final InsecureNonceXChaCha20Poly1305 a;
    public final byte[] b;

    private XChaCha20Poly1305(byte[] bArr, byte[] bArr2) {
        this.a = new InsecureNonceXChaCha20Poly1305(bArr);
        this.b = bArr2;
    }

    public static Aead create(XChaCha20Poly1305Key xChaCha20Poly1305Key) {
        return new XChaCha20Poly1305(xChaCha20Poly1305Key.getKeyBytes().toByteArray(InsecureSecretKeyAccess.get()), xChaCha20Poly1305Key.getOutputPrefix().toByteArray());
    }

    public final byte[] a(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        if (bArr.length < 40) {
            p5.j("ciphertext too short");
            return null;
        }
        byte[] bArrCopyOf = Arrays.copyOf(bArr, 24);
        return this.a.decrypt(ByteBuffer.wrap(bArr, 24, bArr.length - 24), bArrCopyOf, bArr2);
    }

    @Override // com.google.crypto.tink.Aead
    public byte[] decrypt(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        byte[] bArr3 = this.b;
        if (bArr3.length == 0) {
            return a(bArr, bArr2);
        }
        if (Util.isPrefix(bArr3, bArr)) {
            return a(Arrays.copyOfRange(bArr, bArr3.length, bArr.length), bArr2);
        }
        p5.j("Decryption failed (OutputPrefix mismatch).");
        return null;
    }

    @Override // com.google.crypto.tink.Aead
    public byte[] encrypt(byte[] bArr, byte[] bArr2) {
        ByteBuffer byteBufferAllocate = ByteBuffer.allocate(bArr.length + 40);
        byte[] bArrRandBytes = Random.randBytes(24);
        byteBufferAllocate.put(bArrRandBytes);
        this.a.encrypt(byteBufferAllocate, bArrRandBytes, bArr, bArr2);
        byte[] bArrArray = byteBufferAllocate.array();
        byte[] bArr3 = this.b;
        return bArr3.length == 0 ? bArrArray : Bytes.concat(bArr3, bArrArray);
    }

    public XChaCha20Poly1305(byte[] bArr) {
        this(bArr, new byte[0]);
    }
}
