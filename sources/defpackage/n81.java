package defpackage;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class n81 {
    public static final n81 ADD;
    public static final n81 NO_OP;
    public static final n81 REMOVE;
    public static final /* synthetic */ n81[] a;

    static {
        n81 n81Var = new n81("NO_OP", 0);
        NO_OP = n81Var;
        n81 n81Var2 = new n81("ADD", 1);
        ADD = n81Var2;
        n81 n81Var3 = new n81("REMOVE", 2);
        REMOVE = n81Var3;
        a = new n81[]{n81Var, n81Var2, n81Var3};
    }

    public static n81 valueOf(String str) {
        return (n81) Enum.valueOf(n81.class, str);
    }

    public static n81[] values() {
        return (n81[]) a.clone();
    }
}
