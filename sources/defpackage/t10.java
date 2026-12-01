package defpackage;

import java.util.concurrent.TimeUnit;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class t10 {
    public static final long MAX_MILLIS = 4611686018427387903L;
    public static final long MAX_NANOS = 4611686018426999999L;
    public static final long MICROS_IN_MILLIS = 1000;
    public static final long MILLIS_IN_DAY = 86400000;
    public static final long MILLIS_IN_HOUR = 3600000;
    public static final long MILLIS_IN_MINUTE = 60000;
    public static final long MILLIS_IN_SECOND = 1000;
    public static final long NANOS_IN_MICROS = 1000;
    public static final int NANOS_IN_MILLIS = 1000000;

    public static final long a(long j, long j2) {
        if (j == 4611686018427387903L || j == -4611686018427387903L) {
            return ((-4611686018427387903L >= j2 || j2 >= 4611686018427387903L) && (j2 ^ j) < 0) ? q10.INVALID_RAW_VALUE : j;
        }
        return (j2 == 4611686018427387903L || j2 == -4611686018427387903L) ? j2 : wm3.c(j + j2, -4611686018427387903L, 4611686018427387903L);
    }

    public static final long b(long j) {
        long j2 = (j << 1) + 1;
        q10.Companion.getClass();
        int i = r10.a;
        return j2;
    }

    public static final long c(long j) {
        long j2 = j << 1;
        q10.Companion.getClass();
        int i = r10.a;
        return j2;
    }

    /* JADX WARN: Code duplicated, block: B:101:0x0181  */
    /* JADX WARN: Code duplicated, block: B:106:0x019a A[LOOP:7: B:105:0x0198->B:106:0x019a, LOOP_END] */
    /* JADX WARN: Code duplicated, block: B:109:0x01a8  */
    /* JADX WARN: Code duplicated, block: B:115:0x01b9  */
    /* JADX WARN: Code duplicated, block: B:139:0x0231  */
    /* JADX WARN: Code duplicated, block: B:141:0x0235  */
    /* JADX WARN: Code duplicated, block: B:143:0x0239  */
    /* JADX WARN: Code duplicated, block: B:145:0x023d  */
    /* JADX WARN: Code duplicated, block: B:146:0x023f  */
    /* JADX WARN: Code duplicated, block: B:147:0x0242  */
    /* JADX WARN: Code duplicated, block: B:148:0x0245  */
    /* JADX WARN: Code duplicated, block: B:149:0x0248  */
    /* JADX WARN: Code duplicated, block: B:151:0x024c  */
    /* JADX WARN: Code duplicated, block: B:152:0x024e  */
    /* JADX WARN: Code duplicated, block: B:159:0x025f A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:160:0x0261  */
    /* JADX WARN: Code duplicated, block: B:163:0x026d A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:164:0x026f  */
    /* JADX WARN: Code duplicated, block: B:166:0x0282  */
    /* JADX WARN: Code duplicated, block: B:198:0x02b0 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:199:0x02b0 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:200:0x0225 A[ADDED_TO_REGION, REMOVE, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:203:0x0298 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:205:0x0269 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:206:0x0294 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:207:0x0290 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:215:0x010d A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:225:0x015a A[ADDED_TO_REGION, REMOVE, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:229:0x0193 A[ADDED_TO_REGION, REMOVE, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:43:0x0096  */
    /* JADX WARN: Code duplicated, block: B:77:0x0117  */
    /* JADX WARN: Code duplicated, block: B:81:0x0121  */
    /* JADX WARN: Code duplicated, block: B:87:0x0130  */
    /* JADX WARN: Code duplicated, block: B:89:0x0140  */
    /* JADX WARN: Code duplicated, block: B:91:0x0148  */
    /* JADX WARN: Code duplicated, block: B:96:0x0161 A[LOOP:5: B:95:0x015f->B:96:0x0161, LOOP_END] */
    /* JADX WARN: Code duplicated, block: B:99:0x0177  */
    public static long d(String str) {
        int i;
        int i2;
        int i3;
        int i4;
        long j;
        int i5;
        int i6;
        int i7;
        long j2;
        char cCharAt;
        v10 v10Var;
        long jA;
        int i8;
        int iMin;
        int i9;
        int i10;
        int i11;
        int iMin2;
        int i12;
        int i13;
        double d;
        long jRound;
        char cCharAt2;
        char cCharAt3;
        char cCharAt4;
        char cCharAt5;
        int i14;
        int i15;
        char cCharAt6;
        if (str.length() == 0) {
            jj1.h("The string is empty");
            return 0L;
        }
        char cCharAt7 = str.charAt(0);
        int i16 = 1;
        char c = '-';
        char c2 = '+';
        if (cCharAt7 != '+') {
            i2 = cCharAt7 != '-' ? 0 : 1;
            i = i2;
        } else {
            i = 0;
            i2 = 1;
        }
        if (str.length() <= i2) {
            jj1.h("No components");
            return 0L;
        }
        if (str.charAt(i2) != 'P') {
            jj1.h("");
            return 0L;
        }
        int i17 = i2 + 1;
        if (i17 == str.length()) {
            jj1.h("");
            return 0L;
        }
        int i18 = 0;
        v10 v10Var2 = null;
        long jE = 0;
        long j3 = 0;
        while (i17 < str.length()) {
            char cCharAt8 = str.charAt(i17);
            if (cCharAt8 != 'T') {
                ku0.Companion.getClass();
                ku0 ku0Var = ku0.c;
                int i19 = i16;
                char cCharAt9 = str.charAt(i17);
                if (cCharAt9 != c2) {
                    if (cCharAt9 != c) {
                        i3 = i17;
                    } else {
                        i3 = i17 + 1;
                        i4 = -1;
                    }
                    while (i3 < str.length() && str.charAt(i3) == '0') {
                        i3++;
                    }
                    j = 0;
                    while (true) {
                        if (i3 < str.length()) {
                            cCharAt5 = str.charAt(i3);
                            i5 = i17;
                            if ('0' > cCharAt5 && cCharAt5 < ':') {
                                i14 = cCharAt5 - '0';
                                i15 = i;
                                long j4 = ku0Var.a;
                                if (j > j4 || (j == j4 && i14 > ku0Var.b)) {
                                    i6 = i15;
                                    while (i3 < str.length() && '0' <= (cCharAt6 = str.charAt(i3)) && cCharAt6 < ':') {
                                        i3++;
                                    }
                                    if (i3 != str.length()) {
                                        if (i3 != i5 + ((cCharAt8 == '+' || cCharAt8 == '-') ? i19 : 0)) {
                                            j = 4611686018427387903L;
                                        }
                                    }
                                    jj1.h("");
                                    return 0L;
                                }
                                j = (j << 3) + (j << i19) + ((long) i14);
                                i3++;
                                i17 = i5;
                                ku0Var = ku0Var;
                                i = i15;
                            }
                            j2 = j;
                            if (str.charAt(i3) == '.') {
                                i8 = i3 + 1;
                                iMin = Math.min(i3 + 7, str.length());
                                i10 = 0;
                                for (i9 = i8; i9 < iMin; i9++) {
                                    cCharAt4 = str.charAt(i9);
                                    if ('0' <= cCharAt4 || cCharAt4 >= ':') {
                                        for (i11 = 0; i11 < 6 - (i9 - i8); i11++) {
                                            i10 = (i10 << 1) + (i10 << 3);
                                        }
                                        iMin2 = Math.min(i9 + 9, str.length());
                                        i3 = i9;
                                        i12 = 0;
                                        while (i3 < iMin2) {
                                            cCharAt3 = str.charAt(i3);
                                            int i20 = iMin2;
                                            if ('0' <= cCharAt3 || cCharAt3 >= ':') {
                                                for (i13 = 0; i13 < 9 - (i3 - i9); i13++) {
                                                    i12 = (i12 << 1) + (i12 << 3);
                                                }
                                                while (i3 < str.length() && '0' <= (cCharAt2 = str.charAt(i3)) && cCharAt2 < ':') {
                                                    i3++;
                                                }
                                                if (i3 != i8 || i3 == str.length() || str.charAt(i3) != 'S') {
                                                    jj1.h("");
                                                    return 0L;
                                                }
                                                long j5 = (((long) i10) * 1000000000) + ((long) i12);
                                                long j6 = i4;
                                                v10 v10Var3 = v10.SECONDS;
                                                double d2 = j5;
                                                switch (s10.$EnumSwitchMapping$0[v10Var3.ordinal()]) {
                                                    case 1:
                                                        d = 1.0E-12d;
                                                        break;
                                                    case 2:
                                                        d = 1.0E-15d;
                                                        break;
                                                    case 3:
                                                        d = 1.0E-9d;
                                                        break;
                                                    case 4:
                                                        d = 1.0E-6d;
                                                        break;
                                                    case 5:
                                                        d = 6.0E-5d;
                                                        break;
                                                    case 6:
                                                        d = 0.0036d;
                                                        break;
                                                    case 7:
                                                        d = 0.0864d;
                                                        break;
                                                    default:
                                                        cs.j(v10Var3, "Unknown unit: ");
                                                        jRound = 0;
                                                        j3 = jRound * j6;
                                                        break;
                                                }
                                                double d3 = d2 * d;
                                                if (Double.isNaN(d3)) {
                                                    jj1.h("Cannot round NaN value.");
                                                    jRound = 0;
                                                } else {
                                                    jRound = Math.round(d3);
                                                }
                                                j3 = jRound * j6;
                                            } else {
                                                i12 = (cCharAt3 - '0') + (i12 << 3) + (i12 << 1);
                                                i3++;
                                                iMin2 = i20;
                                            }
                                        }
                                        while (i13 < 9 - (i3 - i9)) {
                                            i12 = (i12 << 1) + (i12 << 3);
                                        }
                                        while (i3 < str.length()) {
                                            i3++;
                                        }
                                        if (i3 != i8) {
                                        }
                                        jj1.h("");
                                        return 0L;
                                    }
                                    i10 = (cCharAt4 - '0') + (i10 << 3) + (i10 << 1);
                                }
                                while (i11 < 6 - (i9 - i8)) {
                                    i10 = (i10 << 1) + (i10 << 3);
                                }
                                iMin2 = Math.min(i9 + 9, str.length());
                                i3 = i9;
                                i12 = 0;
                                while (i3 < iMin2) {
                                    cCharAt3 = str.charAt(i3);
                                    int i21 = iMin2;
                                    if ('0' <= cCharAt3) {
                                    }
                                    while (i13 < 9 - (i3 - i9)) {
                                        i12 = (i12 << 1) + (i12 << 3);
                                    }
                                    while (i3 < str.length()) {
                                        i3++;
                                    }
                                    if (i3 != i8) {
                                    }
                                    jj1.h("");
                                    return 0L;
                                }
                                while (i13 < 9 - (i3 - i9)) {
                                    i12 = (i12 << 1) + (i12 << 3);
                                }
                                while (i3 < str.length()) {
                                    i3++;
                                }
                                if (i3 != i8) {
                                }
                                jj1.h("");
                                return 0L;
                            }
                            cCharAt = str.charAt(i3);
                            if (cCharAt == 'D') {
                                v10Var = v10.DAYS;
                            } else if (cCharAt == 'H') {
                                v10Var = v10.HOURS;
                            } else if (cCharAt == 'M') {
                                v10Var = v10.MINUTES;
                            } else if (cCharAt != 'S') {
                                v10Var = null;
                            } else {
                                v10Var = v10.SECONDS;
                            }
                            if (v10Var == null) {
                                throw new IllegalArgumentException("Unknown duration unit short name: " + str.charAt(i3));
                            }
                            if (v10Var2 == null && v10Var2.compareTo(v10Var) <= 0) {
                                jj1.h("Unexpected order of duration components");
                                return 0L;
                            }
                            if (v10Var == v10.DAYS) {
                                if (i18 != 0) {
                                    jj1.h("");
                                    return 0L;
                                }
                                jE = aj2.e(j2, v10Var) * ((long) i4);
                            } else {
                                if (i18 == 0) {
                                    jj1.h("");
                                    return 0L;
                                }
                                jA = a(jE, aj2.e(j2, v10Var) * ((long) i4));
                                if (jA == q10.INVALID_RAW_VALUE) {
                                    jj1.h("");
                                    return 0L;
                                }
                                jE = jA;
                            }
                            i17 = i3 + 1;
                            v10Var2 = v10Var;
                            i16 = i19;
                            i = i6;
                            c = '-';
                            c2 = '+';
                        } else {
                            i5 = i17;
                        }
                        i6 = i;
                        if (i3 == str.length()) {
                            if (cCharAt8 != '+' || cCharAt8 == '-') {
                                i7 = i19;
                            } else {
                                i7 = 0;
                            }
                            if (i3 == i5 + i7) {
                            }
                            j2 = j;
                            if (str.charAt(i3) == '.') {
                                i8 = i3 + 1;
                                iMin = Math.min(i3 + 7, str.length());
                                i10 = 0;
                                while (i9 < iMin) {
                                    cCharAt4 = str.charAt(i9);
                                    if ('0' <= cCharAt4) {
                                    }
                                    while (i11 < 6 - (i9 - i8)) {
                                        i10 = (i10 << 1) + (i10 << 3);
                                    }
                                    iMin2 = Math.min(i9 + 9, str.length());
                                    i3 = i9;
                                    i12 = 0;
                                    while (i3 < iMin2) {
                                        cCharAt3 = str.charAt(i3);
                                        int i22 = iMin2;
                                        if ('0' <= cCharAt3) {
                                        }
                                        while (i13 < 9 - (i3 - i9)) {
                                            i12 = (i12 << 1) + (i12 << 3);
                                        }
                                        while (i3 < str.length()) {
                                            i3++;
                                        }
                                        if (i3 != i8) {
                                        }
                                        jj1.h("");
                                        return 0L;
                                    }
                                    while (i13 < 9 - (i3 - i9)) {
                                        i12 = (i12 << 1) + (i12 << 3);
                                    }
                                    while (i3 < str.length()) {
                                        i3++;
                                    }
                                    if (i3 != i8) {
                                    }
                                    jj1.h("");
                                    return 0L;
                                }
                                while (i11 < 6 - (i9 - i8)) {
                                    i10 = (i10 << 1) + (i10 << 3);
                                }
                                iMin2 = Math.min(i9 + 9, str.length());
                                i3 = i9;
                                i12 = 0;
                                while (i3 < iMin2) {
                                    cCharAt3 = str.charAt(i3);
                                    int i23 = iMin2;
                                    if ('0' <= cCharAt3) {
                                    }
                                    while (i13 < 9 - (i3 - i9)) {
                                        i12 = (i12 << 1) + (i12 << 3);
                                    }
                                    while (i3 < str.length()) {
                                        i3++;
                                    }
                                    if (i3 != i8) {
                                    }
                                    jj1.h("");
                                    return 0L;
                                }
                                while (i13 < 9 - (i3 - i9)) {
                                    i12 = (i12 << 1) + (i12 << 3);
                                }
                                while (i3 < str.length()) {
                                    i3++;
                                }
                                if (i3 != i8) {
                                }
                                jj1.h("");
                                return 0L;
                            }
                            cCharAt = str.charAt(i3);
                            if (cCharAt == 'D') {
                                v10Var = v10.DAYS;
                            } else if (cCharAt == 'H') {
                                v10Var = v10.HOURS;
                            } else if (cCharAt == 'M') {
                                v10Var = v10.MINUTES;
                            } else if (cCharAt != 'S') {
                                v10Var = null;
                            } else {
                                v10Var = v10.SECONDS;
                            }
                            if (v10Var == null) {
                                throw new IllegalArgumentException("Unknown duration unit short name: " + str.charAt(i3));
                            }
                            if (v10Var2 == null) {
                            }
                            if (v10Var == v10.DAYS) {
                                if (i18 != 0) {
                                    jj1.h("");
                                    return 0L;
                                }
                                jE = aj2.e(j2, v10Var) * ((long) i4);
                            } else {
                                if (i18 == 0) {
                                    jj1.h("");
                                    return 0L;
                                }
                                jA = a(jE, aj2.e(j2, v10Var) * ((long) i4));
                                if (jA == q10.INVALID_RAW_VALUE) {
                                    jj1.h("");
                                    return 0L;
                                }
                                jE = jA;
                            }
                            i17 = i3 + 1;
                            v10Var2 = v10Var;
                            i16 = i19;
                            i = i6;
                            c = '-';
                            c2 = '+';
                        }
                        jj1.h("");
                        return 0L;
                    }
                }
                i3 = i17 + 1;
                i4 = i19;
                while (i3 < str.length()) {
                    i3++;
                }
                j = 0;
                while (true) {
                    if (i3 < str.length()) {
                        cCharAt5 = str.charAt(i3);
                        i5 = i17;
                        if ('0' > cCharAt5) {
                        }
                    } else {
                        i5 = i17;
                    }
                    i6 = i;
                    if (i3 == str.length()) {
                        if (cCharAt8 != '+') {
                            i7 = i19;
                        } else {
                            i7 = i19;
                        }
                        if (i3 == i5 + i7) {
                        }
                        j2 = j;
                        if (str.charAt(i3) == '.') {
                            i8 = i3 + 1;
                            iMin = Math.min(i3 + 7, str.length());
                            i10 = 0;
                            while (i9 < iMin) {
                                cCharAt4 = str.charAt(i9);
                                if ('0' <= cCharAt4) {
                                }
                                while (i11 < 6 - (i9 - i8)) {
                                    i10 = (i10 << 1) + (i10 << 3);
                                }
                                iMin2 = Math.min(i9 + 9, str.length());
                                i3 = i9;
                                i12 = 0;
                                while (i3 < iMin2) {
                                    cCharAt3 = str.charAt(i3);
                                    int i24 = iMin2;
                                    if ('0' <= cCharAt3) {
                                    }
                                    while (i13 < 9 - (i3 - i9)) {
                                        i12 = (i12 << 1) + (i12 << 3);
                                    }
                                    while (i3 < str.length()) {
                                        i3++;
                                    }
                                    if (i3 != i8) {
                                    }
                                    jj1.h("");
                                    return 0L;
                                }
                                while (i13 < 9 - (i3 - i9)) {
                                    i12 = (i12 << 1) + (i12 << 3);
                                }
                                while (i3 < str.length()) {
                                    i3++;
                                }
                                if (i3 != i8) {
                                }
                                jj1.h("");
                                return 0L;
                            }
                            while (i11 < 6 - (i9 - i8)) {
                                i10 = (i10 << 1) + (i10 << 3);
                            }
                            iMin2 = Math.min(i9 + 9, str.length());
                            i3 = i9;
                            i12 = 0;
                            while (i3 < iMin2) {
                                cCharAt3 = str.charAt(i3);
                                int i25 = iMin2;
                                if ('0' <= cCharAt3) {
                                }
                                while (i13 < 9 - (i3 - i9)) {
                                    i12 = (i12 << 1) + (i12 << 3);
                                }
                                while (i3 < str.length()) {
                                    i3++;
                                }
                                if (i3 != i8) {
                                }
                                jj1.h("");
                                return 0L;
                            }
                            while (i13 < 9 - (i3 - i9)) {
                                i12 = (i12 << 1) + (i12 << 3);
                            }
                            while (i3 < str.length()) {
                                i3++;
                            }
                            if (i3 != i8) {
                            }
                            jj1.h("");
                            return 0L;
                        }
                        cCharAt = str.charAt(i3);
                        if (cCharAt == 'D') {
                            v10Var = v10.DAYS;
                        } else if (cCharAt == 'H') {
                            v10Var = v10.HOURS;
                        } else if (cCharAt == 'M') {
                            v10Var = v10.MINUTES;
                        } else if (cCharAt != 'S') {
                            v10Var = null;
                        } else {
                            v10Var = v10.SECONDS;
                        }
                        if (v10Var == null) {
                            throw new IllegalArgumentException("Unknown duration unit short name: " + str.charAt(i3));
                        }
                        if (v10Var2 == null) {
                        }
                        if (v10Var == v10.DAYS) {
                            if (i18 != 0) {
                                jj1.h("");
                                return 0L;
                            }
                            jE = aj2.e(j2, v10Var) * ((long) i4);
                        } else {
                            if (i18 == 0) {
                                jj1.h("");
                                return 0L;
                            }
                            jA = a(jE, aj2.e(j2, v10Var) * ((long) i4));
                            if (jA == q10.INVALID_RAW_VALUE) {
                                jj1.h("");
                                return 0L;
                            }
                            jE = jA;
                        }
                        i17 = i3 + 1;
                        v10Var2 = v10Var;
                        i16 = i19;
                        i = i6;
                        c = '-';
                        c2 = '+';
                    }
                    jj1.h("");
                    return 0L;
                    j = (j << 3) + (j << i19) + ((long) i14);
                    i3++;
                    i17 = i5;
                    ku0Var = ku0Var;
                    i = i15;
                }
            } else {
                if (i18 != 0 || (i17 = i17 + 1) == str.length()) {
                    jj1.h("");
                    return 0L;
                }
                i18 = i16;
            }
        }
        int i26 = i;
        long jI = q10.i(e(jE, v10.MILLISECONDS), e(j3, v10.NANOSECONDS));
        if (i26 == 0) {
            return jI;
        }
        q10.Companion.getClass();
        return jI == q10.d ? jI : q10.k(jI);
    }

    public static final long e(long j, v10 v10Var) {
        v10Var.getClass();
        v10 v10Var2 = v10.NANOSECONDS;
        v10Var2.getClass();
        TimeUnit timeUnit = v10Var.a;
        TimeUnit timeUnit2 = v10Var2.a;
        long jConvert = timeUnit.convert(MAX_NANOS, timeUnit2);
        if ((-jConvert) <= j && j <= jConvert) {
            return c(timeUnit2.convert(j, timeUnit));
        }
        v10 v10Var3 = v10.MILLISECONDS;
        if (v10Var.compareTo(v10Var3) < 0) {
            v10Var3.getClass();
            return b(wm3.c(v10Var3.a.convert(j, timeUnit), -4611686018427387903L, 4611686018427387903L));
        }
        long jSignum = Long.signum(j);
        if (j < -9223372036854775807L) {
            j = -9223372036854775807L;
        }
        return b(aj2.e(Math.abs(j), v10Var) * jSignum);
    }
}
