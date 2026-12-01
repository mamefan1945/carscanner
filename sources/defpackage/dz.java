package defpackage;

import java.util.concurrent.Executor;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class dz implements Executor {
    public static final dz INSTANCE;
    public static final /* synthetic */ dz[] a;

    static {
        dz dzVar = new dz("INSTANCE", 0);
        INSTANCE = dzVar;
        a = new dz[]{dzVar};
    }

    public static dz valueOf(String str) {
        return (dz) Enum.valueOf(dz.class, str);
    }

    public static dz[] values() {
        return (dz[]) a.clone();
    }

    @Override // java.util.concurrent.Executor
    public final void execute(Runnable runnable) {
        runnable.run();
    }

    @Override // java.lang.Enum
    public final String toString() {
        return "DirectExecutor";
    }
}
