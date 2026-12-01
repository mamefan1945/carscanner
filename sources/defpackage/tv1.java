package defpackage;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class tv1 {
    public static final tv1 CLEARED;
    public static final tv1 COMPLETE;
    public static final tv1 FAILED;
    public static final tv1 PENDING;
    public static final tv1 RUNNING;
    public static final tv1 WAITING_FOR_SIZE;
    public static final /* synthetic */ tv1[] a;

    static {
        tv1 tv1Var = new tv1("PENDING", 0);
        PENDING = tv1Var;
        tv1 tv1Var2 = new tv1("RUNNING", 1);
        RUNNING = tv1Var2;
        tv1 tv1Var3 = new tv1("WAITING_FOR_SIZE", 2);
        WAITING_FOR_SIZE = tv1Var3;
        tv1 tv1Var4 = new tv1("COMPLETE", 3);
        COMPLETE = tv1Var4;
        tv1 tv1Var5 = new tv1("FAILED", 4);
        FAILED = tv1Var5;
        tv1 tv1Var6 = new tv1("CLEARED", 5);
        CLEARED = tv1Var6;
        a = new tv1[]{tv1Var, tv1Var2, tv1Var3, tv1Var4, tv1Var5, tv1Var6};
    }

    public static tv1 valueOf(String str) {
        return (tv1) Enum.valueOf(tv1.class, str);
    }

    public static tv1[] values() {
        return (tv1[]) a.clone();
    }
}
