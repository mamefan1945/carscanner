package defpackage;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class tz1 {
    public static final tz1 BEGIN_DEFERRED;
    public static final tz1 BEGIN_EXCLUSIVE;
    public static final tz1 BEGIN_IMMEDIATE;
    public static final tz1 END;
    public static final tz1 ROLLBACK;
    public static final /* synthetic */ tz1[] a;

    static {
        tz1 tz1Var = new tz1("END", 0);
        END = tz1Var;
        tz1 tz1Var2 = new tz1("ROLLBACK", 1);
        ROLLBACK = tz1Var2;
        tz1 tz1Var3 = new tz1("BEGIN_EXCLUSIVE", 2);
        BEGIN_EXCLUSIVE = tz1Var3;
        tz1 tz1Var4 = new tz1("BEGIN_IMMEDIATE", 3);
        BEGIN_IMMEDIATE = tz1Var4;
        tz1 tz1Var5 = new tz1("BEGIN_DEFERRED", 4);
        BEGIN_DEFERRED = tz1Var5;
        a = new tz1[]{tz1Var, tz1Var2, tz1Var3, tz1Var4, tz1Var5};
    }

    public static tz1 valueOf(String str) {
        return (tz1) Enum.valueOf(tz1.class, str);
    }

    public static tz1[] values() {
        return (tz1[]) a.clone();
    }
}
