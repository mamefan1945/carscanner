package defpackage;

import androidx.tracing.Trace;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class o63 {
    public static final /* synthetic */ int zza = 0;

    public static int a(byte[] bArr, int i, j63 j63Var) throws jb3 {
        int iF = f(bArr, i, j63Var);
        int i2 = j63Var.zza;
        if (i2 < 0) {
            ui2.e("CodedInputStream encountered an embedded string or message which claimed to have negative size.");
            return 0;
        }
        if (i2 > bArr.length - iF) {
            ui2.e("While parsing a protocol message, the input ended unexpectedly in the middle of a field.  This could mean either that the input has been truncated or that an embedded message misreported its own length.");
            return 0;
        }
        if (i2 == 0) {
            j63Var.zzc = f83.zza;
            return iF;
        }
        j63Var.zzc = f83.l(iF, i2, bArr);
        return iF + i2;
    }

    public static int b(int i, byte[] bArr) {
        int i2 = bArr[i] & r72.MAX_VALUE;
        int i3 = bArr[i + 1] & r72.MAX_VALUE;
        int i4 = bArr[i + 2] & r72.MAX_VALUE;
        return ((bArr[i + 3] & r72.MAX_VALUE) << 24) | (i3 << 8) | i2 | (i4 << 16);
    }

    public static int c(sc3 sc3Var, int i, byte[] bArr, int i2, int i3, ab3 ab3Var, j63 j63Var) throws jb3 {
        ra3 ra3VarA = sc3Var.a();
        sc3 sc3Var2 = sc3Var;
        byte[] bArr2 = bArr;
        int i4 = i3;
        j63 j63Var2 = j63Var;
        int iK = k(ra3VarA, sc3Var2, bArr2, i2, i4, j63Var2);
        sc3Var2.b(ra3VarA);
        j63Var2.zzc = ra3VarA;
        ab3Var.add(ra3VarA);
        while (iK < i4) {
            j63 j63Var3 = j63Var2;
            int i5 = i4;
            int iF = f(bArr2, iK, j63Var3);
            if (i != j63Var3.zza) {
                break;
            }
            byte[] bArr3 = bArr2;
            sc3 sc3Var3 = sc3Var2;
            ra3 ra3VarA2 = sc3Var3.a();
            iK = k(ra3VarA2, sc3Var3, bArr3, iF, i5, j63Var3);
            sc3Var2 = sc3Var3;
            bArr2 = bArr3;
            i4 = i5;
            j63Var2 = j63Var3;
            sc3Var2.b(ra3VarA2);
            j63Var2.zzc = ra3VarA2;
            ab3Var.add(ra3VarA2);
        }
        return iK;
    }

    public static int d(byte[] bArr, int i, ab3 ab3Var, j63 j63Var) throws jb3 {
        ta3 ta3Var = (ta3) ab3Var;
        int iF = f(bArr, i, j63Var);
        int i2 = j63Var.zza + iF;
        while (iF < i2) {
            iF = f(bArr, iF, j63Var);
            ta3Var.f(j63Var.zza);
        }
        if (iF == i2) {
            return iF;
        }
        ui2.e("While parsing a protocol message, the input ended unexpectedly in the middle of a field.  This could mean either that the input has been truncated or that an embedded message misreported its own length.");
        return 0;
    }

    public static int e(int i, byte[] bArr, int i2, int i3, jd3 jd3Var, j63 j63Var) throws jb3 {
        if ((i >>> 3) == 0) {
            ui2.e("Protocol message contained an invalid tag (zero).");
            return 0;
        }
        int i4 = i & 7;
        if (i4 == 0) {
            int i5 = i(bArr, i2, j63Var);
            jd3Var.c(i, Long.valueOf(j63Var.zzb));
            return i5;
        }
        if (i4 == 1) {
            jd3Var.c(i, Long.valueOf(l(i2, bArr)));
            return i2 + 8;
        }
        if (i4 == 2) {
            int iF = f(bArr, i2, j63Var);
            int i6 = j63Var.zza;
            if (i6 < 0) {
                ui2.e("CodedInputStream encountered an embedded string or message which claimed to have negative size.");
                return 0;
            }
            if (i6 > bArr.length - iF) {
                ui2.e("While parsing a protocol message, the input ended unexpectedly in the middle of a field.  This could mean either that the input has been truncated or that an embedded message misreported its own length.");
                return 0;
            }
            if (i6 == 0) {
                jd3Var.c(i, f83.zza);
            } else {
                jd3Var.c(i, f83.l(iF, i6, bArr));
            }
            return iF + i6;
        }
        if (i4 != 3) {
            if (i4 == 5) {
                jd3Var.c(i, Integer.valueOf(b(i2, bArr)));
                return i2 + 4;
            }
            ui2.e("Protocol message contained an invalid tag (zero).");
            return 0;
        }
        int i7 = (i & (-8)) | 4;
        jd3 jd3VarB = jd3.b();
        int i8 = j63Var.zze + 1;
        j63Var.zze = i8;
        if (i8 >= 100) {
            ui2.e("Protocol message had too many levels of nesting.  May be malicious.  Use setRecursionLimit() to increase the recursion depth limit.");
            return 0;
        }
        int i9 = 0;
        while (i2 < i3) {
            int iF2 = f(bArr, i2, j63Var);
            int i10 = j63Var.zza;
            if (i10 == i7) {
                i9 = i10;
                i2 = iF2;
                break;
            }
            i2 = e(i10, bArr, iF2, i3, jd3VarB, j63Var);
            i9 = i10;
        }
        j63Var.zze--;
        if (i2 > i3 || i9 != i7) {
            ui2.e("Failed to parse the message.");
            return 0;
        }
        jd3Var.c(i, jd3VarB);
        return i2;
    }

    public static int f(byte[] bArr, int i, j63 j63Var) {
        int i2 = i + 1;
        byte b = bArr[i];
        if (b < 0) {
            return g(b, bArr, i2, j63Var);
        }
        j63Var.zza = b;
        return i2;
    }

    public static int g(int i, byte[] bArr, int i2, j63 j63Var) {
        byte b = bArr[i2];
        int i3 = i2 + 1;
        int i4 = i & Trace.MAX_TRACE_LABEL_LENGTH;
        if (b >= 0) {
            j63Var.zza = i4 | (b << 7);
            return i3;
        }
        int i5 = i4 | ((b & gi.MAX_VALUE) << 7);
        int i6 = i2 + 2;
        byte b2 = bArr[i3];
        if (b2 >= 0) {
            j63Var.zza = i5 | (b2 << 14);
            return i6;
        }
        int i7 = i5 | ((b2 & gi.MAX_VALUE) << 14);
        int i8 = i2 + 3;
        byte b3 = bArr[i6];
        if (b3 >= 0) {
            j63Var.zza = i7 | (b3 << 21);
            return i8;
        }
        int i9 = i7 | ((b3 & gi.MAX_VALUE) << 21);
        int i10 = i2 + 4;
        byte b4 = bArr[i8];
        if (b4 >= 0) {
            j63Var.zza = i9 | (b4 << 28);
            return i10;
        }
        int i11 = i9 | ((b4 & gi.MAX_VALUE) << 28);
        while (true) {
            int i12 = i10 + 1;
            if (bArr[i10] >= 0) {
                j63Var.zza = i11;
                return i12;
            }
            i10 = i12;
        }
    }

    public static int h(int i, byte[] bArr, int i2, int i3, ab3 ab3Var, j63 j63Var) {
        ta3 ta3Var = (ta3) ab3Var;
        int iF = f(bArr, i2, j63Var);
        ta3Var.f(j63Var.zza);
        while (iF < i3) {
            int iF2 = f(bArr, iF, j63Var);
            if (i != j63Var.zza) {
                break;
            }
            iF = f(bArr, iF2, j63Var);
            ta3Var.f(j63Var.zza);
        }
        return iF;
    }

    public static int i(byte[] bArr, int i, j63 j63Var) {
        long j = bArr[i];
        int i2 = i + 1;
        if (j >= 0) {
            j63Var.zzb = j;
            return i2;
        }
        int i3 = i + 2;
        byte b = bArr[i2];
        long j2 = (j & 127) | (((long) (b & gi.MAX_VALUE)) << 7);
        int i4 = 7;
        while (b < 0) {
            int i5 = i3 + 1;
            byte b2 = bArr[i3];
            i4 += 7;
            j2 |= ((long) (b2 & gi.MAX_VALUE)) << i4;
            b = b2;
            i3 = i5;
        }
        j63Var.zzb = j2;
        return i3;
    }

    public static int j(Object obj, sc3 sc3Var, byte[] bArr, int i, int i2, int i3, j63 j63Var) throws jb3 {
        jc3 jc3Var = (jc3) sc3Var;
        int i4 = j63Var.zze + 1;
        j63Var.zze = i4;
        if (i4 >= 100) {
            ui2.e("Protocol message had too many levels of nesting.  May be malicious.  Use setRecursionLimit() to increase the recursion depth limit.");
            return 0;
        }
        int iR = jc3Var.r(obj, bArr, i, i2, i3, j63Var);
        j63Var.zze--;
        j63Var.zzc = obj;
        return iR;
    }

    public static int k(Object obj, sc3 sc3Var, byte[] bArr, int i, int i2, j63 j63Var) throws jb3 {
        int iG = i + 1;
        int i3 = bArr[i];
        if (i3 < 0) {
            iG = g(i3, bArr, iG, j63Var);
            i3 = j63Var.zza;
        }
        int i4 = iG;
        if (i3 < 0 || i3 > i2 - i4) {
            ui2.e("While parsing a protocol message, the input ended unexpectedly in the middle of a field.  This could mean either that the input has been truncated or that an embedded message misreported its own length.");
            return 0;
        }
        int i5 = j63Var.zze + 1;
        j63Var.zze = i5;
        if (i5 >= 100) {
            ui2.e("Protocol message had too many levels of nesting.  May be malicious.  Use setRecursionLimit() to increase the recursion depth limit.");
            return 0;
        }
        int i6 = i4 + i3;
        sc3Var.h(obj, bArr, i4, i6, j63Var);
        j63Var.zze--;
        j63Var.zzc = obj;
        return i6;
    }

    public static long l(int i, byte[] bArr) {
        return (((long) bArr[i]) & 255) | ((((long) bArr[i + 1]) & 255) << 8) | ((((long) bArr[i + 2]) & 255) << 16) | ((((long) bArr[i + 3]) & 255) << 24) | ((((long) bArr[i + 4]) & 255) << 32) | ((((long) bArr[i + 5]) & 255) << 40) | ((((long) bArr[i + 6]) & 255) << 48) | ((((long) bArr[i + 7]) & 255) << 56);
    }
}
