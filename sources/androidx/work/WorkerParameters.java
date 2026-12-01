package androidx.work;

import android.net.Network;
import android.net.Uri;
import androidx.work.impl.utils.taskexecutor.TaskExecutor;
import java.util.Collection;
import java.util.Collections;
import java.util.HashSet;
import java.util.List;
import java.util.Set;
import java.util.UUID;
import java.util.concurrent.Executor;
import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class WorkerParameters {
    public final UUID a;
    public final Data b;
    public final HashSet c;
    public final RuntimeExtras d;
    public final int e;
    public final Executor f;
    public final CoroutineContext g;
    public final TaskExecutor h;
    public final WorkerFactory i;
    public final ProgressUpdater j;
    public final ForegroundUpdater k;
    public final int l;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class RuntimeExtras {
        public Network network;
        public List<String> triggeredContentAuthorities;
        public List<Uri> triggeredContentUris;

        public RuntimeExtras() {
            List list = Collections.EMPTY_LIST;
            this.triggeredContentAuthorities = list;
            this.triggeredContentUris = list;
        }
    }

    public WorkerParameters(UUID uuid, Data data, Collection<String> collection, RuntimeExtras runtimeExtras, int i, int i2, Executor executor, CoroutineContext coroutineContext, TaskExecutor taskExecutor, WorkerFactory workerFactory, ProgressUpdater progressUpdater, ForegroundUpdater foregroundUpdater) {
        this.a = uuid;
        this.b = data;
        this.c = new HashSet(collection);
        this.d = runtimeExtras;
        this.e = i;
        this.l = i2;
        this.f = executor;
        this.g = coroutineContext;
        this.h = taskExecutor;
        this.i = workerFactory;
        this.j = progressUpdater;
        this.k = foregroundUpdater;
    }

    public Executor getBackgroundExecutor() {
        return this.f;
    }

    public ForegroundUpdater getForegroundUpdater() {
        return this.k;
    }

    public int getGeneration() {
        return this.l;
    }

    public UUID getId() {
        return this.a;
    }

    public Data getInputData() {
        return this.b;
    }

    public Network getNetwork() {
        return this.d.network;
    }

    public ProgressUpdater getProgressUpdater() {
        return this.j;
    }

    public int getRunAttemptCount() {
        return this.e;
    }

    public RuntimeExtras getRuntimeExtras() {
        return this.d;
    }

    public Set<String> getTags() {
        return this.c;
    }

    public TaskExecutor getTaskExecutor() {
        return this.h;
    }

    public List<String> getTriggeredContentAuthorities() {
        return this.d.triggeredContentAuthorities;
    }

    public List<Uri> getTriggeredContentUris() {
        return this.d.triggeredContentUris;
    }

    public CoroutineContext getWorkerContext() {
        return this.g;
    }

    public WorkerFactory getWorkerFactory() {
        return this.i;
    }
}
