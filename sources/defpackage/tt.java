package defpackage;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class tt {
    public static final tt ATOMIC;
    public static final tt DEFAULT;
    public static final tt LAZY;
    public static final tt UNDISPATCHED;
    public static final /* synthetic */ tt[] a;

    static {
        tt ttVar = new tt("DEFAULT", 0);
        DEFAULT = ttVar;
        tt ttVar2 = new tt("LAZY", 1);
        LAZY = ttVar2;
        tt ttVar3 = new tt("ATOMIC", 2);
        ATOMIC = ttVar3;
        tt ttVar4 = new tt("UNDISPATCHED", 3);
        UNDISPATCHED = ttVar4;
        a = new tt[]{ttVar, ttVar2, ttVar3, ttVar4};
    }

    public static tt valueOf(String str) {
        return (tt) Enum.valueOf(tt.class, str);
    }

    public static tt[] values() {
        return (tt[]) a.clone();
    }
}
