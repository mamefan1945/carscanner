package defpackage;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class yw0 {
    public static final yw0 DAY;
    public static final yw0 YEAR;
    public static final /* synthetic */ yw0[] a;

    static {
        yw0 yw0Var = new yw0("DAY", 0);
        DAY = yw0Var;
        yw0 yw0Var2 = new yw0("YEAR", 1);
        YEAR = yw0Var2;
        a = new yw0[]{yw0Var, yw0Var2};
    }

    public static yw0 valueOf(String str) {
        return (yw0) Enum.valueOf(yw0.class, str);
    }

    public static yw0[] values() {
        return (yw0[]) a.clone();
    }
}
