package net.dot.android.crypto;

import defpackage.jj1;
import defpackage.p11;
import java.nio.ByteBuffer;
import java.security.InvalidKeyException;
import java.security.NoSuchAlgorithmException;
import javax.crypto.Mac;
import javax.crypto.ShortBufferException;
import javax.crypto.spec.SecretKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class PalPbkdf2 {
    private static final int ERROR_UNSUPPORTED_ALGORITHM = -1;
    private static final int SUCCESS = 1;

    public static int pbkdf2OneShot(String str, byte[] bArr, ByteBuffer byteBuffer, int i, ByteBuffer byteBuffer2) throws InvalidKeyException, ShortBufferException {
        if (str == null || bArr == null || byteBuffer2 == null) {
            jj1.h("algorithmName, password, and destination must not be null.");
            return 0;
        }
        String strConcat = "Hmac".concat(str);
        try {
            Mac mac = Mac.getInstance(strConcat);
            if (bArr.length == 0) {
                bArr = new byte[]{0};
            }
            if (byteBuffer != null) {
                byteBuffer.mark();
            }
            mac.init(new SecretKeySpec(bArr, strConcat));
            byte[] bArr2 = new byte[4];
            int macLength = mac.getMacLength();
            byte[] bArr3 = new byte[macLength];
            byte[] bArr4 = new byte[macLength];
            int i2 = 0;
            int i3 = 1;
            while (i2 < byteBuffer2.capacity()) {
                writeBigEndianInt(i3, bArr2);
                if (byteBuffer != null) {
                    mac.update(byteBuffer);
                    byteBuffer.reset();
                }
                mac.update(bArr2);
                mac.doFinal(bArr4, 0);
                System.arraycopy(bArr4, 0, bArr3, 0, macLength);
                for (int i4 = 2; i4 <= i; i4++) {
                    mac.update(bArr4);
                    mac.doFinal(bArr4, 0);
                    for (int i5 = 0; i5 < macLength; i5++) {
                        bArr3[i5] = (byte) (bArr3[i5] ^ bArr4[i5]);
                    }
                }
                byteBuffer2.put(bArr3, 0, Math.min(macLength, byteBuffer2.capacity() - i2));
                i2 += macLength;
                i3++;
            }
            return 1;
        } catch (NoSuchAlgorithmException unused) {
            return -1;
        }
    }

    private static void writeBigEndianInt(int i, byte[] bArr) {
        bArr[0] = (byte) ((i >> 24) & p11.ACTION_MASK);
        bArr[1] = (byte) ((i >> 16) & p11.ACTION_MASK);
        bArr[2] = (byte) ((i >> 8) & p11.ACTION_MASK);
        bArr[3] = (byte) (i & p11.ACTION_MASK);
    }
}
