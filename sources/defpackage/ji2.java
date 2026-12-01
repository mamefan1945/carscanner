package defpackage;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ji2 {
    public static final ji2 ASCENDING;
    public static final ji2 DESCENDING;
    public static final /* synthetic */ ji2[] a;

    static {
        ji2 ji2Var = new ji2("ASCENDING", 0);
        ASCENDING = ji2Var;
        ji2 ji2Var2 = new ji2("DESCENDING", 1);
        DESCENDING = ji2Var2;
        a = new ji2[]{ji2Var, ji2Var2};
    }

    public static ji2 valueOf(String str) {
        return (ji2) Enum.valueOf(ji2.class, str);
    }

    public static ji2[] values() {
        return (ji2[]) a.clone();
    }
}
