package com.google.crypto.tink.internal;

import android.support.v4.media.session.PlaybackStateCompat;
import com.google.crypto.tink.subtle.Bytes;
import com.google.crypto.tink.subtle.EngineFactory;
import defpackage.ao;
import defpackage.gi;
import defpackage.my1;
import defpackage.p11;
import defpackage.p5;
import defpackage.r72;
import defpackage.w20;
import defpackage.x20;
import defpackage.y20;
import defpackage.z20;
import java.security.GeneralSecurityException;
import java.security.MessageDigest;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Ed25519 {
    public static final int PUBLIC_KEY_LEN = 32;
    public static final int SECRET_KEY_LEN = 32;
    public static final int SIGNATURE_LEN = 64;
    public static final w20 a = new w20(new long[]{1, 0, 0, 0, 0, 0, 0, 0, 0, 0}, new long[]{1, 0, 0, 0, 0, 0, 0, 0, 0, 0}, new long[]{0, 0, 0, 0, 0, 0, 0, 0, 0, 0});
    public static final y20 b = new y20(new ao(new long[]{0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, new long[]{1, 0, 0, 0, 0, 0, 0, 0, 0, 0}, new long[]{1, 0, 0, 0, 0, 0, 0, 0, 0, 0}, 1), new long[]{1, 0, 0, 0, 0, 0, 0, 0, 0, 0});
    public static final byte[] c = {-19, -45, -11, 92, 26, 99, 18, 88, -42, -100, -9, -94, -34, -7, -34, 20, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 16};

    private Ed25519() {
    }

    public static void a(y20 y20Var, y20 y20Var2, w20 w20Var) {
        long[] jArr = new long[10];
        ao aoVar = y20Var.a;
        long[] jArr2 = (long[]) aoVar.b;
        ao aoVar2 = y20Var2.a;
        Field25519.j(jArr2, (long[]) aoVar2.c, (long[]) aoVar2.b);
        long[] jArr3 = (long[]) aoVar.c;
        Field25519.i(jArr3, (long[]) aoVar2.c, (long[]) aoVar2.b);
        Field25519.c(jArr3, jArr3, w20Var.b);
        long[] jArr4 = (long[]) aoVar.d;
        long[] jArr5 = (long[]) aoVar.b;
        Field25519.c(jArr4, jArr5, w20Var.a);
        long[] jArr6 = y20Var.b;
        Field25519.c(jArr6, y20Var2.b, w20Var.c);
        w20Var.b(jArr5, (long[]) aoVar2.d);
        Field25519.j(jArr, jArr5, jArr5);
        Field25519.i(jArr5, jArr4, jArr3);
        Field25519.j(jArr3, jArr4, jArr3);
        Field25519.j(jArr4, jArr, jArr6);
        Field25519.i(jArr6, jArr, jArr6);
    }

    public static void b(ao aoVar, y20 y20Var) {
        long[] jArr = new long[10];
        ao aoVar2 = y20Var.a;
        Field25519.h((long[]) aoVar2.b, (long[]) aoVar.b);
        long[] jArr2 = (long[]) aoVar2.d;
        long[] jArr3 = (long[]) aoVar.c;
        Field25519.h(jArr2, jArr3);
        long[] jArr4 = y20Var.b;
        Field25519.h(jArr4, (long[]) aoVar.d);
        Field25519.j(jArr4, jArr4, jArr4);
        long[] jArr5 = (long[]) aoVar2.c;
        Field25519.j(jArr5, (long[]) aoVar.b, jArr3);
        Field25519.h(jArr, jArr5);
        long[] jArr6 = (long[]) aoVar2.b;
        Field25519.j(jArr5, jArr2, jArr6);
        Field25519.i(jArr2, jArr2, jArr6);
        Field25519.i(jArr6, jArr, jArr5);
        Field25519.i(jArr4, jArr4, jArr2);
    }

    public static int c(int i, int i2) {
        int i3 = (~(i ^ i2)) & p11.ACTION_MASK;
        int i4 = i3 & (i3 << 4);
        int i5 = i4 & (i4 << 2);
        return ((i5 & (i5 << 1)) >> 7) & 1;
    }

    public static boolean d(long[] jArr) {
        long[] jArr2 = new long[jArr.length + 1];
        System.arraycopy(jArr, 0, jArr2, 0, jArr.length);
        Field25519.f(jArr2);
        for (byte b2 : Field25519.contract(jArr2)) {
            if (b2 != 0) {
                return true;
            }
        }
        return false;
    }

    public static long e(int i, byte[] bArr) {
        return (((long) (bArr[i + 2] & r72.MAX_VALUE)) << 16) | (((long) bArr[i]) & 255) | (((long) (bArr[i + 1] & r72.MAX_VALUE)) << 8);
    }

    public static long f(int i, byte[] bArr) {
        return (((long) (bArr[i + 3] & r72.MAX_VALUE)) << 24) | e(i, bArr);
    }

    public static void g(byte[] bArr) {
        long jE = e(0, bArr) & 2097151;
        long jF = (f(2, bArr) >> 5) & 2097151;
        long jE2 = (e(5, bArr) >> 2) & 2097151;
        long jF2 = (f(7, bArr) >> 7) & 2097151;
        long jF3 = (f(10, bArr) >> 4) & 2097151;
        long jE3 = (e(13, bArr) >> 1) & 2097151;
        long jF4 = (f(15, bArr) >> 6) & 2097151;
        long jE4 = (e(18, bArr) >> 3) & 2097151;
        long jE5 = e(21, bArr) & 2097151;
        long jF5 = (f(23, bArr) >> 5) & 2097151;
        long jE6 = (e(26, bArr) >> 2) & 2097151;
        long jF6 = (f(28, bArr) >> 7) & 2097151;
        long jF7 = (f(31, bArr) >> 4) & 2097151;
        long jE7 = (e(34, bArr) >> 1) & 2097151;
        long jF8 = (f(36, bArr) >> 6) & 2097151;
        long jE8 = (e(39, bArr) >> 3) & 2097151;
        long jE9 = e(42, bArr) & 2097151;
        long jF9 = (f(44, bArr) >> 5) & 2097151;
        long jE10 = (e(47, bArr) >> 2) & 2097151;
        long jF10 = (f(49, bArr) >> 7) & 2097151;
        long jF11 = (f(52, bArr) >> 4) & 2097151;
        long jE11 = (e(55, bArr) >> 1) & 2097151;
        long jF12 = (f(57, bArr) >> 6) & 2097151;
        long jF13 = f(60, bArr) >> 3;
        long j = (jF13 * 666643) + jF6;
        long j2 = (jF13 * 470296) + jF7;
        long j3 = (jF13 * 654183) + jE7;
        long j4 = jF8 - (jF13 * 997805);
        long j5 = (jF13 * 136657) + jE8;
        long j6 = jE9 - (jF13 * 683901);
        long j7 = (jF12 * 666643) + jE6;
        long j8 = (jF12 * 470296) + j;
        long j9 = (jF12 * 654183) + j2;
        long j10 = j3 - (jF12 * 997805);
        long j11 = (jF12 * 136657) + j4;
        long j12 = j5 - (jF12 * 683901);
        long j13 = (jE11 * 666643) + jF5;
        long j14 = (jE11 * 470296) + j7;
        long j15 = (jE11 * 654183) + j8;
        long j16 = j9 - (jE11 * 997805);
        long j17 = (jE11 * 136657) + j10;
        long j18 = j11 - (jE11 * 683901);
        long j19 = (jF11 * 666643) + jE5;
        long j20 = (jF11 * 470296) + j13;
        long j21 = (jF11 * 654183) + j14;
        long j22 = j15 - (jF11 * 997805);
        long j23 = (jF11 * 136657) + j16;
        long j24 = j17 - (jF11 * 683901);
        long j25 = (jF10 * 666643) + jE4;
        long j26 = (jF10 * 470296) + j19;
        long j27 = (jF10 * 654183) + j20;
        long j28 = j21 - (jF10 * 997805);
        long j29 = (jF10 * 136657) + j22;
        long j30 = j23 - (jF10 * 683901);
        long j31 = (jE10 * 666643) + jF4;
        long j32 = (jE10 * 470296) + j25;
        long j33 = (jE10 * 654183) + j26;
        long j34 = j27 - (jE10 * 997805);
        long j35 = (jE10 * 136657) + j28;
        long j36 = j29 - (jE10 * 683901);
        long j37 = (j31 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j38 = j32 + j37;
        long j39 = j31 - (j37 << 21);
        long j40 = (j33 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j41 = j34 + j40;
        long j42 = j33 - (j40 << 21);
        long j43 = (j35 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j44 = j36 + j43;
        long j45 = j35 - (j43 << 21);
        long j46 = (j30 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j47 = j24 + j46;
        long j48 = j30 - (j46 << 21);
        long j49 = (j18 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j50 = j12 + j49;
        long j51 = j18 - (j49 << 21);
        long j52 = (j6 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j53 = jF9 + j52;
        long j54 = j6 - (j52 << 21);
        long j55 = (j38 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j56 = j42 + j55;
        long j57 = j38 - (j55 << 21);
        long j58 = (j41 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j59 = j45 + j58;
        long j60 = j41 - (j58 << 21);
        long j61 = (j44 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j62 = j48 + j61;
        long j63 = j44 - (j61 << 21);
        long j64 = (j47 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j65 = j51 + j64;
        long j66 = j47 - (j64 << 21);
        long j67 = (j50 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j68 = j54 + j67;
        long j69 = j50 - (j67 << 21);
        long j70 = (j53 * 666643) + jE3;
        long j71 = (j53 * 470296) + j39;
        long j72 = (j53 * 654183) + j57;
        long j73 = j56 - (j53 * 997805);
        long j74 = (j53 * 136657) + j60;
        long j75 = j59 - (j53 * 683901);
        long j76 = (j68 * 666643) + jF3;
        long j77 = (j68 * 470296) + j70;
        long j78 = (j68 * 654183) + j71;
        long j79 = j72 - (j68 * 997805);
        long j80 = (j68 * 136657) + j73;
        long j81 = j74 - (j68 * 683901);
        long j82 = (j69 * 666643) + jF2;
        long j83 = (j69 * 470296) + j76;
        long j84 = (j69 * 654183) + j77;
        long j85 = (j69 * 136657) + j79;
        long j86 = j80 - (j69 * 683901);
        long j87 = (j65 * 666643) + jE2;
        long j88 = (j65 * 470296) + j82;
        long j89 = (j65 * 654183) + j83;
        long j90 = (j65 * 136657) + (j78 - (j69 * 997805));
        long j91 = (j66 * 666643) + jF;
        long j92 = (j66 * 470296) + j87;
        long j93 = (j66 * 654183) + j88;
        long j94 = j89 - (j66 * 997805);
        long j95 = (j66 * 136657) + (j84 - (j65 * 997805));
        long j96 = j90 - (j66 * 683901);
        long j97 = (j62 * 666643) + jE;
        long j98 = (j62 * 470296) + j91;
        long j99 = (j62 * 654183) + j92;
        long j100 = j93 - (j62 * 997805);
        long j101 = (j62 * 136657) + j94;
        long j102 = j95 - (j62 * 683901);
        long j103 = (j97 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j104 = j98 + j103;
        long j105 = j97 - (j103 << 21);
        long j106 = (j99 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j107 = j100 + j106;
        long j108 = j99 - (j106 << 21);
        long j109 = (j101 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j110 = j102 + j109;
        long j111 = j101 - (j109 << 21);
        long j112 = (j96 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j113 = (j85 - (j65 * 683901)) + j112;
        long j114 = j96 - (j112 << 21);
        long j115 = (j86 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j116 = j81 + j115;
        long j117 = j86 - (j115 << 21);
        long j118 = (j75 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j119 = j63 + j118;
        long j120 = j75 - (j118 << 21);
        long j121 = (j104 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j122 = j108 + j121;
        long j123 = j104 - (j121 << 21);
        long j124 = (j107 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j125 = j111 + j124;
        long j126 = j107 - (j124 << 21);
        long j127 = (j110 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j128 = j114 + j127;
        long j129 = j110 - (j127 << 21);
        long j130 = (j113 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j131 = j117 + j130;
        long j132 = j113 - (j130 << 21);
        long j133 = (j116 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j134 = j120 + j133;
        long j135 = j116 - (j133 << 21);
        long j136 = (j119 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j137 = j119 - (j136 << 21);
        long j138 = (j136 * 666643) + j105;
        long j139 = (j136 * 470296) + j123;
        long j140 = (j136 * 654183) + j122;
        long j141 = j126 - (j136 * 997805);
        long j142 = (j136 * 136657) + j125;
        long j143 = j129 - (j136 * 683901);
        long j144 = j138 >> 21;
        long j145 = j139 + j144;
        long j146 = j138 - (j144 << 21);
        long j147 = j145 >> 21;
        long j148 = j140 + j147;
        long j149 = j145 - (j147 << 21);
        long j150 = j148 >> 21;
        long j151 = j141 + j150;
        long j152 = j148 - (j150 << 21);
        long j153 = j151 >> 21;
        long j154 = j142 + j153;
        long j155 = j151 - (j153 << 21);
        long j156 = j154 >> 21;
        long j157 = j143 + j156;
        long j158 = j154 - (j156 << 21);
        long j159 = j157 >> 21;
        long j160 = j128 + j159;
        long j161 = j157 - (j159 << 21);
        long j162 = j160 >> 21;
        long j163 = j132 + j162;
        long j164 = j160 - (j162 << 21);
        long j165 = j163 >> 21;
        long j166 = j131 + j165;
        long j167 = j163 - (j165 << 21);
        long j168 = j166 >> 21;
        long j169 = j135 + j168;
        long j170 = j166 - (j168 << 21);
        long j171 = j169 >> 21;
        long j172 = j134 + j171;
        long j173 = j169 - (j171 << 21);
        long j174 = j172 >> 21;
        long j175 = j137 + j174;
        long j176 = j172 - (j174 << 21);
        long j177 = j175 >> 21;
        long j178 = j175 - (j177 << 21);
        long j179 = (666643 * j177) + j146;
        long j180 = (654183 * j177) + j152;
        long j181 = j155 - (997805 * j177);
        long j182 = (136657 * j177) + j158;
        long j183 = j161 - (j177 * 683901);
        long j184 = j179 >> 21;
        long j185 = (470296 * j177) + j149 + j184;
        long j186 = j179 - (j184 << 21);
        long j187 = j185 >> 21;
        long j188 = j180 + j187;
        long j189 = j185 - (j187 << 21);
        long j190 = j188 >> 21;
        long j191 = j181 + j190;
        long j192 = j188 - (j190 << 21);
        long j193 = j191 >> 21;
        long j194 = j182 + j193;
        long j195 = j191 - (j193 << 21);
        long j196 = j194 >> 21;
        long j197 = j183 + j196;
        long j198 = j194 - (j196 << 21);
        long j199 = j197 >> 21;
        long j200 = j164 + j199;
        long j201 = j197 - (j199 << 21);
        long j202 = j200 >> 21;
        long j203 = j167 + j202;
        long j204 = j200 - (j202 << 21);
        long j205 = j203 >> 21;
        long j206 = j170 + j205;
        long j207 = j203 - (j205 << 21);
        long j208 = j206 >> 21;
        long j209 = j173 + j208;
        long j210 = j206 - (j208 << 21);
        long j211 = j209 >> 21;
        long j212 = j176 + j211;
        long j213 = j209 - (j211 << 21);
        long j214 = j212 >> 21;
        long j215 = j178 + j214;
        long j216 = j212 - (j214 << 21);
        bArr[0] = (byte) j186;
        bArr[1] = (byte) (j186 >> 8);
        bArr[2] = (byte) ((j186 >> 16) | (j189 << 5));
        bArr[3] = (byte) (j189 >> 3);
        bArr[4] = (byte) (j189 >> 11);
        bArr[5] = (byte) ((j189 >> 19) | (j192 << 2));
        bArr[6] = (byte) (j192 >> 6);
        bArr[7] = (byte) ((j192 >> 14) | (j195 << 7));
        bArr[8] = (byte) (j195 >> 1);
        bArr[9] = (byte) (j195 >> 9);
        bArr[10] = (byte) ((j195 >> 17) | (j198 << 4));
        bArr[11] = (byte) (j198 >> 4);
        bArr[12] = (byte) (j198 >> 12);
        bArr[13] = (byte) ((j198 >> 20) | (j201 << 1));
        bArr[14] = (byte) (j201 >> 7);
        bArr[15] = (byte) ((j201 >> 15) | (j204 << 6));
        bArr[16] = (byte) (j204 >> 2);
        bArr[17] = (byte) (j204 >> 10);
        bArr[18] = (byte) ((j204 >> 18) | (j207 << 3));
        bArr[19] = (byte) (j207 >> 5);
        bArr[20] = (byte) (j207 >> 13);
        bArr[21] = (byte) j210;
        bArr[22] = (byte) (j210 >> 8);
        bArr[23] = (byte) ((j210 >> 16) | (j213 << 5));
        bArr[24] = (byte) (j213 >> 3);
        bArr[25] = (byte) (j213 >> 11);
        bArr[26] = (byte) ((j213 >> 19) | (j216 << 2));
        bArr[27] = (byte) (j216 >> 6);
        bArr[28] = (byte) ((j216 >> 14) | (j215 << 7));
        bArr[29] = (byte) (j215 >> 1);
        bArr[30] = (byte) (j215 >> 9);
        bArr[31] = (byte) (j215 >> 17);
    }

    public static byte[] getHashedScalar(byte[] bArr) {
        MessageDigest engineFactory = EngineFactory.MESSAGE_DIGEST.getInstance("SHA-512");
        engineFactory.update(bArr, 0, 32);
        byte[] bArrDigest = engineFactory.digest();
        bArrDigest[0] = (byte) (bArrDigest[0] & 248);
        byte b2 = (byte) (bArrDigest[31] & gi.MAX_VALUE);
        bArrDigest[31] = b2;
        bArrDigest[31] = (byte) (b2 | 64);
        return bArrDigest;
    }

    public static ao h(byte[] bArr) {
        byte[] bArr2 = new byte[64];
        for (int i = 0; i < 32; i++) {
            int i2 = i * 2;
            bArr2[i2] = (byte) (bArr[i] & 15);
            bArr2[i2 + 1] = (byte) (((bArr[i] & r72.MAX_VALUE) >> 4) & 15);
        }
        int i3 = 0;
        int i4 = 0;
        while (i3 < 63) {
            byte b2 = (byte) (bArr2[i3] + i4);
            bArr2[i3] = b2;
            int i5 = (b2 + 8) >> 4;
            bArr2[i3] = (byte) (b2 - (i5 << 4));
            i3++;
            i4 = i5;
        }
        bArr2[63] = (byte) (bArr2[63] + i4);
        y20 y20Var = new y20((byte) 0);
        y20 y20Var2 = new y20((byte) 1);
        for (int i6 = 1; i6 < 64; i6 += 2) {
            w20 w20Var = new w20();
            i(w20Var, i6 / 2, bArr2[i6]);
            y20.a(y20Var2, y20Var);
            a(y20Var, y20Var2, w20Var);
        }
        ao aoVar = new ao((byte) 1);
        ao.l(aoVar, y20Var);
        b(aoVar, y20Var);
        ao.l(aoVar, y20Var);
        b(aoVar, y20Var);
        ao.l(aoVar, y20Var);
        b(aoVar, y20Var);
        ao.l(aoVar, y20Var);
        b(aoVar, y20Var);
        for (int i7 = 0; i7 < 64; i7 += 2) {
            w20 w20Var2 = new w20();
            i(w20Var2, i7 / 2, bArr2[i7]);
            y20.a(y20Var2, y20Var);
            a(y20Var, y20Var2, w20Var2);
        }
        ao aoVar2 = new ao(y20Var);
        long[] jArr = new long[10];
        Field25519.h(jArr, (long[]) aoVar2.b);
        long[] jArr2 = new long[10];
        Field25519.h(jArr2, (long[]) aoVar2.c);
        long[] jArr3 = new long[10];
        Field25519.h(jArr3, (long[]) aoVar2.d);
        long[] jArr4 = new long[10];
        Field25519.h(jArr4, jArr3);
        long[] jArr5 = new long[10];
        Field25519.i(jArr5, jArr2, jArr);
        Field25519.c(jArr5, jArr5, jArr3);
        long[] jArr6 = new long[10];
        Field25519.c(jArr6, jArr, jArr2);
        Field25519.c(jArr6, jArr6, z20.a);
        Field25519.j(jArr6, jArr6, jArr4);
        Field25519.e(jArr6, jArr6);
        if (Bytes.equal(Field25519.contract(jArr5), Field25519.contract(jArr6))) {
            return aoVar2;
        }
        my1.k("arithmetic error in scalar multiplication");
        return null;
    }

    public static void i(w20 w20Var, int i, byte b2) {
        int i2 = (b2 & r72.MAX_VALUE) >> 7;
        int i3 = b2 - (((-i2) & b2) << 1);
        w20[][] w20VarArr = z20.d;
        w20Var.a(w20VarArr[i][0], c(i3, 1));
        w20Var.a(w20VarArr[i][1], c(i3, 2));
        w20Var.a(w20VarArr[i][2], c(i3, 3));
        w20Var.a(w20VarArr[i][3], c(i3, 4));
        w20Var.a(w20VarArr[i][4], c(i3, 5));
        w20Var.a(w20VarArr[i][5], c(i3, 6));
        w20Var.a(w20VarArr[i][6], c(i3, 7));
        w20Var.a(w20VarArr[i][7], c(i3, 8));
        long[] jArr = w20Var.b;
        long[] jArrCopyOf = Arrays.copyOf(jArr, 10);
        long[] jArr2 = w20Var.a;
        long[] jArrCopyOf2 = Arrays.copyOf(jArr2, 10);
        long[] jArr3 = w20Var.c;
        long[] jArrCopyOf3 = Arrays.copyOf(jArr3, 10);
        for (int i4 = 0; i4 < jArrCopyOf3.length; i4++) {
            jArrCopyOf3[i4] = -jArrCopyOf3[i4];
        }
        Curve25519.a(jArr2, jArrCopyOf, i2);
        Curve25519.a(jArr, jArrCopyOf2, i2);
        Curve25519.a(jArr3, jArrCopyOf3, i2);
    }

    public static void init() {
        if (z20.a != null) {
            return;
        }
        my1.k("Could not initialize Ed25519.");
    }

    public static byte[] j(byte[] bArr) {
        int i;
        byte[] bArr2 = new byte[256];
        for (int i2 = 0; i2 < 256; i2++) {
            bArr2[i2] = (byte) (1 & ((bArr[i2 >> 3] & r72.MAX_VALUE) >> (i2 & 7)));
        }
        for (int i3 = 0; i3 < 256; i3++) {
            if (bArr2[i3] != 0) {
                for (int i4 = 1; i4 <= 6 && (i = i3 + i4) < 256; i4++) {
                    byte b2 = bArr2[i];
                    if (b2 != 0) {
                        byte b3 = bArr2[i3];
                        if ((b2 << i4) + b3 > 15) {
                            if (b3 - (b2 << i4) < -15) {
                                break;
                            }
                            bArr2[i3] = (byte) (b3 - (b2 << i4));
                            while (i < 256) {
                                if (bArr2[i] == 0) {
                                    bArr2[i] = 1;
                                    break;
                                }
                                bArr2[i] = 0;
                                i++;
                            }
                        } else {
                            bArr2[i3] = (byte) (b3 + (b2 << i4));
                            bArr2[i] = 0;
                        }
                    }
                }
            }
        }
        return bArr2;
    }

    public static void k(y20 y20Var, y20 y20Var2, w20 w20Var) {
        long[] jArr = new long[10];
        ao aoVar = y20Var.a;
        long[] jArr2 = (long[]) aoVar.b;
        ao aoVar2 = y20Var2.a;
        Field25519.j(jArr2, (long[]) aoVar2.c, (long[]) aoVar2.b);
        long[] jArr3 = (long[]) aoVar.c;
        Field25519.i(jArr3, (long[]) aoVar2.c, (long[]) aoVar2.b);
        Field25519.c(jArr3, jArr3, w20Var.a);
        long[] jArr4 = (long[]) aoVar.d;
        long[] jArr5 = (long[]) aoVar.b;
        Field25519.c(jArr4, jArr5, w20Var.b);
        long[] jArr6 = y20Var.b;
        Field25519.c(jArr6, y20Var2.b, w20Var.c);
        w20Var.b(jArr5, (long[]) aoVar2.d);
        Field25519.j(jArr, jArr5, jArr5);
        Field25519.i(jArr5, jArr4, jArr3);
        Field25519.j(jArr3, jArr4, jArr3);
        Field25519.i(jArr4, jArr, jArr6);
        Field25519.j(jArr6, jArr, jArr6);
    }

    public static byte[] scalarMultWithBaseToBytes(byte[] bArr) {
        return h(bArr).t();
    }

    public static byte[] sign(byte[] bArr, byte[] bArr2, byte[] bArr3) {
        byte[] bArrCopyOfRange = Arrays.copyOfRange(bArr, 0, bArr.length);
        MessageDigest engineFactory = EngineFactory.MESSAGE_DIGEST.getInstance("SHA-512");
        engineFactory.update(bArr3, 32, 32);
        engineFactory.update(bArrCopyOfRange);
        byte[] bArrDigest = engineFactory.digest();
        g(bArrDigest);
        byte[] bArrCopyOfRange2 = Arrays.copyOfRange(h(bArrDigest).t(), 0, 32);
        engineFactory.reset();
        engineFactory.update(bArrCopyOfRange2);
        engineFactory.update(bArr2);
        engineFactory.update(bArrCopyOfRange);
        byte[] bArrDigest2 = engineFactory.digest();
        g(bArrDigest2);
        long jE = e(0, bArrDigest2) & 2097151;
        long jF = (f(2, bArrDigest2) >> 5) & 2097151;
        long jE2 = (e(5, bArrDigest2) >> 2) & 2097151;
        long jF2 = (f(7, bArrDigest2) >> 7) & 2097151;
        long jF3 = (f(10, bArrDigest2) >> 4) & 2097151;
        long jE3 = (e(13, bArrDigest2) >> 1) & 2097151;
        long jF4 = (f(15, bArrDigest2) >> 6) & 2097151;
        long jE4 = (e(18, bArrDigest2) >> 3) & 2097151;
        long jE5 = e(21, bArrDigest2) & 2097151;
        long jF5 = (f(23, bArrDigest2) >> 5) & 2097151;
        long jE6 = (e(26, bArrDigest2) >> 2) & 2097151;
        long jF6 = f(28, bArrDigest2) >> 7;
        long jE7 = e(0, bArr3) & 2097151;
        long jF7 = (f(2, bArr3) >> 5) & 2097151;
        long jE8 = (e(5, bArr3) >> 2) & 2097151;
        long jF8 = (f(7, bArr3) >> 7) & 2097151;
        long jF9 = (f(10, bArr3) >> 4) & 2097151;
        long jE9 = (e(13, bArr3) >> 1) & 2097151;
        long jF10 = (f(15, bArr3) >> 6) & 2097151;
        long jE10 = (e(18, bArr3) >> 3) & 2097151;
        long jE11 = e(21, bArr3) & 2097151;
        long jF11 = (f(23, bArr3) >> 5) & 2097151;
        long jE12 = (e(26, bArr3) >> 2) & 2097151;
        long jF12 = f(28, bArr3) >> 7;
        long jE13 = e(0, bArrDigest) & 2097151;
        long jF13 = (f(2, bArrDigest) >> 5) & 2097151;
        long jE14 = (e(5, bArrDigest) >> 2) & 2097151;
        long jF14 = (f(7, bArrDigest) >> 7) & 2097151;
        long jF15 = (f(10, bArrDigest) >> 4) & 2097151;
        long jE15 = (e(13, bArrDigest) >> 1) & 2097151;
        long jF16 = (f(15, bArrDigest) >> 6) & 2097151;
        long jE16 = (e(18, bArrDigest) >> 3) & 2097151;
        long j = (jE * jE7) + jE13;
        long j2 = (jF * jE7) + (jE * jF7) + jF13;
        long j3 = (jE2 * jE7) + (jF * jF7) + (jE * jE8) + jE14;
        long j4 = (jF2 * jE7) + (jE2 * jF7) + (jF * jE8) + (jE * jF8) + jF14;
        long j5 = (jF3 * jE7) + (jF2 * jF7) + (jE2 * jE8) + (jF * jF8) + (jE * jF9) + jF15;
        long j6 = (jE3 * jE7) + (jF3 * jF7) + (jF2 * jE8) + (jE2 * jF8) + (jF * jF9) + (jE * jE9) + jE15;
        long j7 = (jF4 * jE7) + (jE3 * jF7) + (jF3 * jE8) + (jF2 * jF8) + (jE2 * jF9) + (jF * jE9) + (jE * jF10) + jF16;
        long j8 = (jE4 * jE7) + (jF4 * jF7) + (jE3 * jE8) + (jF3 * jF8) + (jF2 * jF9) + (jE2 * jE9) + (jF * jF10) + (jE * jE10) + jE16;
        long jE17 = (jE5 * jE7) + (jE4 * jF7) + (jF4 * jE8) + (jE3 * jF8) + (jF3 * jF9) + (jF2 * jE9) + (jE2 * jF10) + (jF * jE10) + (jE * jE11) + (e(21, bArrDigest) & 2097151);
        long jF17 = (jF5 * jE7) + (jE5 * jF7) + (jE4 * jE8) + (jF4 * jF8) + (jE3 * jF9) + (jF3 * jE9) + (jF2 * jF10) + (jE2 * jE10) + (jF * jE11) + (jE * jF11) + ((f(23, bArrDigest) >> 5) & 2097151);
        long jE18 = (jE6 * jE7) + (jF5 * jF7) + (jE5 * jE8) + (jE4 * jF8) + (jF4 * jF9) + (jE3 * jE9) + (jF3 * jF10) + (jF2 * jE10) + (jE2 * jE11) + (jF * jF11) + (jE * jE12) + ((e(26, bArrDigest) >> 2) & 2097151);
        long jF18 = (jE7 * jF6) + (jE6 * jF7) + (jF5 * jE8) + (jE5 * jF8) + (jE4 * jF9) + (jF4 * jE9) + (jE3 * jF10) + (jF3 * jE10) + (jF2 * jE11) + (jE2 * jF11) + (jF * jE12) + (jE * jF12) + (f(28, bArrDigest) >> 7);
        long j9 = (jF7 * jF6) + (jE6 * jE8) + (jF5 * jF8) + (jE5 * jF9) + (jE4 * jE9) + (jF4 * jF10) + (jE3 * jE10) + (jF3 * jE11) + (jF2 * jF11) + (jE2 * jE12) + (jF * jF12);
        long j10 = (jE8 * jF6) + (jE6 * jF8) + (jF5 * jF9) + (jE5 * jE9) + (jE4 * jF10) + (jF4 * jE10) + (jE3 * jE11) + (jF3 * jF11) + (jF2 * jE12) + (jE2 * jF12);
        long j11 = (jF8 * jF6) + (jE6 * jF9) + (jF5 * jE9) + (jE5 * jF10) + (jE4 * jE10) + (jF4 * jE11) + (jE3 * jF11) + (jF3 * jE12) + (jF2 * jF12);
        long j12 = (jF9 * jF6) + (jE6 * jE9) + (jF5 * jF10) + (jE5 * jE10) + (jE4 * jE11) + (jF4 * jF11) + (jE3 * jE12) + (jF3 * jF12);
        long j13 = (jE9 * jF6) + (jE6 * jF10) + (jF5 * jE10) + (jE5 * jE11) + (jE4 * jF11) + (jF4 * jE12) + (jE3 * jF12);
        long j14 = (jF10 * jF6) + (jE6 * jE10) + (jF5 * jE11) + (jE5 * jF11) + (jE4 * jE12) + (jF4 * jF12);
        long j15 = (jE10 * jF6) + (jE6 * jE11) + (jF5 * jF11) + (jE5 * jE12) + (jE4 * jF12);
        long j16 = (jE11 * jF6) + (jE6 * jF11) + (jF5 * jE12) + (jE5 * jF12);
        long j17 = (jF11 * jF6) + (jE6 * jE12) + (jF5 * jF12);
        long j18 = jE12 * jF6;
        long j19 = jF6 * jF12;
        long j20 = (j + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j21 = j2 + j20;
        long j22 = j - (j20 << 21);
        long j23 = (j3 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j24 = j4 + j23;
        long j25 = j3 - (j23 << 21);
        long j26 = (j5 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j27 = j6 + j26;
        long j28 = j5 - (j26 << 21);
        long j29 = (j7 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j30 = j8 + j29;
        long j31 = j7 - (j29 << 21);
        long j32 = (jE17 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j33 = jF17 + j32;
        long j34 = jE17 - (j32 << 21);
        long j35 = (jE18 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j36 = jF18 + j35;
        long j37 = jE18 - (j35 << 21);
        long j38 = (j9 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j39 = j10 + j38;
        long j40 = j9 - (j38 << 21);
        long j41 = (j11 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j42 = j12 + j41;
        long j43 = j11 - (j41 << 21);
        long j44 = (j13 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j45 = j14 + j44;
        long j46 = j13 - (j44 << 21);
        long j47 = (j15 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j48 = j16 + j47;
        long j49 = j15 - (j47 << 21);
        long j50 = (j17 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j51 = j18 + (jE6 * jF12) + j50;
        long j52 = j17 - (j50 << 21);
        long j53 = (j19 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j54 = (j21 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j55 = j25 + j54;
        long j56 = j21 - (j54 << 21);
        long j57 = (j24 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j58 = j28 + j57;
        long j59 = j24 - (j57 << 21);
        long j60 = (j27 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j61 = j31 + j60;
        long j62 = j27 - (j60 << 21);
        long j63 = (j30 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j64 = j34 + j63;
        long j65 = j30 - (j63 << 21);
        long j66 = (j33 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j67 = j37 + j66;
        long j68 = j33 - (j66 << 21);
        long j69 = (j36 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j70 = j40 + j69;
        long j71 = j36 - (j69 << 21);
        long j72 = (j39 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j73 = j43 + j72;
        long j74 = j39 - (j72 << 21);
        long j75 = (j42 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j76 = j46 + j75;
        long j77 = j42 - (j75 << 21);
        long j78 = (j45 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j79 = j49 + j78;
        long j80 = j45 - (j78 << 21);
        long j81 = (j48 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j82 = j52 + j81;
        long j83 = j48 - (j81 << 21);
        long j84 = (j51 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j85 = (j19 - (j53 << 21)) + j84;
        long j86 = j51 - (j84 << 21);
        long j87 = (j53 * 654183) + j74;
        long j88 = j73 - (j53 * 997805);
        long j89 = j76 - (j53 * 683901);
        long j90 = (j85 * 470296) + (j53 * 666643) + j71;
        long j91 = (j85 * 654183) + (j53 * 470296) + j70;
        long j92 = ((j53 * 136657) + j77) - (j85 * 683901);
        long j93 = (j86 * 654183) + j90;
        long j94 = (j86 * 136657) + (j87 - (j85 * 997805));
        long j95 = ((j85 * 136657) + j88) - (j86 * 683901);
        long j96 = (j82 * 654183) + (j86 * 470296) + (j85 * 666643) + j67;
        long j97 = (j83 * 136657) + (j93 - (j82 * 997805));
        long j98 = ((j82 * 136657) + (j91 - (j86 * 997805))) - (j83 * 683901);
        long j99 = (j79 * 666643) + j61;
        long j100 = (j79 * 654183) + (j83 * 470296) + (j82 * 666643) + j64;
        long j101 = (j79 * 136657) + (j96 - (j83 * 997805));
        long j102 = (j99 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j103 = (j79 * 470296) + (j83 * 666643) + j65 + j102;
        long j104 = j99 - (j102 << 21);
        long j105 = (j100 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j106 = (((j83 * 654183) + ((j82 * 470296) + ((j86 * 666643) + j68))) - (j79 * 997805)) + j105;
        long j107 = j100 - (j105 << 21);
        long j108 = (j101 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j109 = (j97 - (j79 * 683901)) + j108;
        long j110 = j101 - (j108 << 21);
        long j111 = (j98 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j112 = (j94 - (j82 * 683901)) + j111;
        long j113 = j98 - (j111 << 21);
        long j114 = (j95 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j115 = j92 + j114;
        long j116 = j95 - (j114 << 21);
        long j117 = (j89 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j118 = j80 + j117;
        long j119 = j89 - (j117 << 21);
        long j120 = (j103 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j121 = j107 + j120;
        long j122 = j103 - (j120 << 21);
        long j123 = (j106 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j124 = j110 + j123;
        long j125 = j106 - (j123 << 21);
        long j126 = (j109 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j127 = j113 + j126;
        long j128 = j109 - (j126 << 21);
        long j129 = (j112 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j130 = j116 + j129;
        long j131 = j112 - (j129 << 21);
        long j132 = (j115 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j133 = j119 + j132;
        long j134 = j115 - (j132 << 21);
        long j135 = (j118 * 470296) + j104;
        long j136 = (j118 * 654183) + j122;
        long j137 = j121 - (j118 * 997805);
        long j138 = (j118 * 136657) + j125;
        long j139 = j124 - (j118 * 683901);
        long j140 = (j133 * 470296) + (j118 * 666643) + j62;
        long j141 = (j133 * 654183) + j135;
        long j142 = j136 - (j133 * 997805);
        long j143 = (j133 * 136657) + j137;
        long j144 = j138 - (j133 * 683901);
        long j145 = (j134 * 654183) + j140;
        long j146 = j143 - (j134 * 683901);
        long j147 = (j130 * 654183) + (j134 * 470296) + (j133 * 666643) + j58;
        long j148 = (j130 * 136657) + (j141 - (j134 * 997805));
        long j149 = ((j134 * 136657) + j142) - (j130 * 683901);
        long j150 = (j131 * 654183) + (j130 * 470296) + (j134 * 666643) + j59;
        long j151 = (j131 * 136657) + (j145 - (j130 * 997805));
        long j152 = j148 - (j131 * 683901);
        long j153 = (j127 * 666643) + j22;
        long j154 = (j127 * 654183) + (j131 * 470296) + (j130 * 666643) + j55;
        long j155 = (j127 * 136657) + (j147 - (j131 * 997805));
        long j156 = (j153 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j157 = (j127 * 470296) + (j131 * 666643) + j56 + j156;
        long j158 = j153 - (j156 << 21);
        long j159 = (j154 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j160 = (j150 - (j127 * 997805)) + j159;
        long j161 = j154 - (j159 << 21);
        long j162 = (j155 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j163 = (j151 - (j127 * 683901)) + j162;
        long j164 = j155 - (j162 << 21);
        long j165 = (j152 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j166 = j149 + j165;
        long j167 = j152 - (j165 << 21);
        long j168 = (j146 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j169 = j144 + j168;
        long j170 = j146 - (j168 << 21);
        long j171 = (j139 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j172 = j128 + j171;
        long j173 = j139 - (j171 << 21);
        long j174 = (j157 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j175 = j161 + j174;
        long j176 = j157 - (j174 << 21);
        long j177 = (j160 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j178 = j164 + j177;
        long j179 = j160 - (j177 << 21);
        long j180 = (j163 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j181 = j167 + j180;
        long j182 = j163 - (j180 << 21);
        long j183 = (j166 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j184 = j170 + j183;
        long j185 = j166 - (j183 << 21);
        long j186 = (j169 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j187 = j173 + j186;
        long j188 = j169 - (j186 << 21);
        long j189 = (j172 + PlaybackStateCompat.ACTION_SET_CAPTIONING_ENABLED) >> 21;
        long j190 = j172 - (j189 << 21);
        long j191 = (j189 * 666643) + j158;
        long j192 = (j189 * 470296) + j176;
        long j193 = (j189 * 654183) + j175;
        long j194 = j179 - (j189 * 997805);
        long j195 = (j189 * 136657) + j178;
        long j196 = j182 - (j189 * 683901);
        long j197 = j191 >> 21;
        long j198 = j192 + j197;
        long j199 = j191 - (j197 << 21);
        long j200 = j198 >> 21;
        long j201 = j193 + j200;
        long j202 = j198 - (j200 << 21);
        long j203 = j201 >> 21;
        long j204 = j194 + j203;
        long j205 = j201 - (j203 << 21);
        long j206 = j204 >> 21;
        long j207 = j195 + j206;
        long j208 = j204 - (j206 << 21);
        long j209 = j207 >> 21;
        long j210 = j196 + j209;
        long j211 = j207 - (j209 << 21);
        long j212 = j210 >> 21;
        long j213 = j181 + j212;
        long j214 = j210 - (j212 << 21);
        long j215 = j213 >> 21;
        long j216 = j185 + j215;
        long j217 = j213 - (j215 << 21);
        long j218 = j216 >> 21;
        long j219 = j184 + j218;
        long j220 = j216 - (j218 << 21);
        long j221 = j219 >> 21;
        long j222 = j188 + j221;
        long j223 = j219 - (j221 << 21);
        long j224 = j222 >> 21;
        long j225 = j187 + j224;
        long j226 = j222 - (j224 << 21);
        long j227 = j225 >> 21;
        long j228 = j190 + j227;
        long j229 = j225 - (j227 << 21);
        long j230 = j228 >> 21;
        long j231 = j228 - (j230 << 21);
        long j232 = (666643 * j230) + j199;
        long j233 = (470296 * j230) + j202;
        long j234 = (654183 * j230) + j205;
        long j235 = j208 - (997805 * j230);
        long j236 = (136657 * j230) + j211;
        long j237 = j214 - (j230 * 683901);
        long j238 = j232 >> 21;
        long j239 = j233 + j238;
        long j240 = j232 - (j238 << 21);
        long j241 = j239 >> 21;
        long j242 = j234 + j241;
        long j243 = j239 - (j241 << 21);
        long j244 = j242 >> 21;
        long j245 = j235 + j244;
        long j246 = j242 - (j244 << 21);
        long j247 = j245 >> 21;
        long j248 = j236 + j247;
        long j249 = j245 - (j247 << 21);
        long j250 = j248 >> 21;
        long j251 = j237 + j250;
        long j252 = j248 - (j250 << 21);
        long j253 = j251 >> 21;
        long j254 = j217 + j253;
        long j255 = j251 - (j253 << 21);
        long j256 = j254 >> 21;
        long j257 = j220 + j256;
        long j258 = j254 - (j256 << 21);
        long j259 = j257 >> 21;
        long j260 = j223 + j259;
        long j261 = j257 - (j259 << 21);
        long j262 = j260 >> 21;
        long j263 = j226 + j262;
        long j264 = j260 - (j262 << 21);
        long j265 = j263 >> 21;
        long j266 = j229 + j265;
        long j267 = j263 - (j265 << 21);
        long j268 = j266 >> 21;
        long j269 = j231 + j268;
        long j270 = j266 - (j268 << 21);
        return Bytes.concat(bArrCopyOfRange2, new byte[]{(byte) j240, (byte) (j240 >> 8), (byte) ((j240 >> 16) | (j243 << 5)), (byte) (j243 >> 3), (byte) (j243 >> 11), (byte) ((j243 >> 19) | (j246 << 2)), (byte) (j246 >> 6), (byte) ((j246 >> 14) | (j249 << 7)), (byte) (j249 >> 1), (byte) (j249 >> 9), (byte) ((j249 >> 17) | (j252 << 4)), (byte) (j252 >> 4), (byte) (j252 >> 12), (byte) ((j252 >> 20) | (j255 << 1)), (byte) (j255 >> 7), (byte) ((j255 >> 15) | (j258 << 6)), (byte) (j258 >> 2), (byte) (j258 >> 10), (byte) ((j258 >> 18) | (j261 << 3)), (byte) (j261 >> 5), (byte) (j261 >> 13), (byte) j264, (byte) (j264 >> 8), (byte) ((j264 >> 16) | (j267 << 5)), (byte) (j267 >> 3), (byte) (j267 >> 11), (byte) ((j267 >> 19) | (j270 << 2)), (byte) (j270 >> 6), (byte) ((j270 >> 14) | (j269 << 7)), (byte) (j269 >> 1), (byte) (j269 >> 9), (byte) (j269 >> 17)});
    }

    /* JADX WARN: Multi-variable type inference failed */
    public static boolean verify(byte[] bArr, byte[] bArr2, byte[] bArr3) throws GeneralSecurityException {
        byte[] bArr4 = bArr2;
        int i = 0;
        if (bArr4.length == 64) {
            byte[] bArrCopyOfRange = Arrays.copyOfRange(bArr4, 32, 64);
            int i2 = 31;
            while (i2 >= 0) {
                int i3 = bArrCopyOfRange[i2] & p11.ACTION_MASK;
                int i4 = c[i2] & p11.ACTION_MASK;
                if (i3 != i4) {
                    if (i3 >= i4) {
                        break;
                    }
                    MessageDigest engineFactory = EngineFactory.MESSAGE_DIGEST.getInstance("SHA-512");
                    engineFactory.update(bArr4, i, 32);
                    engineFactory.update(bArr3);
                    engineFactory.update(bArr);
                    byte[] bArrDigest = engineFactory.digest();
                    g(bArrDigest);
                    long[] jArr = new long[10];
                    long[] jArrA = Field25519.a(bArr3);
                    long[] jArr2 = new long[10];
                    jArr2[i] = 1;
                    long[] jArr3 = new long[10];
                    long[] jArr4 = new long[10];
                    long[] jArr5 = new long[10];
                    long[] jArr6 = new long[10];
                    long[] jArr7 = new long[10];
                    Field25519.h(jArr4, jArrA);
                    Field25519.c(jArr5, jArr4, z20.a);
                    Field25519.i(jArr4, jArr4, jArr2);
                    Field25519.j(jArr5, jArr5, jArr2);
                    long[] jArr8 = new long[10];
                    Field25519.h(jArr8, jArr5);
                    Field25519.c(jArr8, jArr8, jArr5);
                    Field25519.h(jArr, jArr8);
                    Field25519.c(jArr, jArr, jArr5);
                    Field25519.c(jArr, jArr, jArr4);
                    boolean z = i;
                    long[] jArr9 = new long[10];
                    long[] jArr10 = new long[10];
                    long[] jArr11 = new long[10];
                    Field25519.h(jArr9, jArr);
                    Field25519.h(jArr10, jArr9);
                    Field25519.h(jArr10, jArr10);
                    Field25519.c(jArr10, jArr, jArr10);
                    Field25519.c(jArr9, jArr9, jArr10);
                    Field25519.h(jArr9, jArr9);
                    Field25519.c(jArr9, jArr10, jArr9);
                    Field25519.h(jArr10, jArr9);
                    byte b2 = 1;
                    for (int i5 = 1; i5 < 5; i5++) {
                        Field25519.h(jArr10, jArr10);
                    }
                    Field25519.c(jArr9, jArr10, jArr9);
                    Field25519.h(jArr10, jArr9);
                    for (int i6 = 1; i6 < 10; i6++) {
                        Field25519.h(jArr10, jArr10);
                    }
                    Field25519.c(jArr10, jArr10, jArr9);
                    Field25519.h(jArr11, jArr10);
                    for (int i7 = 1; i7 < 20; i7++) {
                        Field25519.h(jArr11, jArr11);
                    }
                    Field25519.c(jArr10, jArr11, jArr10);
                    Field25519.h(jArr10, jArr10);
                    for (int i8 = 1; i8 < 10; i8++) {
                        Field25519.h(jArr10, jArr10);
                    }
                    Field25519.c(jArr9, jArr10, jArr9);
                    Field25519.h(jArr10, jArr9);
                    for (int i9 = 1; i9 < 50; i9++) {
                        Field25519.h(jArr10, jArr10);
                    }
                    Field25519.c(jArr10, jArr10, jArr9);
                    Field25519.h(jArr11, jArr10);
                    for (int i10 = 1; i10 < 100; i10++) {
                        Field25519.h(jArr11, jArr11);
                    }
                    Field25519.c(jArr10, jArr11, jArr10);
                    Field25519.h(jArr10, jArr10);
                    for (int i11 = 1; i11 < 50; i11++) {
                        Field25519.h(jArr10, jArr10);
                    }
                    Field25519.c(jArr9, jArr10, jArr9);
                    Field25519.h(jArr9, jArr9);
                    Field25519.h(jArr9, jArr9);
                    Field25519.c(jArr, jArr9, jArr);
                    Field25519.c(jArr, jArr, jArr8);
                    Field25519.c(jArr, jArr, jArr4);
                    Field25519.h(jArr6, jArr);
                    Field25519.c(jArr6, jArr6, jArr5);
                    Field25519.i(jArr7, jArr6, jArr4);
                    if (d(jArr7)) {
                        Field25519.j(jArr7, jArr6, jArr4);
                        if (d(jArr7)) {
                            p5.j("Cannot convert given bytes to extended projective coordinates. No square root exists for modulo 2^255-19");
                            return z;
                        }
                        Field25519.c(jArr, jArr, z20.c);
                    }
                    if (!d(jArr) && ((bArr3[31] & r72.MAX_VALUE) >> 7) != 0) {
                        p5.j("Cannot convert given bytes to extended projective coordinates. Computed x is zero and encoded x's least significant bit is not zero");
                        return z;
                    }
                    if ((Field25519.contract(jArr)[z ? 1 : 0] & 1) == ((bArr3[31] & r72.MAX_VALUE) >> 7)) {
                        for (int i12 = z ? 1 : 0; i12 < 10; i12++) {
                            jArr[i12] = -jArr[i12];
                        }
                    }
                    Field25519.c(jArr3, jArr, jArrA);
                    ao aoVar = new ao(jArr, jArrA, jArr2, b2);
                    x20[] x20VarArr = new x20[8];
                    x20VarArr[z ? 1 : 0] = new x20(new y20(aoVar, jArr3));
                    y20 y20Var = new y20(new ao((byte) 1), new long[10]);
                    b(aoVar, y20Var);
                    y20 y20Var2 = new y20(y20Var);
                    for (int i13 = 1; i13 < 8; i13++) {
                        a(y20Var, y20Var2, x20VarArr[i13 - 1]);
                        x20VarArr[i13] = new x20(new y20(y20Var));
                    }
                    byte[] bArrJ = j(bArrDigest);
                    byte[] bArrJ2 = j(bArrCopyOfRange);
                    y20 y20Var3 = new y20(z ? (byte) 1 : (byte) 0);
                    y20 y20Var4 = new y20((byte) 1);
                    int i14 = 255;
                    while (i14 >= 0 && bArrJ[i14] == 0 && bArrJ2[i14] == 0) {
                        i14--;
                    }
                    while (i14 >= 0) {
                        b(new ao(y20Var3), y20Var3);
                        byte b3 = bArrJ[i14];
                        if (b3 > 0) {
                            y20.a(y20Var4, y20Var3);
                            a(y20Var3, y20Var4, x20VarArr[bArrJ[i14] / 2]);
                        } else if (b3 < 0) {
                            y20.a(y20Var4, y20Var3);
                            k(y20Var3, y20Var4, x20VarArr[(-bArrJ[i14]) / 2]);
                        }
                        byte b4 = bArrJ2[i14];
                        if (b4 > 0) {
                            y20.a(y20Var4, y20Var3);
                            a(y20Var3, y20Var4, z20.e[bArrJ2[i14] / 2]);
                        } else if (b4 < 0) {
                            y20.a(y20Var4, y20Var3);
                            k(y20Var3, y20Var4, z20.e[(-bArrJ2[i14]) / 2]);
                        }
                        i14--;
                    }
                    byte[] bArrT = new ao(y20Var3).t();
                    for (int i15 = 0; i15 < 32; i15++) {
                        if (bArrT[i15] != bArr2[i15]) {
                            return false;
                        }
                    }
                    return true;
                }
                i2--;
                bArr4 = bArr2;
                i = 0;
            }
        }
        return i;
    }
}
