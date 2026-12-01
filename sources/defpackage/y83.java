package defpackage;

import java.util.logging.Logger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class y83 {
    public static final Logger b = Logger.getLogger(y83.class.getName());
    public static final boolean c = pd3.e;
    public static final /* synthetic */ int zzb = 0;
    public qw2 a;

    public static int a(long j) {
        return (640 - (Long.numberOfLeadingZeros(j) * 9)) >>> 6;
    }

    public static int b(String str) {
        int length;
        try {
            length = rd3.c(str);
        } catch (qd3 unused) {
            length = str.getBytes(eb3.a).length;
        }
        return c(length) + length;
    }

    public static int c(int i) {
        return (352 - (Integer.numberOfLeadingZeros(i) * 9)) >>> 6;
    }
}
