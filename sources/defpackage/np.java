package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class np {
    public static final lp a = new lp();
    public static final mp b = new mp(-1);
    public static final mp c = new mp(1);

    public np a(cv cvVar, cv cvVar2) {
        int iCompareTo = cvVar.compareTo(cvVar2);
        if (iCompareTo < 0) {
            return b;
        }
        return iCompareTo > 0 ? c : a;
    }

    public int b() {
        return 0;
    }
}
