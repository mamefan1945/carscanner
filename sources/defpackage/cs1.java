package defpackage;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class cs1 {
    public static final cs1 HIDDEN;
    public static final cs1 HIDING;
    public static final cs1 SHOWING;
    public static final cs1 SHOWN;
    public static final /* synthetic */ cs1[] a;

    static {
        cs1 cs1Var = new cs1("HIDING", 0);
        HIDING = cs1Var;
        cs1 cs1Var2 = new cs1("HIDDEN", 1);
        HIDDEN = cs1Var2;
        cs1 cs1Var3 = new cs1("SHOWING", 2);
        SHOWING = cs1Var3;
        cs1 cs1Var4 = new cs1("SHOWN", 3);
        SHOWN = cs1Var4;
        a = new cs1[]{cs1Var, cs1Var2, cs1Var3, cs1Var4};
    }

    public static cs1 valueOf(String str) {
        return (cs1) Enum.valueOf(cs1.class, str);
    }

    public static cs1[] values() {
        return (cs1[]) a.clone();
    }
}
