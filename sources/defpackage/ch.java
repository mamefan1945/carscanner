package defpackage;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class ch {
    public static final ch DROP_LATEST;
    public static final ch DROP_OLDEST;
    public static final ch SUSPEND;
    public static final /* synthetic */ ch[] a;

    static {
        ch chVar = new ch("SUSPEND", 0);
        SUSPEND = chVar;
        ch chVar2 = new ch("DROP_OLDEST", 1);
        DROP_OLDEST = chVar2;
        ch chVar3 = new ch("DROP_LATEST", 2);
        DROP_LATEST = chVar3;
        a = new ch[]{chVar, chVar2, chVar3};
    }

    public static ch valueOf(String str) {
        return (ch) Enum.valueOf(ch.class, str);
    }

    public static ch[] values() {
        return (ch[]) a.clone();
    }
}
