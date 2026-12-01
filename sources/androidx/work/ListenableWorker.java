package androidx.work;

import android.content.Context;
import android.net.Network;
import android.net.Uri;
import androidx.concurrent.futures.CallbackToFutureAdapter;
import androidx.work.impl.utils.taskexecutor.TaskExecutor;
import com.google.common.util.concurrent.ListenableFuture;
import defpackage.jj1;
import defpackage.kq0;
import java.util.List;
import java.util.Set;
import java.util.UUID;
import java.util.concurrent.Executor;
import java.util.concurrent.atomic.AtomicInteger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ListenableWorker {
    public final Context a;
    public final WorkerParameters b;
    public final AtomicInteger c = new AtomicInteger(WorkInfo.STOP_REASON_NOT_STOPPED);
    public boolean d;

    public ListenableWorker(Context context, WorkerParameters workerParameters) {
        if (context == null) {
            jj1.h("Application Context is null");
            throw null;
        }
        if (workerParameters == null) {
            jj1.h("WorkerParameters is null");
            throw null;
        }
        this.a = context;
        this.b = workerParameters;
    }

    public final Context getApplicationContext() {
        return this.a;
    }

    public Executor getBackgroundExecutor() {
        return this.b.getBackgroundExecutor();
    }

    public ListenableFuture<ForegroundInfo> getForegroundInfoAsync() {
        return CallbackToFutureAdapter.getFuture(new kq0((byte) 14));
    }

    public final UUID getId() {
        return this.b.getId();
    }

    public final Data getInputData() {
        return this.b.getInputData();
    }

    public final Network getNetwork() {
        return this.b.getNetwork();
    }

    public final int getRunAttemptCount() {
        return this.b.getRunAttemptCount();
    }

    public final int getStopReason() {
        return this.c.get();
    }

    public final Set<String> getTags() {
        return this.b.getTags();
    }

    public TaskExecutor getTaskExecutor() {
        return this.b.getTaskExecutor();
    }

    public final List<String> getTriggeredContentAuthorities() {
        return this.b.getTriggeredContentAuthorities();
    }

    public final List<Uri> getTriggeredContentUris() {
        return this.b.getTriggeredContentUris();
    }

    public WorkerFactory getWorkerFactory() {
        return this.b.getWorkerFactory();
    }

    public final boolean isStopped() {
        return this.c.get() != -256;
    }

    public final boolean isUsed() {
        return this.d;
    }

    public final ListenableFuture<Void> setForegroundAsync(ForegroundInfo foregroundInfo) {
        return this.b.getForegroundUpdater().setForegroundAsync(getApplicationContext(), getId(), foregroundInfo);
    }

    public ListenableFuture<Void> setProgressAsync(Data data) {
        return this.b.getProgressUpdater().updateProgress(getApplicationContext(), getId(), data);
    }

    public final void setUsed() {
        this.d = true;
    }

    public abstract ListenableFuture<Result> startWork();

    public final void stop(int i) {
        if (this.c.compareAndSet(WorkInfo.STOP_REASON_NOT_STOPPED, i)) {
            onStopped();
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class Result {

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Retry extends Result {
            public final boolean equals(Object obj) {
                if (this == obj) {
                    return true;
                }
                return obj != null && Retry.class == obj.getClass();
            }

            @Override // androidx.work.ListenableWorker.Result
            public Data getOutputData() {
                return Data.EMPTY;
            }

            public final int hashCode() {
                return 25945934;
            }

            public final String toString() {
                return "Retry";
            }
        }

        public static Result failure() {
            return new Failure();
        }

        public static Result retry() {
            return new Retry();
        }

        public static Result success() {
            return new Success();
        }

        public abstract Data getOutputData();

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Failure extends Result {
            public final Data a;

            public Failure() {
                this(Data.EMPTY);
            }

            public final boolean equals(Object obj) {
                if (this == obj) {
                    return true;
                }
                if (obj == null || Failure.class != obj.getClass()) {
                    return false;
                }
                return this.a.equals(((Failure) obj).a);
            }

            @Override // androidx.work.ListenableWorker.Result
            public Data getOutputData() {
                return this.a;
            }

            public final int hashCode() {
                return this.a.hashCode() + 846803280;
            }

            public final String toString() {
                return "Failure {mOutputData=" + this.a + '}';
            }

            public Failure(Data data) {
                this.a = data;
            }
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Success extends Result {
            public final Data a;

            public Success() {
                this(Data.EMPTY);
            }

            public final boolean equals(Object obj) {
                if (this == obj) {
                    return true;
                }
                if (obj == null || Success.class != obj.getClass()) {
                    return false;
                }
                return this.a.equals(((Success) obj).a);
            }

            @Override // androidx.work.ListenableWorker.Result
            public Data getOutputData() {
                return this.a;
            }

            public final int hashCode() {
                return this.a.hashCode() - 1876823561;
            }

            public final String toString() {
                return "Success {mOutputData=" + this.a + '}';
            }

            public Success(Data data) {
                this.a = data;
            }
        }

        public static Result failure(Data data) {
            return new Failure(data);
        }

        public static Result success(Data data) {
            return new Success(data);
        }
    }

    public void onStopped() {
    }
}
