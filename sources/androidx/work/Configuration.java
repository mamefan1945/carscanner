package androidx.work;

import android.os.Build;
import androidx.core.util.Consumer;
import androidx.work.multiprocess.RemoteWorkManager;
import defpackage.at;
import defpackage.ex;
import defpackage.f70;
import defpackage.jj1;
import defpackage.rc;
import defpackage.tz;
import defpackage.uz;
import defpackage.x61;
import defpackage.y23;
import java.util.concurrent.Executor;
import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.e;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Configuration {
    public static final Companion Companion = new Companion(0);
    public static final int MIN_SCHEDULER_LIMIT = 20;
    public final Executor a;
    public final CoroutineContext b;
    public final Executor c;
    public final Clock d;
    public final WorkerFactory e;
    public final InputMergerFactory f;
    public final RunnableScheduler g;
    public final Consumer h;
    public final Consumer i;
    public final Consumer j;
    public final Consumer k;
    public final String l;
    public final long m;
    public final int n;
    public final int o;
    public final int p;
    public final int q;
    public final int r;
    public final boolean s;
    public final boolean t;
    public final Tracer u;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface Provider {
        Configuration a();
    }

    public Configuration(Builder builder) {
        CoroutineContext coroutineContextK = builder.b;
        Executor executorA = builder.a;
        if (executorA == null) {
            executorA = null;
            executorA = null;
            if (coroutineContextK != null) {
                e eVar = (e) coroutineContextK.get(e.Key);
                at atVar = eVar instanceof at ? (at) eVar : null;
                if (atVar != null) {
                    f70 f70Var = atVar instanceof f70 ? (f70) atVar : null;
                    if (f70Var == null || (executorA = f70Var.I()) == null) {
                        executorA = new tz(atVar);
                    }
                }
            }
            if (executorA == null) {
                executorA = ConfigurationKt.a(false);
            }
        }
        this.a = executorA;
        if (coroutineContextK == null) {
            coroutineContextK = builder.a != null ? y23.k(executorA) : uz.a;
        }
        this.b = coroutineContextK;
        Executor executor = builder.e;
        this.s = executor == null;
        this.c = executor == null ? ConfigurationKt.a(true) : executor;
        Clock clock = builder.f;
        this.d = clock == null ? new SystemClock() : clock;
        WorkerFactory workerFactory = builder.c;
        this.e = workerFactory == null ? DefaultWorkerFactory.INSTANCE : workerFactory;
        InputMergerFactory inputMergerFactory = builder.d;
        this.f = inputMergerFactory == null ? x61.INSTANCE : inputMergerFactory;
        RunnableScheduler runnableScheduler = builder.g;
        this.g = runnableScheduler == null ? new ex() : runnableScheduler;
        this.n = builder.n;
        this.o = builder.o;
        this.p = builder.p;
        int i = Build.VERSION.SDK_INT;
        int i2 = builder.q;
        this.r = i == 23 ? i2 / 2 : i2;
        this.h = builder.h;
        this.i = builder.i;
        this.j = builder.j;
        this.k = builder.k;
        this.l = builder.l;
        this.m = builder.m;
        this.q = builder.r;
        this.t = builder.s;
        Tracer tracer = builder.t;
        this.u = tracer == null ? new rc((byte) 4) : tracer;
    }

    public final Clock getClock() {
        return this.d;
    }

    public final int getContentUriTriggerWorkersLimit() {
        return this.q;
    }

    public final String getDefaultProcessName() {
        return this.l;
    }

    public final Executor getExecutor() {
        return this.a;
    }

    public final Consumer<Throwable> getInitializationExceptionHandler() {
        return this.h;
    }

    public final InputMergerFactory getInputMergerFactory() {
        return this.f;
    }

    public final int getMaxJobSchedulerId() {
        return this.p;
    }

    public final int getMaxSchedulerLimit() {
        return this.r;
    }

    public final int getMinJobSchedulerId() {
        return this.o;
    }

    public final int getMinimumLoggingLevel() {
        return this.n;
    }

    public final long getRemoteSessionTimeoutMillis() {
        return this.m;
    }

    public final RunnableScheduler getRunnableScheduler() {
        return this.g;
    }

    public final Consumer<Throwable> getSchedulingExceptionHandler() {
        return this.i;
    }

    public final Executor getTaskExecutor() {
        return this.c;
    }

    public final Tracer getTracer() {
        return this.u;
    }

    public final CoroutineContext getWorkerCoroutineContext() {
        return this.b;
    }

    public final Consumer<WorkerExceptionInfo> getWorkerExecutionExceptionHandler() {
        return this.k;
    }

    public final WorkerFactory getWorkerFactory() {
        return this.e;
    }

    public final Consumer<WorkerExceptionInfo> getWorkerInitializationExceptionHandler() {
        return this.j;
    }

    public final boolean isMarkingJobsAsImportantWhileForeground() {
        return this.t;
    }

    public final boolean isUsingDefaultTaskExecutor() {
        return this.s;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        private Companion() {
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public Executor a;
        public CoroutineContext b;
        public WorkerFactory c;
        public InputMergerFactory d;
        public Executor e;
        public Clock f;
        public RunnableScheduler g;
        public Consumer h;
        public Consumer i;
        public Consumer j;
        public Consumer k;
        public String l;
        public long m;
        public int n;
        public int o;
        public int p;
        public int q;
        public int r;
        public boolean s;
        public Tracer t;

        public Builder(Configuration configuration) {
            configuration.getClass();
            this.m = RemoteWorkManager.DEFAULT_SESSION_TIMEOUT_MILLIS;
            this.n = 4;
            this.p = Integer.MAX_VALUE;
            this.q = 20;
            this.r = 8;
            this.s = true;
            this.a = configuration.getExecutor();
            this.c = configuration.getWorkerFactory();
            this.d = configuration.getInputMergerFactory();
            this.e = configuration.getTaskExecutor();
            this.f = configuration.getClock();
            this.n = configuration.getMinimumLoggingLevel();
            this.o = configuration.getMinJobSchedulerId();
            this.p = configuration.getMaxJobSchedulerId();
            this.q = configuration.getMaxSchedulerLimit();
            this.g = configuration.getRunnableScheduler();
            this.h = configuration.getInitializationExceptionHandler();
            this.i = configuration.getSchedulingExceptionHandler();
            this.j = configuration.getWorkerInitializationExceptionHandler();
            this.k = configuration.getWorkerExecutionExceptionHandler();
            this.l = configuration.getDefaultProcessName();
            this.m = configuration.getRemoteSessionTimeoutMillis();
            this.r = configuration.getContentUriTriggerWorkersLimit();
            this.s = configuration.t;
            this.t = configuration.getTracer();
        }

        public final Configuration build() {
            return new Configuration(this);
        }

        public final Builder setClock(Clock clock) {
            clock.getClass();
            this.f = clock;
            return this;
        }

        public final Builder setContentUriTriggerWorkersLimit(int i) {
            this.r = Math.max(i, 0);
            return this;
        }

        public final Builder setDefaultProcessName(String str) {
            str.getClass();
            this.l = str;
            return this;
        }

        public final Builder setExecutor(Executor executor) {
            executor.getClass();
            this.a = executor;
            return this;
        }

        public final Builder setInitializationExceptionHandler(Consumer<Throwable> consumer) {
            consumer.getClass();
            this.h = consumer;
            return this;
        }

        public final Builder setInputMergerFactory(InputMergerFactory inputMergerFactory) {
            inputMergerFactory.getClass();
            this.d = inputMergerFactory;
            return this;
        }

        public final Builder setJobSchedulerJobIdRange(int i, int i2) {
            if (i2 - i < 1000) {
                jj1.h("WorkManager needs a range of at least 1000 job ids.");
                return null;
            }
            this.o = i;
            this.p = i2;
            return this;
        }

        public final Builder setMarkingJobsAsImportantWhileForeground(boolean z) {
            this.s = z;
            return this;
        }

        public final Builder setMaxSchedulerLimit(int i) {
            if (i >= 20) {
                this.q = Math.min(i, 50);
                return this;
            }
            jj1.h("WorkManager needs to be able to schedule at least 20 jobs in JobScheduler.");
            return null;
        }

        public final Builder setMinimumLoggingLevel(int i) {
            this.n = i;
            return this;
        }

        public final Builder setRemoteSessionTimeoutMillis(long j) {
            if (j < 0) {
                jj1.h("The remote session timeout must not be negative.");
                return null;
            }
            if (j > RemoteWorkManager.MAX_SESSION_TIMEOUT_MILLIS) {
                j = 1200000;
            }
            this.m = j;
            return this;
        }

        public final Builder setRunnableScheduler(RunnableScheduler runnableScheduler) {
            runnableScheduler.getClass();
            this.g = runnableScheduler;
            return this;
        }

        public final Builder setSchedulingExceptionHandler(Consumer<Throwable> consumer) {
            consumer.getClass();
            this.i = consumer;
            return this;
        }

        public final Builder setTaskExecutor(Executor executor) {
            executor.getClass();
            this.e = executor;
            return this;
        }

        public final Builder setTracer(Tracer tracer) {
            tracer.getClass();
            this.t = tracer;
            return this;
        }

        public final Builder setWorkerCoroutineContext(CoroutineContext coroutineContext) {
            coroutineContext.getClass();
            this.b = coroutineContext;
            return this;
        }

        public final Builder setWorkerExecutionExceptionHandler(Consumer<WorkerExceptionInfo> consumer) {
            consumer.getClass();
            this.k = consumer;
            return this;
        }

        public final Builder setWorkerFactory(WorkerFactory workerFactory) {
            workerFactory.getClass();
            this.c = workerFactory;
            return this;
        }

        public final Builder setWorkerInitializationExceptionHandler(Consumer<WorkerExceptionInfo> consumer) {
            consumer.getClass();
            this.j = consumer;
            return this;
        }

        public Builder() {
            this.m = RemoteWorkManager.DEFAULT_SESSION_TIMEOUT_MILLIS;
            this.n = 4;
            this.p = Integer.MAX_VALUE;
            this.q = 20;
            this.r = 8;
            this.s = true;
        }
    }
}
