package defpackage;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class mw {
    public static final mw DECODE_DATA;
    public static final mw INITIALIZE;
    public static final mw SWITCH_TO_SOURCE_SERVICE;
    public static final /* synthetic */ mw[] a;

    static {
        mw mwVar = new mw("INITIALIZE", 0);
        INITIALIZE = mwVar;
        mw mwVar2 = new mw("SWITCH_TO_SOURCE_SERVICE", 1);
        SWITCH_TO_SOURCE_SERVICE = mwVar2;
        mw mwVar3 = new mw("DECODE_DATA", 2);
        DECODE_DATA = mwVar3;
        a = new mw[]{mwVar, mwVar2, mwVar3};
    }

    public static mw valueOf(String str) {
        return (mw) Enum.valueOf(mw.class, str);
    }

    public static mw[] values() {
        return (mw[]) a.clone();
    }
}
