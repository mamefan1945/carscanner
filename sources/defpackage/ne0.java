package defpackage;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ne0 {
    public static final ne0 ON_CONFIGURE;
    public static final ne0 ON_CREATE;
    public static final ne0 ON_DOWNGRADE;
    public static final ne0 ON_OPEN;
    public static final ne0 ON_UPGRADE;
    public static final /* synthetic */ ne0[] a;

    static {
        ne0 ne0Var = new ne0("ON_CONFIGURE", 0);
        ON_CONFIGURE = ne0Var;
        ne0 ne0Var2 = new ne0("ON_CREATE", 1);
        ON_CREATE = ne0Var2;
        ne0 ne0Var3 = new ne0("ON_UPGRADE", 2);
        ON_UPGRADE = ne0Var3;
        ne0 ne0Var4 = new ne0("ON_DOWNGRADE", 3);
        ON_DOWNGRADE = ne0Var4;
        ne0 ne0Var5 = new ne0("ON_OPEN", 4);
        ON_OPEN = ne0Var5;
        a = new ne0[]{ne0Var, ne0Var2, ne0Var3, ne0Var4, ne0Var5};
    }

    public static ne0 valueOf(String str) {
        return (ne0) Enum.valueOf(ne0.class, str);
    }

    public static ne0[] values() {
        return (ne0[]) a.clone();
    }
}
