package defpackage;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class v11 {
    public static final v11 FINISHED;
    public static final v11 MOVING;
    public static final v11 SETUP;
    public static final v11 UNDEFINED;
    public static final /* synthetic */ v11[] a;

    static {
        v11 v11Var = new v11("UNDEFINED", 0);
        UNDEFINED = v11Var;
        v11 v11Var2 = new v11("SETUP", 1);
        SETUP = v11Var2;
        v11 v11Var3 = new v11("MOVING", 2);
        MOVING = v11Var3;
        v11 v11Var4 = new v11("FINISHED", 3);
        FINISHED = v11Var4;
        a = new v11[]{v11Var, v11Var2, v11Var3, v11Var4};
    }

    public static v11 valueOf(String str) {
        return (v11) Enum.valueOf(v11.class, str);
    }

    public static v11[] values() {
        return (v11[]) a.clone();
    }
}
