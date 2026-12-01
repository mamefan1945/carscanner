package defpackage;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class dr0 {
    public static final dr0 NONE;
    public static final dr0 PUBLICATION;
    public static final dr0 SYNCHRONIZED;
    public static final /* synthetic */ dr0[] a;

    static {
        dr0 dr0Var = new dr0("SYNCHRONIZED", 0);
        SYNCHRONIZED = dr0Var;
        dr0 dr0Var2 = new dr0("PUBLICATION", 1);
        PUBLICATION = dr0Var2;
        dr0 dr0Var3 = new dr0("NONE", 2);
        NONE = dr0Var3;
        a = new dr0[]{dr0Var, dr0Var2, dr0Var3};
    }

    public static dr0 valueOf(String str) {
        return (dr0) Enum.valueOf(dr0.class, str);
    }

    public static dr0[] values() {
        return (dr0[]) a.clone();
    }
}
