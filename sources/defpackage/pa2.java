package defpackage;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class pa2 {
    public static final pa2 LOG;
    public static final pa2 QUIET;
    public static final pa2 STRICT;
    public static final /* synthetic */ pa2[] a;

    static {
        pa2 pa2Var = new pa2("STRICT", 0);
        STRICT = pa2Var;
        pa2 pa2Var2 = new pa2("LOG", 1);
        LOG = pa2Var2;
        pa2 pa2Var3 = new pa2("QUIET", 2);
        QUIET = pa2Var3;
        a = new pa2[]{pa2Var, pa2Var2, pa2Var3};
    }

    public static pa2 valueOf(String str) {
        return (pa2) Enum.valueOf(pa2.class, str);
    }

    public static pa2[] values() {
        return (pa2[]) a.clone();
    }
}
