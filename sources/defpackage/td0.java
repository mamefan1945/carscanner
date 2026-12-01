package defpackage;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class td0 {
    public static final td0 DETECT_FRAGMENT_REUSE;
    public static final td0 DETECT_FRAGMENT_TAG_USAGE;
    public static final td0 DETECT_RETAIN_INSTANCE_USAGE;
    public static final td0 DETECT_SET_USER_VISIBLE_HINT;
    public static final td0 DETECT_TARGET_FRAGMENT_USAGE;
    public static final td0 DETECT_WRONG_FRAGMENT_CONTAINER;
    public static final td0 DETECT_WRONG_NESTED_HIERARCHY;
    public static final td0 PENALTY_DEATH;
    public static final td0 PENALTY_LOG;
    public static final /* synthetic */ td0[] a;

    static {
        td0 td0Var = new td0("PENALTY_LOG", 0);
        PENALTY_LOG = td0Var;
        td0 td0Var2 = new td0("PENALTY_DEATH", 1);
        PENALTY_DEATH = td0Var2;
        td0 td0Var3 = new td0("DETECT_FRAGMENT_REUSE", 2);
        DETECT_FRAGMENT_REUSE = td0Var3;
        td0 td0Var4 = new td0("DETECT_FRAGMENT_TAG_USAGE", 3);
        DETECT_FRAGMENT_TAG_USAGE = td0Var4;
        td0 td0Var5 = new td0("DETECT_WRONG_NESTED_HIERARCHY", 4);
        DETECT_WRONG_NESTED_HIERARCHY = td0Var5;
        td0 td0Var6 = new td0("DETECT_RETAIN_INSTANCE_USAGE", 5);
        DETECT_RETAIN_INSTANCE_USAGE = td0Var6;
        td0 td0Var7 = new td0("DETECT_SET_USER_VISIBLE_HINT", 6);
        DETECT_SET_USER_VISIBLE_HINT = td0Var7;
        td0 td0Var8 = new td0("DETECT_TARGET_FRAGMENT_USAGE", 7);
        DETECT_TARGET_FRAGMENT_USAGE = td0Var8;
        td0 td0Var9 = new td0("DETECT_WRONG_FRAGMENT_CONTAINER", 8);
        DETECT_WRONG_FRAGMENT_CONTAINER = td0Var9;
        a = new td0[]{td0Var, td0Var2, td0Var3, td0Var4, td0Var5, td0Var6, td0Var7, td0Var8, td0Var9};
    }

    public static td0 valueOf(String str) {
        return (td0) Enum.valueOf(td0.class, str);
    }

    public static td0[] values() {
        return (td0[]) a.clone();
    }
}
