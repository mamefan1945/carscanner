package androidx.lifecycle;

import androidx.arch.core.executor.ArchTaskExecutor;
import androidx.lifecycle.ComputableLiveData;
import defpackage.kq;
import defpackage.qw;
import java.util.concurrent.Executor;
import java.util.concurrent.atomic.AtomicBoolean;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ComputableLiveData<T> {
    public final Executor a;
    public final kq b;
    public final AtomicBoolean c;
    public final AtomicBoolean d;
    public final Runnable invalidationRunnable;
    public final Runnable refreshRunnable;

    public ComputableLiveData(Executor executor) {
        executor.getClass();
        this.a = executor;
        this.b = new kq(this);
        final byte b = 1;
        this.c = new AtomicBoolean(true);
        final byte b2 = 0;
        this.d = new AtomicBoolean(false);
        this.refreshRunnable = new Runnable(this) { // from class: jq
            public final /* synthetic */ ComputableLiveData b;

            {
                this.b = this;
            }

            @Override // java.lang.Runnable
            public final void run() {
                AtomicBoolean atomicBoolean;
                boolean z;
                byte b3 = b2;
                ComputableLiveData computableLiveData = this.b;
                switch (b3) {
                    case 0:
                        break;
                    default:
                        boolean zHasActiveObservers = computableLiveData.getLiveData().hasActiveObservers();
                        if (computableLiveData.c.compareAndSet(false, true) && zHasActiveObservers) {
                            computableLiveData.a.execute(computableLiveData.refreshRunnable);
                            return;
                        }
                        return;
                }
                do {
                    AtomicBoolean atomicBoolean2 = computableLiveData.d;
                    atomicBoolean = computableLiveData.c;
                    if (atomicBoolean2.compareAndSet(false, true)) {
                        Object objCompute = null;
                        z = false;
                        while (atomicBoolean.compareAndSet(true, false)) {
                            try {
                                objCompute = computableLiveData.compute();
                                z = true;
                            } catch (Throwable th) {
                                atomicBoolean2.set(false);
                                throw th;
                            }
                        }
                        if (z) {
                            computableLiveData.getLiveData().postValue(objCompute);
                        }
                        atomicBoolean2.set(false);
                    } else {
                        z = false;
                    }
                    if (!z) {
                        return;
                    }
                } while (atomicBoolean.get());
            }
        };
        this.invalidationRunnable = new Runnable(this) { // from class: jq
            public final /* synthetic */ ComputableLiveData b;

            {
                this.b = this;
            }

            @Override // java.lang.Runnable
            public final void run() {
                AtomicBoolean atomicBoolean;
                boolean z;
                byte b3 = b;
                ComputableLiveData computableLiveData = this.b;
                switch (b3) {
                    case 0:
                        break;
                    default:
                        boolean zHasActiveObservers = computableLiveData.getLiveData().hasActiveObservers();
                        if (computableLiveData.c.compareAndSet(false, true) && zHasActiveObservers) {
                            computableLiveData.a.execute(computableLiveData.refreshRunnable);
                            return;
                        }
                        return;
                }
                do {
                    AtomicBoolean atomicBoolean2 = computableLiveData.d;
                    atomicBoolean = computableLiveData.c;
                    if (atomicBoolean2.compareAndSet(false, true)) {
                        Object objCompute = null;
                        z = false;
                        while (atomicBoolean.compareAndSet(true, false)) {
                            try {
                                objCompute = computableLiveData.compute();
                                z = true;
                            } catch (Throwable th) {
                                atomicBoolean2.set(false);
                                throw th;
                            }
                        }
                        if (z) {
                            computableLiveData.getLiveData().postValue(objCompute);
                        }
                        atomicBoolean2.set(false);
                    } else {
                        z = false;
                    }
                    if (!z) {
                        return;
                    }
                } while (atomicBoolean.get());
            }
        };
    }

    public abstract T compute();

    public LiveData<T> getLiveData() {
        return this.b;
    }

    public void invalidate() {
        ArchTaskExecutor.getInstance().executeOnMainThread(this.invalidationRunnable);
    }

    public ComputableLiveData() {
        this(null, 1, 0 == true ? 1 : 0);
    }

    /* JADX WARN: Illegal instructions before constructor call */
    public /* synthetic */ ComputableLiveData(Executor executor, int i, qw qwVar) {
        if ((i & 1) != 0) {
            executor = ArchTaskExecutor.getIOThreadExecutor();
            executor.getClass();
        }
        this(executor);
    }
}
