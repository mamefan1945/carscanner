package defpackage;

import androidx.core.view.accessibility.d;
import java.text.SimpleDateFormat;
import java.util.Locale;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class b93 {
    public static final SimpleDateFormat a;
    public static final StringBuilder b;

    static {
        Locale locale = Locale.ROOT;
        a = new SimpleDateFormat("MM-dd HH:mm:ss.SSS", locale);
        new SimpleDateFormat("MM-dd HH:mm:ss", locale);
        b = new StringBuilder(33);
    }

    public static void a(long j, StringBuilder sb) {
        if (j == 0) {
            sb.append("0s");
            return;
        }
        sb.ensureCapacity(sb.length() + 27);
        boolean z = false;
        if (j < 0) {
            sb.append("-");
            if (j != Long.MIN_VALUE) {
                j = -j;
            } else {
                j = hu0.MAX_VALUE;
                z = true;
            }
        }
        if (j >= t10.MILLIS_IN_DAY) {
            sb.append(j / t10.MILLIS_IN_DAY);
            sb.append("d");
            j %= t10.MILLIS_IN_DAY;
        }
        if (true == z) {
            j = 25975808;
        }
        if (j >= t10.MILLIS_IN_HOUR) {
            sb.append(j / t10.MILLIS_IN_HOUR);
            sb.append("h");
            j %= t10.MILLIS_IN_HOUR;
        }
        if (j >= t10.MILLIS_IN_MINUTE) {
            sb.append(j / t10.MILLIS_IN_MINUTE);
            sb.append("m");
            j %= t10.MILLIS_IN_MINUTE;
        }
        if (j >= 1000) {
            sb.append(j / 1000);
            sb.append("s");
            j %= 1000;
        }
        if (j > 0) {
            sb.append(j);
            sb.append(d.MATH_TAG_STRING_LITERAL);
        }
    }
}
