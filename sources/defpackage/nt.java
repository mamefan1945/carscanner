package defpackage;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class nt {
    public static final nt BLOCKING;
    public static final nt CPU_ACQUIRED;
    public static final nt DORMANT;
    public static final nt PARKING;
    public static final nt TERMINATED;
    public static final /* synthetic */ nt[] a;

    static {
        nt ntVar = new nt("CPU_ACQUIRED", 0);
        CPU_ACQUIRED = ntVar;
        nt ntVar2 = new nt("BLOCKING", 1);
        BLOCKING = ntVar2;
        nt ntVar3 = new nt("PARKING", 2);
        PARKING = ntVar3;
        nt ntVar4 = new nt("DORMANT", 3);
        DORMANT = ntVar4;
        nt ntVar5 = new nt("TERMINATED", 4);
        TERMINATED = ntVar5;
        a = new nt[]{ntVar, ntVar2, ntVar3, ntVar4, ntVar5};
    }

    public static nt valueOf(String str) {
        return (nt) Enum.valueOf(nt.class, str);
    }

    public static nt[] values() {
        return (nt[]) a.clone();
    }
}
