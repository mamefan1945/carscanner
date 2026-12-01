package com.google.android.gms.common.api.internal;

import android.os.Looper;
import android.os.RemoteException;
import com.google.android.gms.common.api.GoogleApiClient;
import com.google.android.gms.common.api.PendingResult;
import com.google.android.gms.common.api.Result;
import com.google.android.gms.common.api.ResultCallback;
import com.google.android.gms.common.api.ResultTransform;
import com.google.android.gms.common.api.Status;
import com.google.android.gms.common.api.TransformedResult;
import com.google.android.gms.common.internal.ICancelToken;
import defpackage.e03;
import defpackage.my1;
import defpackage.re;
import defpackage.t4;
import defpackage.ui2;
import java.lang.ref.WeakReference;
import java.util.ArrayList;
import java.util.concurrent.CountDownLatch;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.atomic.AtomicReference;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class BasePendingResult<R extends Result> extends PendingResult<R> {
    public static final t4 n = new t4((byte) 9);
    public static final /* synthetic */ int zad = 0;
    public final Object a;
    public final CountDownLatch b;
    public final ArrayList c;
    public ResultCallback d;
    public final AtomicReference e;
    public Result f;
    public Status g;
    public volatile boolean h;
    public boolean i;
    public boolean j;
    public ICancelToken k;
    public volatile zacs l;
    public boolean m;
    protected final re zab;
    protected final WeakReference zac;

    public BasePendingResult(GoogleApiClient googleApiClient) {
        this.a = new Object();
        this.b = new CountDownLatch(1);
        this.c = new ArrayList();
        this.e = new AtomicReference();
        this.m = false;
        this.zab = new re(googleApiClient != null ? googleApiClient.getLooper() : Looper.getMainLooper(), (byte) 0);
        this.zac = new WeakReference(googleApiClient);
    }

    @Override // com.google.android.gms.common.api.PendingResult
    public final void addStatusListener(PendingResult.StatusListener statusListener) {
        e03.b(statusListener != null, "Callback cannot be null.");
        synchronized (this.a) {
            try {
                if (isReady()) {
                    statusListener.onComplete(this.g);
                } else {
                    this.c.add(statusListener);
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    @Override // com.google.android.gms.common.api.PendingResult
    public final R await(long j, TimeUnit timeUnit) {
        if (j > 0 && Looper.getMainLooper() == Looper.myLooper()) {
            my1.k("await must not be called on the UI thread when time is greater than zero.");
            return null;
        }
        e03.i("Result has already been consumed.", !this.h);
        e03.i("Cannot await if then() has been called.", this.l == null);
        try {
            if (!this.b.await(j, timeUnit)) {
                forceFailureUnlessReady(Status.RESULT_TIMEOUT);
            }
        } catch (InterruptedException unused) {
            forceFailureUnlessReady(Status.RESULT_INTERRUPTED);
        }
        e03.i("Result is not ready.", isReady());
        return (R) b();
    }

    public final Result b() {
        Result result;
        synchronized (this.a) {
            e03.i("Result has already been consumed.", !this.h);
            e03.i("Result is not ready.", isReady());
            result = this.f;
            this.f = null;
            this.d = null;
            this.h = true;
        }
        if (this.e.getAndSet(null) == null) {
            e03.g(result);
            return result;
        }
        ui2.a();
        return null;
    }

    public final void c(Result result) {
        this.f = result;
        this.g = result.getStatus();
        this.k = null;
        this.b.countDown();
        if (this.i) {
            this.d = null;
        } else {
            ResultCallback resultCallback = this.d;
            if (resultCallback != null) {
                re reVar = this.zab;
                reVar.removeMessages(2);
                reVar.a(resultCallback, b());
            }
        }
        ArrayList arrayList = this.c;
        int size = arrayList.size();
        for (int i = 0; i < size; i++) {
            ((PendingResult.StatusListener) arrayList.get(i)).onComplete(this.g);
        }
        arrayList.clear();
    }

    @Override // com.google.android.gms.common.api.PendingResult
    public void cancel() {
        synchronized (this.a) {
            if (!this.i && !this.h) {
                ICancelToken iCancelToken = this.k;
                if (iCancelToken != null) {
                    try {
                        iCancelToken.cancel();
                    } catch (RemoteException unused) {
                    }
                }
                zal(this.f);
                this.i = true;
                c(createFailedResult(Status.RESULT_CANCELED));
            }
        }
    }

    public abstract R createFailedResult(Status status);

    @Deprecated
    public final void forceFailureUnlessReady(Status status) {
        synchronized (this.a) {
            try {
                if (!isReady()) {
                    a(createFailedResult(status));
                    this.j = true;
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    @Override // com.google.android.gms.common.api.PendingResult
    public final boolean isCanceled() {
        boolean z;
        synchronized (this.a) {
            z = this.i;
        }
        return z;
    }

    public final boolean isReady() {
        return this.b.getCount() == 0;
    }

    public final void setCancelToken(ICancelToken iCancelToken) {
        synchronized (this.a) {
            this.k = iCancelToken;
        }
    }

    /* JADX INFO: renamed from: setResult, reason: merged with bridge method [inline-methods] */
    public final void a(R r) {
        synchronized (this.a) {
            try {
                if (this.j || this.i) {
                    zal(r);
                    return;
                }
                isReady();
                e03.i("Results have already been set", !isReady());
                e03.i("Result has already been consumed", !this.h);
                c(r);
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    @Override // com.google.android.gms.common.api.PendingResult
    public final void setResultCallback(ResultCallback<? super R> resultCallback, long j, TimeUnit timeUnit) {
        synchronized (this.a) {
            try {
                if (resultCallback == null) {
                    this.d = null;
                    return;
                }
                boolean z = true;
                e03.i("Result has already been consumed.", !this.h);
                if (this.l != null) {
                    z = false;
                }
                e03.i("Cannot set callbacks if then() has been called.", z);
                if (isCanceled()) {
                    return;
                }
                if (isReady()) {
                    this.zab.a(resultCallback, b());
                } else {
                    this.d = resultCallback;
                    re reVar = this.zab;
                    reVar.sendMessageDelayed(reVar.obtainMessage(2, this), timeUnit.toMillis(j));
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    @Override // com.google.android.gms.common.api.PendingResult
    public final <S extends Result> TransformedResult<S> then(ResultTransform<? super R, ? extends S> resultTransform) {
        TransformedResult<S> transformedResultThen;
        e03.i("Result has already been consumed.", !this.h);
        synchronized (this.a) {
            try {
                e03.i("Cannot call then() twice.", this.l == null);
                e03.i("Cannot call then() if callbacks are set.", this.d == null);
                e03.i("Cannot call then() if result was canceled.", !this.i);
                this.m = true;
                this.l = new zacs(this.zac);
                transformedResultThen = this.l.then(resultTransform);
                if (isReady()) {
                    this.zab.a(this.l, b());
                } else {
                    this.d = this.l;
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        return transformedResultThen;
    }

    public final boolean zaj() {
        boolean zIsCanceled;
        synchronized (this.a) {
            try {
                if (((GoogleApiClient) this.zac.get()) == null || !this.m) {
                    cancel();
                }
                zIsCanceled = isCanceled();
            } catch (Throwable th) {
                throw th;
            }
        }
        return zIsCanceled;
    }

    public final void zak() {
        boolean z = true;
        if (!this.m && !((Boolean) n.get()).booleanValue()) {
            z = false;
        }
        this.m = z;
    }

    public static void zal(Result result) {
    }

    @Deprecated
    public BasePendingResult(Looper looper) {
        this.a = new Object();
        this.b = new CountDownLatch(1);
        this.c = new ArrayList();
        this.e = new AtomicReference();
        this.m = false;
        this.zab = new re(looper, (byte) 0);
        this.zac = new WeakReference(null);
    }

    @Deprecated
    public BasePendingResult() {
        this.a = new Object();
        this.b = new CountDownLatch(1);
        this.c = new ArrayList();
        this.e = new AtomicReference();
        this.m = false;
        this.zab = new re(Looper.getMainLooper(), (byte) 0);
        this.zac = new WeakReference(null);
    }

    public BasePendingResult(re reVar) {
        this.a = new Object();
        this.b = new CountDownLatch(1);
        this.c = new ArrayList();
        this.e = new AtomicReference();
        this.m = false;
        e03.h(reVar, "CallbackHandler must not be null");
        this.zab = reVar;
        this.zac = new WeakReference(null);
    }

    @Override // com.google.android.gms.common.api.PendingResult
    public final void setResultCallback(ResultCallback<? super R> resultCallback) {
        synchronized (this.a) {
            try {
                if (resultCallback == null) {
                    this.d = null;
                    return;
                }
                boolean z = true;
                e03.i("Result has already been consumed.", !this.h);
                if (this.l != null) {
                    z = false;
                }
                e03.i("Cannot set callbacks if then() has been called.", z);
                if (isCanceled()) {
                    return;
                }
                if (isReady()) {
                    this.zab.a(resultCallback, b());
                } else {
                    this.d = resultCallback;
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    @Override // com.google.android.gms.common.api.PendingResult
    public final R await() {
        if (Looper.getMainLooper() != Looper.myLooper()) {
            e03.i("Result has already been consumed", !this.h);
            e03.i("Cannot await if then() has been called.", this.l == null);
            try {
                this.b.await();
            } catch (InterruptedException unused) {
                forceFailureUnlessReady(Status.RESULT_INTERRUPTED);
            }
            e03.i("Result is not ready.", isReady());
            return (R) b();
        }
        my1.k("await must not be called on the UI thread");
        return null;
    }
}
