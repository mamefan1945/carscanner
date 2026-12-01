package defpackage;

import java.util.concurrent.TimeUnit;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class f12 {
    public static final boolean BlockingContext = true;
    public static final int CORE_POOL_SIZE;
    public static final String DEFAULT_SCHEDULER_NAME;
    public static final long IDLE_WORKER_KEEP_ALIVE_NS;
    public static final int MAX_POOL_SIZE;
    public static final boolean NonBlockingContext = false;
    public static final long WORK_STEALING_TIME_RESOLUTION_NS;
    public static yq1 schedulerTimeSource;

    static {
        String property;
        int i = o02.a;
        try {
            property = System.getProperty("kotlinx.coroutines.scheduler.default.name");
        } catch (SecurityException unused) {
            property = null;
        }
        if (property == null) {
            property = "DefaultDispatcher";
        }
        DEFAULT_SCHEDULER_NAME = property;
        WORK_STEALING_TIME_RESOLUTION_NS = pw2.m("kotlinx.coroutines.scheduler.resolution.ns", 100000L, 1L, hu0.MAX_VALUE);
        int i2 = o02.a;
        if (i2 < 2) {
            i2 = 2;
        }
        CORE_POOL_SIZE = pw2.n(i2, 8, "kotlinx.coroutines.scheduler.core.pool.size");
        MAX_POOL_SIZE = pw2.n(ot.MAX_SUPPORTED_POOL_SIZE, 4, "kotlinx.coroutines.scheduler.max.pool.size");
        IDLE_WORKER_KEEP_ALIVE_NS = TimeUnit.SECONDS.toNanos(pw2.m("kotlinx.coroutines.scheduler.keep.alive.sec", 60L, 1L, hu0.MAX_VALUE));
        schedulerTimeSource = p21.INSTANCE;
    }
}
