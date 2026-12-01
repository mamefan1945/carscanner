package androidx.work;

import defpackage.g60;
import java.util.concurrent.Executor;
import kotlin.enums.EnumEntries;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class DirectExecutor implements Executor {
    public static final DirectExecutor INSTANCE;
    public static final /* synthetic */ DirectExecutor[] a;
    public static final /* synthetic */ g60 b;

    static {
        DirectExecutor directExecutor = new DirectExecutor("INSTANCE", 0);
        INSTANCE = directExecutor;
        DirectExecutor[] directExecutorArr = {directExecutor};
        a = directExecutorArr;
        b = new g60(directExecutorArr);
    }

    public static EnumEntries<DirectExecutor> getEntries() {
        return b;
    }

    public static DirectExecutor valueOf(String str) {
        return (DirectExecutor) Enum.valueOf(DirectExecutor.class, str);
    }

    public static DirectExecutor[] values() {
        return (DirectExecutor[]) a.clone();
    }

    @Override // java.util.concurrent.Executor
    public void execute(Runnable runnable) {
        runnable.getClass();
        runnable.run();
    }

    @Override // java.lang.Enum
    public final String toString() {
        return "DirectExecutor";
    }
}
