package defpackage;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class qt {
    public static final qt COROUTINE_SUSPENDED;
    public static final qt RESUMED;
    public static final qt UNDECIDED;
    public static final /* synthetic */ qt[] a;

    static {
        qt qtVar = new qt("COROUTINE_SUSPENDED", 0);
        COROUTINE_SUSPENDED = qtVar;
        qt qtVar2 = new qt("UNDECIDED", 1);
        UNDECIDED = qtVar2;
        qt qtVar3 = new qt("RESUMED", 2);
        RESUMED = qtVar3;
        a = new qt[]{qtVar, qtVar2, qtVar3};
    }

    public static qt valueOf(String str) {
        return (qt) Enum.valueOf(qt.class, str);
    }

    public static qt[] values() {
        return (qt[]) a.clone();
    }
}
