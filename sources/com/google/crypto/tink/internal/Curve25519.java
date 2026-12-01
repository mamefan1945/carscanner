package com.google.crypto.tink.internal;

import com.google.crypto.tink.subtle.Bytes;
import com.google.crypto.tink.subtle.Hex;
import defpackage.gi;
import defpackage.jj1;
import defpackage.r72;
import java.security.InvalidKeyException;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Curve25519 {
    public static final byte[][] a = {new byte[]{0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, new byte[]{1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, new byte[]{-32, -21, 122, 124, 59, 65, -72, -82, 22, 86, -29, -6, -15, -97, -60, 106, -38, 9, -115, -21, -100, 50, -79, -3, -122, 98, 5, 22, 95, 73, -72, 0}, new byte[]{95, -100, -107, -68, -93, 80, -116, 36, -79, -48, -79, 85, -100, -125, -17, 91, 4, 68, 92, -60, 88, 28, -114, -122, -40, 34, 78, -35, -48, -97, 17, 87}, new byte[]{-20, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, gi.MAX_VALUE}, new byte[]{-19, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, gi.MAX_VALUE}, new byte[]{-18, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, gi.MAX_VALUE}};

    private Curve25519() {
    }

    public static void a(long[] jArr, long[] jArr2, int i) {
        int i2 = -i;
        for (int i3 = 0; i3 < 10; i3++) {
            int i4 = (int) jArr[i3];
            jArr[i3] = i4 ^ ((((int) jArr2[i3]) ^ i4) & i2);
        }
    }

    public static void b(long[] jArr, long[] jArr2, int i) {
        int i2 = -i;
        for (int i3 = 0; i3 < 10; i3++) {
            int i4 = (int) jArr[i3];
            int i5 = (((int) jArr2[i3]) ^ i4) & i2;
            jArr[i3] = i4 ^ i5;
            jArr2[i3] = ((int) jArr2[i3]) ^ i5;
        }
    }

    public static void curveMult(long[] jArr, byte[] bArr, byte[] bArr2) throws InvalidKeyException {
        int i = 32;
        if (bArr2.length != 32) {
            throw new InvalidKeyException("Public key length is not 32-byte");
        }
        byte[] bArrCopyOf = Arrays.copyOf(bArr2, bArr2.length);
        bArrCopyOf[31] = (byte) (bArrCopyOf[31] & gi.MAX_VALUE);
        int i2 = 0;
        for (int i3 = 0; i3 < 7; i3++) {
            byte[][] bArr3 = a;
            if (Bytes.equal(bArr3[i3], bArrCopyOf)) {
                throw new InvalidKeyException("Banned public key: " + Hex.encode(bArr3[i3]));
            }
        }
        long[] jArrA = Field25519.a(bArrCopyOf);
        long[] jArr2 = new long[19];
        long[] jArr3 = new long[19];
        jArr3[0] = 1;
        long[] jArr4 = new long[19];
        jArr4[0] = 1;
        long[] jArr5 = new long[19];
        long[] jArr6 = new long[19];
        long[] jArr7 = new long[19];
        jArr7[0] = 1;
        long[] jArr8 = new long[19];
        long[] jArr9 = new long[19];
        jArr9[0] = 1;
        int i4 = 10;
        System.arraycopy(jArrA, 0, jArr2, 0, 10);
        int i5 = 0;
        while (i5 < i) {
            int i6 = bArr[31 - i5] & r72.MAX_VALUE;
            while (i2 < 8) {
                int i7 = (i6 >> (7 - i2)) & 1;
                b(jArr4, jArr2, i7);
                b(jArr5, jArr3, i7);
                long[] jArrCopyOf = Arrays.copyOf(jArr4, i4);
                int i8 = i6;
                long[] jArr10 = new long[19];
                int i9 = i2;
                long[] jArr11 = new long[19];
                int i10 = i5;
                long[] jArr12 = new long[19];
                long[] jArr13 = new long[19];
                long[] jArr14 = new long[19];
                long[] jArr15 = jArr9;
                long[] jArr16 = new long[19];
                long[] jArr17 = new long[19];
                Field25519.j(jArr4, jArr4, jArr5);
                Field25519.i(jArr5, jArrCopyOf, jArr5);
                long[] jArrCopyOf2 = Arrays.copyOf(jArr2, 10);
                Field25519.j(jArr2, jArr2, jArr3);
                Field25519.i(jArr3, jArrCopyOf2, jArr3);
                Field25519.d(jArr13, jArr2, jArr5);
                Field25519.d(jArr14, jArr4, jArr3);
                Field25519.g(jArr13);
                Field25519.f(jArr13);
                Field25519.g(jArr14);
                Field25519.f(jArr14);
                long[] jArr18 = jArr2;
                System.arraycopy(jArr13, 0, jArrCopyOf2, 0, 10);
                Field25519.j(jArr13, jArr13, jArr14);
                Field25519.i(jArr14, jArrCopyOf2, jArr14);
                Field25519.h(jArr17, jArr13);
                Field25519.h(jArr16, jArr14);
                Field25519.d(jArr14, jArr16, jArrA);
                Field25519.g(jArr14);
                Field25519.f(jArr14);
                System.arraycopy(jArr17, 0, jArr6, 0, 10);
                System.arraycopy(jArr14, 0, jArr7, 0, 10);
                Field25519.h(jArr11, jArr4);
                Field25519.h(jArr12, jArr5);
                Field25519.d(jArr8, jArr11, jArr12);
                Field25519.g(jArr8);
                Field25519.f(jArr8);
                Field25519.i(jArr12, jArr11, jArr12);
                Arrays.fill(jArr10, 10, 18, 0L);
                int i11 = 0;
                for (int i12 = 10; i11 < i12; i12 = 10) {
                    jArr10[i11] = jArr12[i11] * 121665;
                    i11++;
                }
                Field25519.f(jArr10);
                Field25519.j(jArr10, jArr10, jArr11);
                Field25519.d(jArr15, jArr12, jArr10);
                Field25519.g(jArr15);
                Field25519.f(jArr15);
                b(jArr8, jArr6, i7);
                b(jArr15, jArr7, i7);
                i2 = i9 + 1;
                long[] jArr19 = jArr7;
                jArr7 = jArr3;
                jArr3 = jArr19;
                long[] jArr20 = jArr8;
                jArr8 = jArr4;
                jArr4 = jArr20;
                jArr9 = jArr5;
                jArr5 = jArr15;
                jArr2 = jArr6;
                i6 = i8;
                i5 = i10;
                jArr6 = jArr18;
                i4 = 10;
            }
            i5++;
            i = 32;
            i2 = 0;
            i4 = 10;
        }
        int i13 = i4;
        long[] jArr21 = new long[i13];
        Field25519.b(jArr21, jArr5);
        Field25519.c(jArr, jArr4, jArr21);
        long[] jArr22 = new long[i13];
        long[] jArr23 = new long[i13];
        long[] jArr24 = new long[11];
        long[] jArr25 = new long[11];
        long[] jArr26 = new long[11];
        Field25519.c(jArr22, jArrA, jArr);
        Field25519.j(jArr23, jArrA, jArr);
        long[] jArr27 = new long[i13];
        jArr27[0] = 486662;
        Field25519.j(jArr25, jArr23, jArr27);
        Field25519.c(jArr25, jArr25, jArr3);
        Field25519.j(jArr25, jArr25, jArr2);
        Field25519.c(jArr25, jArr25, jArr22);
        Field25519.c(jArr25, jArr25, jArr2);
        for (int i14 = 0; i14 < i13; i14++) {
            jArr24[i14] = jArr25[i14] * 4;
        }
        Field25519.f(jArr24);
        Field25519.c(jArr25, jArr22, jArr3);
        Field25519.i(jArr25, jArr25, jArr3);
        Field25519.c(jArr26, jArr23, jArr2);
        Field25519.j(jArr25, jArr25, jArr26);
        Field25519.h(jArr25, jArr25);
        if (Bytes.equal(Field25519.contract(jArr24), Field25519.contract(jArr25))) {
            return;
        }
        jj1.c(Hex.encode(bArr2), "Arithmetic error in curve multiplication with the public key: ");
    }
}
