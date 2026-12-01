package defpackage;

import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class rl0 {
    public static final int NANOS_PER_SECOND = 1000000000;
    public static final int[] a = {1, 10, 100, 1000, 10000, 100000, t10.NANOS_IN_MILLIS, 10000000, 100000000, NANOS_PER_SECOND};
    public static final int[] b = {1, 2, 4, 5, 7, 8, 10, 11, 13, 14};
    public static final int[] c = {3, 6};
    public static final int[] d = {1, 2, 4, 5, 7, 8};

    public static final void a(StringBuilder sb, StringBuilder sb2, int i) {
        if (i < 10) {
            sb.append('0');
        }
        sb2.append(i);
    }

    public static final g9 b(String str, String str2, int i, Function1 function1) {
        char cCharAt = str.charAt(i);
        if (((Boolean) function1.invoke(Character.valueOf(cCharAt))).booleanValue()) {
            return null;
        }
        return c(str, "Expected " + str2 + ", but got '" + cCharAt + "' at position " + i);
    }

    public static final g9 c(String str, String str2) {
        StringBuilder sbU = b2.u(str2, " when parsing an Instant from \"");
        sbU.append(e(64, str));
        sbU.append('\"');
        return new g9((Object) sbU.toString(), (Object) str, (byte) 13);
    }

    public static final int d(int i, String str) {
        return (str.charAt(i + 1) - '0') + ((str.charAt(i) - '0') * 10);
    }

    public static final String e(int i, String str) {
        if (str.length() <= i) {
            return str.toString();
        }
        return str.subSequence(0, i).toString() + "...";
    }
}
