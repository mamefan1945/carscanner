package defpackage;

import androidx.core.view.accessibility.d;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class q10 implements Comparable {
    public final long a;
    public static final p10 Companion = new p10();
    public static final long b = t10.b(4611686018427387903L);
    public static final long c = t10.b(-4611686018427387903L);
    public static final long INVALID_RAW_VALUE = 9223372036854759646L;
    public static final long d = INVALID_RAW_VALUE;

    public static final long b(long j, long j2) {
        long j3 = j2 / 1000000;
        long jA = t10.a(j, j3);
        if (-4611686018426L > jA || jA >= 4611686018427L) {
            return t10.b(jA);
        }
        return t10.c((jA * 1000000) + (j2 - (j3 * 1000000)));
    }

    public static final void e(StringBuilder sb, int i, int i2, int i3, String str, boolean z) {
        CharSequence charSequenceSubSequence;
        sb.append(i);
        if (i2 != 0) {
            sb.append('.');
            String strValueOf = String.valueOf(i2);
            strValueOf.getClass();
            if (i3 < 0) {
                jj1.h(b2.k(i3, "Desired length ", " is less than zero."));
                return;
            }
            if (i3 <= strValueOf.length()) {
                charSequenceSubSequence = strValueOf.subSequence(0, strValueOf.length());
            } else {
                StringBuilder sb2 = new StringBuilder(i3);
                int length = i3 - strValueOf.length();
                int i4 = 1;
                if (1 <= length) {
                    while (true) {
                        sb2.append('0');
                        if (i4 == length) {
                            break;
                        } else {
                            i4++;
                        }
                    }
                }
                sb2.append((CharSequence) strValueOf);
                charSequenceSubSequence = sb2;
            }
            String string = charSequenceSubSequence.toString();
            int i5 = -1;
            int length2 = string.length() - 1;
            if (length2 >= 0) {
                while (true) {
                    int i6 = length2 - 1;
                    if (string.charAt(length2) != '0') {
                        i5 = length2;
                        break;
                    } else if (i6 < 0) {
                        break;
                    } else {
                        length2 = i6;
                    }
                }
            }
            int i7 = i5 + 1;
            if (z || i7 >= 3) {
                sb.append((CharSequence) string, 0, ((i5 + 3) / 3) * 3);
            } else {
                sb.append((CharSequence) string, 0, i7);
            }
        }
        sb.append(str);
    }

    public static final int g(long j) {
        if (h(j)) {
            return 0;
        }
        return (int) ((((int) j) & 1) == 1 ? ((j >> 1) % 1000) * 1000000 : (j >> 1) % 1000000000);
    }

    public static final boolean h(long j) {
        return j == b || j == c;
    }

    public static final long i(long j, long j2) {
        int i = ((int) j) & 1;
        if (i != (((int) j2) & 1)) {
            return i == 1 ? b(j >> 1, j2 >> 1) : b(j2 >> 1, j >> 1);
        }
        if (i == 0) {
            long j3 = (j >> 1) + (j2 >> 1);
            return (-4611686018426999999L > j3 || j3 >= 4611686018427000000L) ? t10.b(j3 / 1000000) : t10.c(j3);
        }
        long jA = t10.a(j >> 1, j2 >> 1);
        if (jA == INVALID_RAW_VALUE) {
            jj1.h("Summing infinite durations of different signs yields an undefined result.");
            return 0L;
        }
        if (jA == 4611686018427387903L || jA == -4611686018427387903L) {
            return t10.b(jA);
        }
        return (-4611686018426L > jA || jA >= 4611686018427L) ? t10.b(wm3.c(jA, -4611686018427387903L, 4611686018427387903L)) : t10.c(jA * 1000000);
    }

    public static final long j(long j, v10 v10Var) {
        v10Var.getClass();
        if (j == b) {
            return hu0.MAX_VALUE;
        }
        if (j == c) {
            return Long.MIN_VALUE;
        }
        long j2 = j >> 1;
        v10 v10Var2 = (((int) j) & 1) == 0 ? v10.NANOSECONDS : v10.MILLISECONDS;
        v10Var2.getClass();
        return v10Var.a.convert(j2, v10Var2.a);
    }

    public static final long k(long j) {
        long j2 = ((-(j >> 1)) << 1) + ((long) (((int) j) & 1));
        Companion.getClass();
        int i = r10.a;
        return j2;
    }

    @Override // java.lang.Comparable
    public final int compareTo(Object obj) {
        long j = ((q10) obj).a;
        long j2 = this.a;
        long j3 = j2 ^ j;
        if (j3 >= 0 && (((int) j3) & 1) != 0) {
            int i = (((int) j2) & 1) - (((int) j) & 1);
            return j2 < 0 ? -i : i;
        }
        if (j2 < j) {
            return -1;
        }
        return j2 == j ? 0 : 1;
    }

    public final boolean equals(Object obj) {
        if (obj instanceof q10) {
            return this.a == ((q10) obj).a;
        }
        return false;
    }

    public final int hashCode() {
        long j = this.a;
        return (int) (j ^ (j >>> 32));
    }

    public final String toString() {
        long jK = this.a;
        if (jK == 0) {
            return "0s";
        }
        if (jK == b) {
            return "Infinity";
        }
        if (jK == c) {
            return "-Infinity";
        }
        int i = 0;
        boolean z = jK < 0;
        StringBuilder sb = new StringBuilder();
        if (z) {
            sb.append('-');
        }
        if (jK < 0) {
            jK = k(jK);
        }
        long j = j(jK, v10.DAYS);
        int iJ = h(jK) ? 0 : (int) (j(jK, v10.HOURS) % 24);
        int iJ2 = h(jK) ? 0 : (int) (j(jK, v10.MINUTES) % 60);
        int iJ3 = h(jK) ? 0 : (int) (j(jK, v10.SECONDS) % 60);
        int iG = g(jK);
        boolean z2 = j != 0;
        boolean z3 = iJ != 0;
        boolean z4 = iJ2 != 0;
        boolean z5 = (iJ3 == 0 && iG == 0) ? false : true;
        if (z2) {
            sb.append(j);
            sb.append('d');
            i = 1;
        }
        if (z3 || (z2 && (z4 || z5))) {
            int i2 = i + 1;
            if (i > 0) {
                sb.append(' ');
            }
            sb.append(iJ);
            sb.append('h');
            i = i2;
        }
        if (z4 || (z5 && (z3 || z2))) {
            int i3 = i + 1;
            if (i > 0) {
                sb.append(' ');
            }
            sb.append(iJ2);
            sb.append('m');
            i = i3;
        }
        if (z5) {
            int i4 = i + 1;
            if (i > 0) {
                sb.append(' ');
            }
            if (iJ3 != 0 || z2 || z3 || z4) {
                e(sb, iJ3, iG, 9, "s", false);
            } else if (iG >= 1000000) {
                e(sb, iG / t10.NANOS_IN_MILLIS, iG % t10.NANOS_IN_MILLIS, 6, d.MATH_TAG_STRING_LITERAL, false);
            } else if (iG >= 1000) {
                e(sb, iG / 1000, iG % 1000, 3, "us", false);
            } else {
                sb.append(iG);
                sb.append("ns");
            }
            i = i4;
        }
        if (z && i > 1) {
            sb.insert(1, '(').append(')');
        }
        return sb.toString();
    }
}
