package defpackage;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zm1 {
    public static final zm1 PATH;
    public static final zm1 QUERY;
    public static final /* synthetic */ zm1[] a;

    static {
        zm1 zm1Var = new zm1("PATH", 0);
        PATH = zm1Var;
        zm1 zm1Var2 = new zm1("QUERY", 1);
        QUERY = zm1Var2;
        a = new zm1[]{zm1Var, zm1Var2};
    }

    public static zm1 valueOf(String str) {
        return (zm1) Enum.valueOf(zm1.class, str);
    }

    public static zm1[] values() {
        return (zm1[]) a.clone();
    }
}
