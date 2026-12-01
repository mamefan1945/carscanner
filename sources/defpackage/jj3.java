package defpackage;

import java.util.logging.Logger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class jj3 {
    public static final Logger b = Logger.getLogger(jj3.class.getName());
    public static final boolean c = il3.e;
    public static final /* synthetic */ int zzf = 0;
    public qw2 a;

    public static int a(String str) {
        int length;
        try {
            length = kl3.b(str);
        } catch (jl3 unused) {
            length = str.getBytes(zj3.a).length;
        }
        return b(length) + length;
    }

    public static int b(int i) {
        return (352 - (Integer.numberOfLeadingZeros(i) * 9)) >>> 6;
    }

    public static int c(long j) {
        return (640 - (Long.numberOfLeadingZeros(j) * 9)) >>> 6;
    }
}
