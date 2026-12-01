package defpackage;

import androidx.window.core.layout.WindowSizeClass;
import com.google.crypto.tink.shaded.protobuf.Internal;
import com.google.crypto.tink.shaded.protobuf.InvalidProtocolBufferException;
import java.nio.ByteBuffer;
import java.nio.charset.Charset;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class v92 extends pl0 {
    public final /* synthetic */ byte g;

    public /* synthetic */ v92(byte b) {
        this.g = b;
    }

    public static int U(long j, int i, int i2) {
        if (i2 == 0) {
            pl0 pl0Var = x92.a;
            if (i > -12) {
                return -1;
            }
            return i;
        }
        if (i2 == 1) {
            return x92.d(i, p92.c.e(j));
        }
        if (i2 != 2) {
            throw new AssertionError();
        }
        o92 o92Var = p92.c;
        return x92.e(i, o92Var.e(j), o92Var.e(j + 1));
    }

    public static int V(long j, byte[] bArr, int i, int i2) {
        if (i2 == 0) {
            pl0 pl0Var = x92.a;
            if (i > -12) {
                return -1;
            }
            return i;
        }
        if (i2 == 1) {
            return x92.d(i, p92.g(bArr, j));
        }
        if (i2 == 2) {
            return x92.e(i, p92.g(bArr, j), p92.g(bArr, j + 1));
        }
        throw new AssertionError();
    }

    /* JADX WARN: Code duplicated, block: B:101:0x0155 A[ADDED_TO_REGION] */
    /* JADX WARN: Code duplicated, block: B:108:0x0166  */
    /* JADX WARN: Code duplicated, block: B:111:0x016e  */
    /* JADX WARN: Code duplicated, block: B:113:0x017a  */
    /* JADX WARN: Code duplicated, block: B:173:0x0252  */
    /* JADX WARN: Code duplicated, block: B:178:0x025c A[ADDED_TO_REGION, LOOP:6: B:178:0x025c->B:268:0x025c, LOOP_START, PHI: r2
  0x025c: PHI (r2v3 int) = (r2v2 int), (r2v7 int) binds: [B:176:0x0259, B:268:0x025c] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:180:0x0262  */
    /* JADX WARN: Code duplicated, block: B:185:0x026e A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:186:0x0270  */
    /* JADX WARN: Code duplicated, block: B:189:0x0277  */
    /* JADX WARN: Code duplicated, block: B:195:0x0289  */
    /* JADX WARN: Code duplicated, block: B:197:0x028f A[ADDED_TO_REGION] */
    /* JADX WARN: Code duplicated, block: B:208:0x02ab  */
    /* JADX WARN: Code duplicated, block: B:210:0x02b1  */
    /* JADX WARN: Code duplicated, block: B:219:0x0122 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:220:0x012c A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:221:0x0042 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:222:0x0042 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:223:0x0146 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:224:0x0042 A[ADDED_TO_REGION, REMOVE, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:228:0x0169 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:229:0x0042 A[ADDED_TO_REGION, REMOVE, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:237:0x011f A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:238:0x00dd A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:239:0x010c A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:242:0x010b A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:243:0x010c A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:247:? A[PHI: r2
  PHI (r2v1 int) = (r2v0 int), (r2v13 int), (r2v19 int), (r2v22 int) binds: [B:125:0x01c6, B:170:0x024d, B:151:0x0209, B:134:0x01d8] A[DONT_GENERATE, DONT_INLINE], SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:249:0x02c9 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:250:0x027c A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:251:0x026c A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:252:0x01db A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:253:0x01db A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:254:0x0284 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:255:0x01db A[ADDED_TO_REGION, REMOVE, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:259:0x026a A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:260:0x02a0 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:261:0x02a6 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:262:0x01db A[ADDED_TO_REGION, REMOVE, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:266:0x0280 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:267:0x0268 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:56:0x00c2  */
    /* JADX WARN: Code duplicated, block: B:57:0x00c5  */
    /* JADX WARN: Code duplicated, block: B:59:0x00cf  */
    /* JADX WARN: Code duplicated, block: B:62:0x00d8 A[LOOP:2: B:58:0x00cd->B:62:0x00d8, LOOP_END] */
    /* JADX WARN: Code duplicated, block: B:70:0x00fe  */
    /* JADX WARN: Code duplicated, block: B:73:0x0107 A[LOOP:4: B:69:0x00fc->B:73:0x0107, LOOP_END] */
    /* JADX WARN: Code duplicated, block: B:78:0x0113  */
    /* JADX WARN: Code duplicated, block: B:80:0x011b A[LOOP:1: B:77:0x0111->B:80:0x011b, LOOP_END] */
    /* JADX WARN: Code duplicated, block: B:84:0x0126  */
    /* JADX WARN: Code duplicated, block: B:86:0x012a A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:88:0x012f  */
    /* JADX WARN: Code duplicated, block: B:90:0x0133  */
    /* JADX WARN: Code duplicated, block: B:93:0x013d  */
    /* JADX WARN: Code duplicated, block: B:94:0x013f  */
    /* JADX WARN: Code duplicated, block: B:96:0x0143  */
    /* JADX WARN: Code duplicated, block: B:99:0x014b  */
    /* JADX WARN: Code restructure failed: missing block: B:15:0x003b, code lost:
    
        if (defpackage.p92.g(r25, r2) > (-65)) goto L18;
     */
    /* JADX WARN: Code restructure failed: missing block: B:17:0x003e, code lost:
    
        r2 = r18;
     */
    /* JADX WARN: Code restructure failed: missing block: B:32:0x006f, code lost:
    
        if (defpackage.p92.g(r25, r2) > (-65)) goto L18;
     */
    @Override // defpackage.pl0
    /*
        Code decompiled incorrectly, please refer to instructions dump.
        To view partially-correct code enable 'Show inconsistent code' option in preferences
    */
    public final int D(int r24, byte[] r25, int r26, int r27) {
        /*
            Method dump skipped, instruction units count: 726
            To view this dump change 'Code comments level' option to 'DEBUG'
        */
        throw new UnsupportedOperationException("Method not decompiled: defpackage.v92.D(int, byte[], int, int):int");
    }

    /* JADX WARN: Code duplicated, block: B:102:0x0182  */
    /* JADX WARN: Code duplicated, block: B:105:0x018b  */
    /* JADX WARN: Code duplicated, block: B:121:0x0138 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:122:0x0142 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:123:0x01b7 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:124:0x01b7 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:125:0x015f A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:130:0x0186 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:79:0x013c  */
    /* JADX WARN: Code duplicated, block: B:81:0x0140 A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:83:0x0145  */
    /* JADX WARN: Code duplicated, block: B:85:0x0149  */
    /* JADX WARN: Code duplicated, block: B:88:0x0155  */
    /* JADX WARN: Code duplicated, block: B:89:0x0159  */
    /* JADX WARN: Code duplicated, block: B:91:0x015d A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:93:0x0164  */
    /* JADX WARN: Code restructure failed: missing block: B:15:0x0047, code lost:
    
        if (defpackage.p92.c.e(r6) > (-65)) goto L115;
     */
    /* JADX WARN: Code restructure failed: missing block: B:17:0x004b, code lost:
    
        r22 = 1;
        r6 = r16;
     */
    /* JADX WARN: Code restructure failed: missing block: B:31:0x007f, code lost:
    
        if (defpackage.p92.c.e(r6) > (-65)) goto L115;
     */
    @Override // defpackage.pl0
    /*
        Code decompiled incorrectly, please refer to instructions dump.
        To view partially-correct code enable 'Show inconsistent code' option in preferences
    */
    public final int F(int r21, int r22, int r23, java.nio.ByteBuffer r24) {
        /*
            Method dump skipped, instruction units count: 494
            To view this dump change 'Code comments level' option to 'DEBUG'
        */
        throw new UnsupportedOperationException("Method not decompiled: defpackage.v92.F(int, int, int, java.nio.ByteBuffer):int");
    }

    /* JADX WARN: Code duplicated, block: B:21:0x004b  */
    /* JADX WARN: Code duplicated, block: B:25:0x0058  */
    /* JADX WARN: Code duplicated, block: B:27:0x005c A[LOOP:2: B:24:0x0056->B:27:0x005c, LOOP_END] */
    /* JADX WARN: Code duplicated, block: B:32:0x006e  */
    /* JADX WARN: Code duplicated, block: B:39:0x0086  */
    /* JADX WARN: Code duplicated, block: B:44:0x009e  */
    /* JADX WARN: Code duplicated, block: B:54:0x0068 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:55:0x0051 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:56:0x007e A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:57:0x0079 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:58:0x009a A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:59:0x0095 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:60:0x006c A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:61:0x0082 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:62:0x00b2 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:69:0x0065 A[SYNTHETIC] */
    @Override // defpackage.pl0
    public final String e(int i, int i2, byte[] bArr) throws InvalidProtocolBufferException {
        int i3;
        int i4;
        byte b;
        int i5;
        byte b2;
        switch (this.g) {
            case 0:
                if ((i | i2 | ((bArr.length - i) - i2)) < 0) {
                    throw new ArrayIndexOutOfBoundsException(String.format("buffer length=%d, index=%d, size=%d", Integer.valueOf(bArr.length), Integer.valueOf(i), Integer.valueOf(i2)));
                }
                int i6 = i + i2;
                char[] cArr = new char[i2];
                int i7 = 0;
                while (i < i6) {
                    byte b3 = bArr[i];
                    if (b3 < 0) {
                        i3 = i7;
                        while (i < i6) {
                            i4 = i + 1;
                            b = bArr[i];
                            if (b >= 0) {
                                i5 = i3 + 1;
                                cArr[i3] = (char) b;
                                while (i4 < i6) {
                                    b2 = bArr[i4];
                                    if (b2 >= 0) {
                                        i4++;
                                        cArr[i5] = (char) b2;
                                        i5++;
                                    } else {
                                        i3 = i5;
                                        i = i4;
                                    }
                                }
                                i3 = i5;
                                i = i4;
                            } else if (b < -32) {
                                if (i4 < i6) {
                                    throw InvalidProtocolBufferException.c();
                                }
                                i += 2;
                                wm3.h(b, bArr[i4], cArr, i3);
                                i3++;
                            } else if (b < -16) {
                                if (i4 < i6 - 1) {
                                    throw InvalidProtocolBufferException.c();
                                }
                                int i8 = i + 2;
                                i += 3;
                                wm3.g(b, bArr[i4], bArr[i8], cArr, i3);
                                i3++;
                            } else {
                                if (i4 < i6 - 2) {
                                    throw InvalidProtocolBufferException.c();
                                }
                                byte b4 = bArr[i4];
                                int i9 = i + 3;
                                byte b5 = bArr[i + 2];
                                i += 4;
                                wm3.f(b, b4, b5, bArr[i9], cArr, i3);
                                i3 += 2;
                            }
                        }
                        return new String(cArr, 0, i3);
                    }
                    i++;
                    cArr[i7] = (char) b3;
                    i7++;
                }
                i3 = i7;
                while (i < i6) {
                    i4 = i + 1;
                    b = bArr[i];
                    if (b >= 0) {
                        i5 = i3 + 1;
                        cArr[i3] = (char) b;
                        while (i4 < i6) {
                            b2 = bArr[i4];
                            if (b2 >= 0) {
                                i4++;
                                cArr[i5] = (char) b2;
                                i5++;
                            } else {
                                i3 = i5;
                                i = i4;
                            }
                        }
                        i3 = i5;
                        i = i4;
                    } else if (b < -32) {
                        if (i4 < i6) {
                            throw InvalidProtocolBufferException.c();
                        }
                        i += 2;
                        wm3.h(b, bArr[i4], cArr, i3);
                        i3++;
                    } else if (b < -16) {
                        if (i4 < i6 - 1) {
                            throw InvalidProtocolBufferException.c();
                        }
                        int i10 = i + 2;
                        i += 3;
                        wm3.g(b, bArr[i4], bArr[i10], cArr, i3);
                        i3++;
                    } else {
                        if (i4 < i6 - 2) {
                            throw InvalidProtocolBufferException.c();
                        }
                        byte b6 = bArr[i4];
                        int i11 = i + 3;
                        byte b7 = bArr[i + 2];
                        i += 4;
                        wm3.f(b, b6, b7, bArr[i11], cArr, i3);
                        i3 += 2;
                    }
                }
                return new String(cArr, 0, i3);
            default:
                Charset charset = Internal.a;
                String str = new String(bArr, i, i2, charset);
                if (str.indexOf(65533) >= 0 && !Arrays.equals(str.getBytes(charset), Arrays.copyOfRange(bArr, i, i2 + i))) {
                    throw InvalidProtocolBufferException.c();
                }
                return str;
        }
    }

    @Override // defpackage.pl0
    public final String g(ByteBuffer byteBuffer, int i, int i2) throws InvalidProtocolBufferException {
        long j;
        byte bE;
        byte bE2;
        switch (this.g) {
            case 0:
                return pl0.f(byteBuffer, i, i2);
            default:
                if ((i | i2 | ((byteBuffer.limit() - i) - i2)) < 0) {
                    throw new ArrayIndexOutOfBoundsException(String.format("buffer limit=%d, index=%d, limit=%d", Integer.valueOf(byteBuffer.limit()), Integer.valueOf(i), Integer.valueOf(i2)));
                }
                long jA = p92.a(byteBuffer) + ((long) i);
                long j2 = ((long) i2) + jA;
                char[] cArr = new char[i2];
                int i3 = 0;
                while (true) {
                    j = 1;
                    if (jA < j2 && (bE2 = p92.c.e(jA)) >= 0) {
                        jA++;
                        cArr[i3] = (char) bE2;
                        i3++;
                    }
                }
                int i4 = i3;
                while (jA < j2) {
                    long j3 = jA + j;
                    o92 o92Var = p92.c;
                    byte bE3 = o92Var.e(jA);
                    if (bE3 >= 0) {
                        int i5 = i4 + 1;
                        cArr[i4] = (char) bE3;
                        while (j3 < j2 && (bE = p92.c.e(j3)) >= 0) {
                            j3 += j;
                            cArr[i5] = (char) bE;
                            i5++;
                        }
                        i4 = i5;
                        jA = j3;
                    } else if (bE3 < -32) {
                        if (j3 >= j2) {
                            throw InvalidProtocolBufferException.c();
                        }
                        jA += 2;
                        wm3.h(bE3, o92Var.e(j3), cArr, i4);
                        i4++;
                    } else if (bE3 < -16) {
                        if (j3 >= j2 - j) {
                            throw InvalidProtocolBufferException.c();
                        }
                        long j4 = 2 + jA;
                        jA += 3;
                        wm3.g(bE3, o92Var.e(j3), o92Var.e(j4), cArr, i4);
                        i4++;
                    } else {
                        if (j3 >= j2 - 2) {
                            throw InvalidProtocolBufferException.c();
                        }
                        byte bE4 = o92Var.e(j3);
                        long j5 = jA + 3;
                        byte bE5 = o92Var.e(2 + jA);
                        jA += 4;
                        wm3.f(bE3, bE4, bE5, o92Var.e(j5), cArr, i4);
                        i4 += 2;
                    }
                    j = 1;
                }
                return new String(cArr, 0, i4);
        }
    }

    /* JADX WARN: Code duplicated, block: B:102:0x0230  */
    /* JADX WARN: Code duplicated, block: B:128:0x022b A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:129:0x0223 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:130:0x0222 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:69:0x0177  */
    /* JADX WARN: Code duplicated, block: B:70:0x017b  */
    /* JADX WARN: Code duplicated, block: B:72:0x017e  */
    /* JADX WARN: Code duplicated, block: B:77:0x0194  */
    /* JADX WARN: Code duplicated, block: B:79:0x0198  */
    /* JADX WARN: Code duplicated, block: B:82:0x01b0  */
    /* JADX WARN: Code duplicated, block: B:84:0x01b5  */
    /* JADX WARN: Code duplicated, block: B:86:0x01ba  */
    /* JADX WARN: Code duplicated, block: B:91:0x01e0  */
    /* JADX WARN: Code duplicated, block: B:93:0x01e8  */
    /* JADX WARN: Code duplicated, block: B:95:0x01f2  */
    @Override // defpackage.pl0
    public final int h(String str, byte[] bArr, int i, int i2) {
        int i3;
        char cCharAt;
        int i4;
        int i5;
        char cCharAt2;
        char cCharAt3;
        String str2;
        int i6;
        char cCharAt4;
        char c = 2048;
        char c2 = 128;
        char c3 = 55296;
        String str3 = "Failed writing ";
        switch (this.g) {
            case 0:
                int length = str.length();
                int i7 = i2 + i;
                int i8 = 0;
                while (i8 < length) {
                    int i9 = i8 + i;
                    if (i9 >= i7 || (cCharAt3 = str.charAt(i8)) >= 128) {
                        if (i8 == length) {
                            return i + length;
                        }
                        i3 = i + i8;
                        while (i8 < length) {
                            cCharAt = str.charAt(i8);
                            if (cCharAt >= 128 && i3 < i7) {
                                bArr[i3] = (byte) cCharAt;
                                i3++;
                            } else if (cCharAt < 2048 || i3 > i7 - 2) {
                                if ((cCharAt < 55296 && 57343 >= cCharAt) || i3 > i7 - 3) {
                                    if (i3 > i7 - 4) {
                                        if (55296 > cCharAt && cCharAt <= 57343 && ((i4 = i8 + 1) == str.length() || !Character.isSurrogatePair(cCharAt, str.charAt(i4)))) {
                                            throw new w92(i8, length);
                                        }
                                        throw new ArrayIndexOutOfBoundsException("Failed writing " + cCharAt + " at index " + i3);
                                    }
                                    i5 = i8 + 1;
                                    if (i5 != str.length()) {
                                        cCharAt2 = str.charAt(i5);
                                        if (Character.isSurrogatePair(cCharAt, cCharAt2)) {
                                            int codePoint = Character.toCodePoint(cCharAt, cCharAt2);
                                            bArr[i3] = (byte) ((codePoint >>> 18) | 240);
                                            bArr[i3 + 1] = (byte) (((codePoint >>> 12) & 63) | 128);
                                            int i10 = i3 + 3;
                                            bArr[i3 + 2] = (byte) (((codePoint >>> 6) & 63) | 128);
                                            i3 += 4;
                                            bArr[i10] = (byte) ((codePoint & 63) | 128);
                                            i8 = i5;
                                        } else {
                                            i8 = i5;
                                        }
                                    }
                                    throw new w92(i8 - 1, length);
                                }
                                bArr[i3] = (byte) ((cCharAt >>> '\f') | WindowSizeClass.HEIGHT_DP_MEDIUM_LOWER_BOUND);
                                int i11 = i3 + 2;
                                bArr[i3 + 1] = (byte) (((cCharAt >>> 6) & 63) | 128);
                                i3 += 3;
                                bArr[i11] = (byte) ((cCharAt & '?') | 128);
                                i8++;
                            } else {
                                int i12 = i3 + 1;
                                bArr[i3] = (byte) ((cCharAt >>> 6) | 960);
                                i3 += 2;
                                bArr[i12] = (byte) ((cCharAt & '?') | 128);
                            }
                            i8++;
                        }
                        return i3;
                    }
                    bArr[i9] = (byte) cCharAt3;
                    i8++;
                }
                if (i8 == length) {
                    return i + length;
                }
                i3 = i + i8;
                while (i8 < length) {
                    cCharAt = str.charAt(i8);
                    if (cCharAt >= 128) {
                        if (cCharAt < 2048) {
                            if (cCharAt < 55296) {
                                bArr[i3] = (byte) ((cCharAt >>> '\f') | WindowSizeClass.HEIGHT_DP_MEDIUM_LOWER_BOUND);
                                int i13 = i3 + 2;
                                bArr[i3 + 1] = (byte) (((cCharAt >>> 6) & 63) | 128);
                                i3 += 3;
                                bArr[i13] = (byte) ((cCharAt & '?') | 128);
                            } else {
                                bArr[i3] = (byte) ((cCharAt >>> '\f') | WindowSizeClass.HEIGHT_DP_MEDIUM_LOWER_BOUND);
                                int i14 = i3 + 2;
                                bArr[i3 + 1] = (byte) (((cCharAt >>> 6) & 63) | 128);
                                i3 += 3;
                                bArr[i14] = (byte) ((cCharAt & '?') | 128);
                            }
                            if (i3 > i7 - 4) {
                                if (55296 > cCharAt) {
                                }
                                throw new ArrayIndexOutOfBoundsException("Failed writing " + cCharAt + " at index " + i3);
                            }
                            i5 = i8 + 1;
                            if (i5 != str.length()) {
                                cCharAt2 = str.charAt(i5);
                                if (Character.isSurrogatePair(cCharAt, cCharAt2)) {
                                    int codePoint2 = Character.toCodePoint(cCharAt, cCharAt2);
                                    bArr[i3] = (byte) ((codePoint2 >>> 18) | 240);
                                    bArr[i3 + 1] = (byte) (((codePoint2 >>> 12) & 63) | 128);
                                    int i15 = i3 + 3;
                                    bArr[i3 + 2] = (byte) (((codePoint2 >>> 6) & 63) | 128);
                                    i3 += 4;
                                    bArr[i15] = (byte) ((codePoint2 & 63) | 128);
                                    i8 = i5;
                                } else {
                                    i8 = i5;
                                }
                            }
                            throw new w92(i8 - 1, length);
                        }
                        if (cCharAt < 55296) {
                            bArr[i3] = (byte) ((cCharAt >>> '\f') | WindowSizeClass.HEIGHT_DP_MEDIUM_LOWER_BOUND);
                            int i16 = i3 + 2;
                            bArr[i3 + 1] = (byte) (((cCharAt >>> 6) & 63) | 128);
                            i3 += 3;
                            bArr[i16] = (byte) ((cCharAt & '?') | 128);
                        } else {
                            bArr[i3] = (byte) ((cCharAt >>> '\f') | WindowSizeClass.HEIGHT_DP_MEDIUM_LOWER_BOUND);
                            int i17 = i3 + 2;
                            bArr[i3 + 1] = (byte) (((cCharAt >>> 6) & 63) | 128);
                            i3 += 3;
                            bArr[i17] = (byte) ((cCharAt & '?') | 128);
                        }
                        if (i3 > i7 - 4) {
                            if (55296 > cCharAt) {
                            }
                            throw new ArrayIndexOutOfBoundsException("Failed writing " + cCharAt + " at index " + i3);
                        }
                        i5 = i8 + 1;
                        if (i5 != str.length()) {
                            cCharAt2 = str.charAt(i5);
                            if (Character.isSurrogatePair(cCharAt, cCharAt2)) {
                                int codePoint3 = Character.toCodePoint(cCharAt, cCharAt2);
                                bArr[i3] = (byte) ((codePoint3 >>> 18) | 240);
                                bArr[i3 + 1] = (byte) (((codePoint3 >>> 12) & 63) | 128);
                                int i18 = i3 + 3;
                                bArr[i3 + 2] = (byte) (((codePoint3 >>> 6) & 63) | 128);
                                i3 += 4;
                                bArr[i18] = (byte) ((codePoint3 & 63) | 128);
                                i8 = i5;
                            } else {
                                i8 = i5;
                            }
                        }
                        throw new w92(i8 - 1, length);
                    }
                    if (cCharAt < 2048) {
                        if (cCharAt < 55296) {
                            bArr[i3] = (byte) ((cCharAt >>> '\f') | WindowSizeClass.HEIGHT_DP_MEDIUM_LOWER_BOUND);
                            int i19 = i3 + 2;
                            bArr[i3 + 1] = (byte) (((cCharAt >>> 6) & 63) | 128);
                            i3 += 3;
                            bArr[i19] = (byte) ((cCharAt & '?') | 128);
                        } else {
                            bArr[i3] = (byte) ((cCharAt >>> '\f') | WindowSizeClass.HEIGHT_DP_MEDIUM_LOWER_BOUND);
                            int i110 = i3 + 2;
                            bArr[i3 + 1] = (byte) (((cCharAt >>> 6) & 63) | 128);
                            i3 += 3;
                            bArr[i110] = (byte) ((cCharAt & '?') | 128);
                        }
                        if (i3 > i7 - 4) {
                            if (55296 > cCharAt) {
                            }
                            throw new ArrayIndexOutOfBoundsException("Failed writing " + cCharAt + " at index " + i3);
                        }
                        i5 = i8 + 1;
                        if (i5 != str.length()) {
                            cCharAt2 = str.charAt(i5);
                            if (Character.isSurrogatePair(cCharAt, cCharAt2)) {
                                int codePoint4 = Character.toCodePoint(cCharAt, cCharAt2);
                                bArr[i3] = (byte) ((codePoint4 >>> 18) | 240);
                                bArr[i3 + 1] = (byte) (((codePoint4 >>> 12) & 63) | 128);
                                int i111 = i3 + 3;
                                bArr[i3 + 2] = (byte) (((codePoint4 >>> 6) & 63) | 128);
                                i3 += 4;
                                bArr[i111] = (byte) ((codePoint4 & 63) | 128);
                                i8 = i5;
                            } else {
                                i8 = i5;
                            }
                        }
                        throw new w92(i8 - 1, length);
                    }
                    if (cCharAt < 55296) {
                        bArr[i3] = (byte) ((cCharAt >>> '\f') | WindowSizeClass.HEIGHT_DP_MEDIUM_LOWER_BOUND);
                        int i112 = i3 + 2;
                        bArr[i3 + 1] = (byte) (((cCharAt >>> 6) & 63) | 128);
                        i3 += 3;
                        bArr[i112] = (byte) ((cCharAt & '?') | 128);
                    } else {
                        bArr[i3] = (byte) ((cCharAt >>> '\f') | WindowSizeClass.HEIGHT_DP_MEDIUM_LOWER_BOUND);
                        int i113 = i3 + 2;
                        bArr[i3 + 1] = (byte) (((cCharAt >>> 6) & 63) | 128);
                        i3 += 3;
                        bArr[i113] = (byte) ((cCharAt & '?') | 128);
                    }
                    if (i3 > i7 - 4) {
                        if (55296 > cCharAt) {
                        }
                        throw new ArrayIndexOutOfBoundsException("Failed writing " + cCharAt + " at index " + i3);
                    }
                    i5 = i8 + 1;
                    if (i5 != str.length()) {
                        cCharAt2 = str.charAt(i5);
                        if (Character.isSurrogatePair(cCharAt, cCharAt2)) {
                            int codePoint5 = Character.toCodePoint(cCharAt, cCharAt2);
                            bArr[i3] = (byte) ((codePoint5 >>> 18) | 240);
                            bArr[i3 + 1] = (byte) (((codePoint5 >>> 12) & 63) | 128);
                            int i114 = i3 + 3;
                            bArr[i3 + 2] = (byte) (((codePoint5 >>> 6) & 63) | 128);
                            i3 += 4;
                            bArr[i114] = (byte) ((codePoint5 & 63) | 128);
                            i8 = i5;
                        } else {
                            i8 = i5;
                        }
                    }
                    throw new w92(i8 - 1, length);
                    i8++;
                }
                return i3;
            default:
                long j = i;
                long j2 = ((long) i2) + j;
                int length2 = str.length();
                if (length2 > i2 || bArr.length - i2 < i) {
                    my1.g(str.charAt(length2 - 1), i + i2);
                    return 0;
                }
                int i20 = 0;
                while (i20 < length2 && (cCharAt4 = str.charAt(i20)) < 128) {
                    p92.o(bArr, j, (byte) cCharAt4);
                    i20++;
                    j++;
                }
                if (i20 != length2) {
                    while (i20 < length2) {
                        char cCharAt5 = str.charAt(i20);
                        if (cCharAt5 < c2 && j < j2) {
                            p92.o(bArr, j, (byte) cCharAt5);
                            str2 = str3;
                            j++;
                        } else if (cCharAt5 >= c || j > j2 - 2) {
                            str2 = str3;
                            if ((cCharAt5 >= c3 && 57343 >= cCharAt5) || j > j2 - 3) {
                                if (j > j2 - 4) {
                                    if (55296 <= cCharAt5 && cCharAt5 <= 57343 && ((i6 = i20 + 1) == length2 || !Character.isSurrogatePair(cCharAt5, str.charAt(i6)))) {
                                        throw new w92(i20, length2);
                                    }
                                    throw new ArrayIndexOutOfBoundsException(str2 + cCharAt5 + " at index " + j);
                                }
                                int i21 = i20 + 1;
                                if (i21 != length2) {
                                    char cCharAt6 = str.charAt(i21);
                                    if (Character.isSurrogatePair(cCharAt5, cCharAt6)) {
                                        int codePoint6 = Character.toCodePoint(cCharAt5, cCharAt6);
                                        p92.o(bArr, j, (byte) ((codePoint6 >>> 18) | 240));
                                        p92.o(bArr, j + 1, (byte) (((codePoint6 >>> 12) & 63) | 128));
                                        long j3 = j + 3;
                                        p92.o(bArr, j + 2, (byte) (((codePoint6 >>> 6) & 63) | 128));
                                        j += 4;
                                        p92.o(bArr, j3, (byte) ((codePoint6 & 63) | 128));
                                        i20 = i21;
                                    } else {
                                        i20 = i21;
                                    }
                                }
                                throw new w92(i20 - 1, length2);
                            }
                            p92.o(bArr, j, (byte) ((cCharAt5 >>> '\f') | WindowSizeClass.HEIGHT_DP_MEDIUM_LOWER_BOUND));
                            long j4 = j + 2;
                            p92.o(bArr, j + 1, (byte) (((cCharAt5 >>> 6) & 63) | c2));
                            j += 3;
                            p92.o(bArr, j4, (byte) ((cCharAt5 & '?') | 128));
                        } else {
                            str2 = str3;
                            long j5 = j + 1;
                            p92.o(bArr, j, (byte) ((cCharAt5 >>> 6) | 960));
                            j += 2;
                            p92.o(bArr, j5, (byte) ((cCharAt5 & '?') | c2));
                        }
                        i20++;
                        str3 = str2;
                        c = 2048;
                        c2 = 128;
                        c3 = 55296;
                    }
                }
                return (int) j;
        }
    }

    @Override // defpackage.pl0
    public final void j(ByteBuffer byteBuffer, String str) {
        long j;
        char c;
        long j2;
        char c2;
        int i;
        char cCharAt;
        switch (this.g) {
            case 0:
                pl0.i(byteBuffer, str);
                return;
            default:
                long jA = p92.a(byteBuffer);
                long jPosition = ((long) byteBuffer.position()) + jA;
                long jLimit = ((long) byteBuffer.limit()) + jA;
                int length = str.length();
                if (length > jLimit - jPosition) {
                    my1.g(str.charAt(length - 1), byteBuffer.limit());
                    return;
                }
                int i2 = 0;
                while (true) {
                    j = 1;
                    c = 128;
                    if (i2 < length && (cCharAt = str.charAt(i2)) < 128) {
                        p92.n(jPosition, (byte) cCharAt);
                        i2++;
                        jPosition = 1 + jPosition;
                    }
                }
                if (i2 == length) {
                    byteBuffer.position((int) (jPosition - jA));
                    return;
                }
                while (i2 < length) {
                    char cCharAt2 = str.charAt(i2);
                    if (cCharAt2 < c && jPosition < jLimit) {
                        p92.n(jPosition, (byte) cCharAt2);
                        j2 = j;
                        c2 = c;
                        jPosition += j;
                    } else if (cCharAt2 >= 2048 || jPosition > jLimit - 2) {
                        j2 = j;
                        if ((cCharAt2 >= 55296 && 57343 >= cCharAt2) || jPosition > jLimit - 3) {
                            if (jPosition > jLimit - 4) {
                                if (55296 <= cCharAt2 && cCharAt2 <= 57343 && ((i = i2 + 1) == length || !Character.isSurrogatePair(cCharAt2, str.charAt(i)))) {
                                    throw new w92(i2, length);
                                }
                                throw new ArrayIndexOutOfBoundsException("Failed writing " + cCharAt2 + " at index " + jPosition);
                            }
                            int i3 = i2 + 1;
                            if (i3 != length) {
                                char cCharAt3 = str.charAt(i3);
                                if (Character.isSurrogatePair(cCharAt2, cCharAt3)) {
                                    int codePoint = Character.toCodePoint(cCharAt2, cCharAt3);
                                    p92.n(jPosition, (byte) ((codePoint >>> 18) | 240));
                                    c2 = 128;
                                    p92.n(jPosition + j2, (byte) (((codePoint >>> 12) & 63) | 128));
                                    long j3 = jPosition + 3;
                                    p92.n(jPosition + 2, (byte) (((codePoint >>> 6) & 63) | 128));
                                    jPosition += 4;
                                    p92.n(j3, (byte) ((codePoint & 63) | 128));
                                    i2 = i3;
                                } else {
                                    i2 = i3;
                                }
                            }
                            throw new w92(i2 - 1, length);
                        }
                        p92.n(jPosition, (byte) ((cCharAt2 >>> '\f') | WindowSizeClass.HEIGHT_DP_MEDIUM_LOWER_BOUND));
                        long j4 = jPosition + 2;
                        p92.n(jPosition + j2, (byte) (((cCharAt2 >>> 6) & 63) | 128));
                        jPosition += 3;
                        p92.n(j4, (byte) ((cCharAt2 & '?') | 128));
                        c2 = 128;
                    } else {
                        j2 = j;
                        long j5 = jPosition + j2;
                        p92.n(jPosition, (byte) ((cCharAt2 >>> 6) | 960));
                        jPosition += 2;
                        p92.n(j5, (byte) ((cCharAt2 & '?') | c));
                        c2 = c;
                    }
                    i2++;
                    c = c2;
                    j = j2;
                    jA = jA;
                }
                byteBuffer.position((int) (jPosition - jA));
                return;
        }
    }
}
