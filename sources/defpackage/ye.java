package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract /* synthetic */ class ye {
    public static final /* synthetic */ int[] a;

    static {
        int[] iArr = new int[cf.values().length];
        a = iArr;
        try {
            iArr[cf.NONE.ordinal()] = 1;
        } catch (NoSuchFieldError unused) {
        }
        try {
            a[cf.LEFT.ordinal()] = 2;
        } catch (NoSuchFieldError unused2) {
        }
        try {
            a[cf.RIGHT.ordinal()] = 3;
        } catch (NoSuchFieldError unused3) {
        }
        try {
            a[cf.BOTH.ordinal()] = 4;
        } catch (NoSuchFieldError unused4) {
        }
    }
}
