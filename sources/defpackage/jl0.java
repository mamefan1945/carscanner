package defpackage;

import com.google.crypto.tink.subtle.Bytes;
import java.io.Serializable;
import java.nio.ByteBuffer;
import java.nio.ByteOrder;
import java.security.GeneralSecurityException;
import java.security.InvalidKeyException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class jl0 {
    public final int a;
    public final Serializable b;

    /* JADX WARN: Type inference failed for: r3v2, types: [int[], java.io.Serializable] */
    public jl0(byte[] bArr, int i) throws InvalidKeyException {
        if (bArr.length != 32) {
            throw new InvalidKeyException("The key length in bytes must be 32.");
        }
        this.b = vk.e(bArr);
        this.a = i;
    }

    public ByteBuffer a(int i, byte[] bArr) {
        int[] iArrCreateInitialState = createInitialState(vk.e(bArr), i);
        int[] iArr = (int[]) iArrCreateInitialState.clone();
        vk.d(iArr);
        for (int i2 = 0; i2 < iArrCreateInitialState.length; i2++) {
            iArrCreateInitialState[i2] = iArrCreateInitialState[i2] + iArr[i2];
        }
        ByteBuffer byteBufferOrder = ByteBuffer.allocate(64).order(ByteOrder.LITTLE_ENDIAN);
        byteBufferOrder.asIntBuffer().put(iArrCreateInitialState, 0, 16);
        return byteBufferOrder;
    }

    public void b(byte[] bArr, ByteBuffer byteBuffer, ByteBuffer byteBuffer2) throws GeneralSecurityException {
        if (bArr.length != nonceSizeInBytes()) {
            throw new GeneralSecurityException("The nonce length (in bytes) must be " + nonceSizeInBytes());
        }
        int iRemaining = byteBuffer2.remaining();
        int i = iRemaining / 64;
        int i2 = i + 1;
        for (int i3 = 0; i3 < i2; i3++) {
            ByteBuffer byteBufferA = a(this.a + i3, bArr);
            if (i3 == i) {
                Bytes.xor(byteBuffer, byteBuffer2, byteBufferA, iRemaining % 64);
            } else {
                Bytes.xor(byteBuffer, byteBuffer2, byteBufferA, 64);
            }
        }
    }

    public int[] createInitialState(int[] iArr, int i) {
        if (iArr.length != 6) {
            jj1.k("XChaCha20 uses 192-bit nonces, but got a %d-bit nonce", new Object[]{Integer.valueOf(iArr.length * 32)});
            return null;
        }
        int[] iArr2 = new int[16];
        int[] iArrB = vk.b((int[]) this.b, iArr);
        int[] iArr3 = vk.a;
        System.arraycopy(iArr3, 0, iArr2, 0, iArr3.length);
        System.arraycopy(iArrB, 0, iArr2, iArr3.length, 8);
        iArr2[12] = i;
        iArr2[13] = 0;
        iArr2[14] = iArr[4];
        iArr2[15] = iArr[5];
        return iArr2;
    }

    public abstract byte[] decrypt(byte[] bArr, ByteBuffer byteBuffer);

    public abstract void encrypt(ByteBuffer byteBuffer, byte[] bArr, byte[] bArr2);

    public int nonceSizeInBytes() {
        return 24;
    }

    public jl0(int i, String str) {
        this.a = i;
        this.b = str;
    }
}
