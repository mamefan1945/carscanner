package defpackage;

import java.util.concurrent.Executor;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ka3 implements Executor {
    public static final /* synthetic */ ka3[] a;
    public static final ka3 zza;

    static {
        ka3 ka3Var = new ka3("INSTANCE", 0);
        zza = ka3Var;
        a = new ka3[]{ka3Var};
    }

    public static ka3[] values() {
        return (ka3[]) a.clone();
    }

    @Override // java.util.concurrent.Executor
    public final void execute(Runnable runnable) {
        runnable.run();
    }

    @Override // java.lang.Enum
    public final String toString() {
        return "MoreExecutors.directExecutor()";
    }
}
