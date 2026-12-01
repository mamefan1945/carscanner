package defpackage;

import androidx.core.view.accessibility.d;
import java.util.Locale;
import java.util.concurrent.TimeUnit;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hu2 {
    public final im0 a;
    public boolean b;
    public long c;
    public long d;

    public hu2(im0 im0Var) {
        if (im0Var != null) {
            this.a = im0Var;
        } else {
            cs.h("ticker");
            throw null;
        }
    }

    public final void a() {
        if (this.b) {
            my1.k("This stopwatch is already running.");
        } else {
            this.b = true;
            this.d = this.a.x();
        }
    }

    public final String toString() {
        TimeUnit timeUnit;
        String str;
        long jX = this.b ? (this.a.x() - this.d) + this.c : this.c;
        long j = jX / 86400000000000L;
        TimeUnit timeUnit2 = TimeUnit.NANOSECONDS;
        if (j > 0) {
            timeUnit = TimeUnit.DAYS;
        } else if (jX / 3600000000000L > 0) {
            timeUnit = TimeUnit.HOURS;
        } else if (jX / 60000000000L > 0) {
            timeUnit = TimeUnit.MINUTES;
        } else if (jX / 1000000000 > 0) {
            timeUnit = TimeUnit.SECONDS;
        } else if (jX / 1000000 > 0) {
            timeUnit = TimeUnit.MILLISECONDS;
        } else {
            timeUnit = jX / 1000 > 0 ? TimeUnit.MICROSECONDS : timeUnit2;
        }
        String str2 = String.format(Locale.ROOT, "%.4g", Double.valueOf(jX / timeUnit2.convert(1L, timeUnit)));
        switch (yt2.a[timeUnit.ordinal()]) {
            case 1:
                str = "ns";
                break;
            case 2:
                str = "μs";
                break;
            case 3:
                str = d.MATH_TAG_STRING_LITERAL;
                break;
            case 4:
                str = "s";
                break;
            case 5:
                str = "min";
                break;
            case 6:
                str = "h";
                break;
            case 7:
                str = "d";
                break;
            default:
                throw new AssertionError();
        }
        return b2.q(str2, " ", str);
    }
}
