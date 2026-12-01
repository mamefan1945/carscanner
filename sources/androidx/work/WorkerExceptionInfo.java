package androidx.work;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class WorkerExceptionInfo {
    public final String a;
    public final WorkerParameters b;
    public final Throwable c;

    public WorkerExceptionInfo(String str, WorkerParameters workerParameters, Throwable th) {
        str.getClass();
        workerParameters.getClass();
        th.getClass();
        this.a = str;
        this.b = workerParameters;
        this.c = th;
    }

    public final Throwable getThrowable() {
        return this.c;
    }

    public final String getWorkerClassName() {
        return this.a;
    }

    public final WorkerParameters getWorkerParameters() {
        return this.b;
    }
}
