package defpackage;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class tw1 {
    public static final tw1 ADDING;
    public static final tw1 NONE;
    public static final tw1 REMOVING;
    public static final /* synthetic */ tw1[] a;

    static {
        tw1 tw1Var = new tw1("NONE", 0);
        NONE = tw1Var;
        tw1 tw1Var2 = new tw1("ADDING", 1);
        ADDING = tw1Var2;
        tw1 tw1Var3 = new tw1("REMOVING", 2);
        REMOVING = tw1Var3;
        a = new tw1[]{tw1Var, tw1Var2, tw1Var3};
    }

    public static tw1 valueOf(String str) {
        return (tw1) Enum.valueOf(tw1.class, str);
    }

    public static tw1[] values() {
        return (tw1[]) a.clone();
    }
}
