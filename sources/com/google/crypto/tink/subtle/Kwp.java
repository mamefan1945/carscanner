package com.google.crypto.tink.subtle;

import com.google.crypto.tink.KeyWrap;
import defpackage.p11;
import defpackage.p5;
import defpackage.r72;
import java.security.GeneralSecurityException;
import java.util.Arrays;
import javax.crypto.BadPaddingException;
import javax.crypto.Cipher;
import javax.crypto.spec.SecretKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Deprecated
public class Kwp implements KeyWrap {
    public static final byte[] b = {-90, 89, 89, -90};
    public final SecretKeySpec a;

    public Kwp(byte[] bArr) throws GeneralSecurityException {
        if (bArr.length == 16 || bArr.length == 32) {
            this.a = new SecretKeySpec(bArr, "AES");
        } else {
            p5.j("Unsupported key length");
            throw null;
        }
    }

    public static int a(int i) {
        return (7 - ((i + 7) % 8)) + i + 8;
    }

    public byte[] unwrap(byte[] bArr) throws GeneralSecurityException {
        int i;
        boolean z;
        if (bArr.length < a(16)) {
            p5.j("Wrapped key size is too small");
            return null;
        }
        if (bArr.length > a(4096)) {
            p5.j("Wrapped key size is too large");
            return null;
        }
        if (bArr.length % 8 != 0) {
            p5.j("Wrapped key size must be a multiple of 8 bytes");
            return null;
        }
        if (bArr.length < 24 || bArr.length % 8 != 0) {
            p5.j("Incorrect data size");
            return null;
        }
        byte[] bArrCopyOf = Arrays.copyOf(bArr, bArr.length);
        int length = bArrCopyOf.length / 8;
        int i2 = length - 1;
        Cipher engineFactory = EngineFactory.CIPHER.getInstance("AES/ECB/NoPadding");
        engineFactory.init(2, this.a);
        byte[] bArr2 = new byte[16];
        boolean z2 = false;
        System.arraycopy(bArrCopyOf, 0, bArr2, 0, 8);
        int i3 = 5;
        while (true) {
            z = true;
            if (i3 < 0) {
                break;
            }
            for (int i4 = length - 2; i4 >= 0; i4--) {
                int i5 = (i4 + 1) * 8;
                System.arraycopy(bArrCopyOf, i5, bArr2, 8, 8);
                int i6 = (i3 * i2) + i4 + 1;
                for (int i7 = 0; i7 < 4; i7++) {
                    int i8 = 7 - i7;
                    bArr2[i8] = (byte) (bArr2[i8] ^ ((byte) (i6 & p11.ACTION_MASK)));
                    i6 >>>= 8;
                }
                engineFactory.doFinal(bArr2, 0, 16, bArr2);
                System.arraycopy(bArr2, 8, bArrCopyOf, i5, 8);
            }
            i3--;
        }
        System.arraycopy(bArr2, 0, bArrCopyOf, 0, 8);
        for (int i9 = 0; i9 < 4; i9++) {
            if (b[i9] != bArrCopyOf[i9]) {
                z = false;
            }
        }
        int i10 = 0;
        for (i = 4; i < 8; i++) {
            i10 = (i10 << 8) + (bArrCopyOf[i] & r72.MAX_VALUE);
        }
        if (a(i10) == bArrCopyOf.length) {
            for (int i11 = i10 + 8; i11 < bArrCopyOf.length; i11++) {
                if (bArrCopyOf[i11] != 0) {
                    z = false;
                }
            }
            z2 = z;
        }
        if (z2) {
            return Arrays.copyOfRange(bArrCopyOf, 8, i10 + 8);
        }
        throw new BadPaddingException("Invalid padding");
    }

    public byte[] wrap(byte[] bArr) throws GeneralSecurityException {
        if (bArr.length < 16) {
            p5.j("Key size of key to wrap too small");
            return null;
        }
        if (bArr.length > 4096) {
            p5.j("Key size of key to wrap too large");
            return null;
        }
        byte[] bArr2 = new byte[8];
        System.arraycopy(b, 0, bArr2, 0, 4);
        for (int i = 0; i < 4; i++) {
            bArr2[i + 4] = (byte) ((bArr.length >> ((3 - i) * 8)) & p11.ACTION_MASK);
        }
        if (bArr.length <= 8 || bArr.length > 2147483631) {
            p5.j("computeW called with invalid parameters");
            return null;
        }
        int iA = a(bArr.length);
        byte[] bArr3 = new byte[iA];
        System.arraycopy(bArr2, 0, bArr3, 0, 8);
        System.arraycopy(bArr, 0, bArr3, 8, bArr.length);
        int i2 = 1;
        int i3 = (iA / 8) - 1;
        Cipher engineFactory = EngineFactory.CIPHER.getInstance("AES/ECB/NoPadding");
        engineFactory.init(1, this.a);
        byte[] bArr4 = new byte[16];
        System.arraycopy(bArr3, 0, bArr4, 0, 8);
        int i4 = 0;
        while (i4 < 6) {
            int i5 = 0;
            while (i5 < i3) {
                int i6 = i5 + 1;
                int i7 = i6 * 8;
                System.arraycopy(bArr3, i7, bArr4, 8, 8);
                engineFactory.doFinal(bArr4, 0, 16, bArr4);
                int i8 = (i4 * i3) + i5 + i2;
                for (int i9 = 0; i9 < 4; i9++) {
                    int i10 = 7 - i9;
                    bArr4[i10] = (byte) (((byte) (i8 & p11.ACTION_MASK)) ^ bArr4[i10]);
                    i8 >>>= 8;
                }
                System.arraycopy(bArr4, 8, bArr3, i7, 8);
                i5 = i6;
                i2 = 1;
            }
            i4++;
            i2 = 1;
        }
        System.arraycopy(bArr4, 0, bArr3, 0, 8);
        return bArr3;
    }
}
