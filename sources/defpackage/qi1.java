package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class qi1 {
    public static final pi1 Default = new pi1();
    public static final b0 a;

    static {
        ((bn0) hb1.IMPLEMENTATIONS).getClass();
        Integer num = an0.sdkVersion;
        a = (num == null || num.intValue() >= 34) ? new kb1() : new v80();
    }
}
