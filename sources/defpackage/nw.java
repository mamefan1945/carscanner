package defpackage;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class nw {
    public static final nw DATA_CACHE;
    public static final nw ENCODE;
    public static final nw FINISHED;
    public static final nw INITIALIZE;
    public static final nw RESOURCE_CACHE;
    public static final nw SOURCE;
    public static final /* synthetic */ nw[] a;

    static {
        nw nwVar = new nw("INITIALIZE", 0);
        INITIALIZE = nwVar;
        nw nwVar2 = new nw("RESOURCE_CACHE", 1);
        RESOURCE_CACHE = nwVar2;
        nw nwVar3 = new nw("DATA_CACHE", 2);
        DATA_CACHE = nwVar3;
        nw nwVar4 = new nw("SOURCE", 3);
        SOURCE = nwVar4;
        nw nwVar5 = new nw("ENCODE", 4);
        ENCODE = nwVar5;
        nw nwVar6 = new nw("FINISHED", 5);
        FINISHED = nwVar6;
        a = new nw[]{nwVar, nwVar2, nwVar3, nwVar4, nwVar5, nwVar6};
    }

    public static nw valueOf(String str) {
        return (nw) Enum.valueOf(nw.class, str);
    }

    public static nw[] values() {
        return (nw[]) a.clone();
    }
}
