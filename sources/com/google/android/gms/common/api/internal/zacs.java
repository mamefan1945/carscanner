package com.google.android.gms.common.api.internal;

import android.os.Looper;
import com.google.android.gms.common.api.GoogleApiClient;
import com.google.android.gms.common.api.PendingResult;
import com.google.android.gms.common.api.Result;
import com.google.android.gms.common.api.ResultCallback;
import com.google.android.gms.common.api.ResultCallbacks;
import com.google.android.gms.common.api.ResultTransform;
import com.google.android.gms.common.api.Status;
import com.google.android.gms.common.api.TransformedResult;
import defpackage.ck2;
import defpackage.e03;
import defpackage.w23;
import defpackage.zj2;
import java.lang.ref.WeakReference;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zacs<R extends Result> extends TransformedResult<R> implements ResultCallback<R> {
    public final WeakReference g;
    public final ck2 h;
    public ResultTransform a = null;
    public zacs b = null;
    public volatile ResultCallbacks c = null;
    public PendingResult d = null;
    public final Object e = new Object();
    public Status f = null;
    public boolean i = false;

    public zacs(WeakReference weakReference) {
        e03.h(weakReference, "GoogleApiClient reference must not be null");
        this.g = weakReference;
        GoogleApiClient googleApiClient = (GoogleApiClient) weakReference.get();
        this.h = new ck2(this, googleApiClient != null ? googleApiClient.getLooper() : Looper.getMainLooper());
    }

    public final void a() {
        if (this.a == null && this.c == null) {
            return;
        }
        GoogleApiClient googleApiClient = (GoogleApiClient) this.g.get();
        if (!this.i && this.a != null && googleApiClient != null) {
            googleApiClient.zao(this);
            this.i = true;
        }
        Status status = this.f;
        if (status != null) {
            c(status);
            return;
        }
        PendingResult pendingResult = this.d;
        if (pendingResult != null) {
            pendingResult.setResultCallback(this);
        }
    }

    @Override // com.google.android.gms.common.api.TransformedResult
    public final void andFinally(ResultCallbacks<? super R> resultCallbacks) {
        synchronized (this.e) {
            e03.i("Cannot call andFinally() twice.", this.c == null);
            e03.i("Cannot call then() and andFinally() on the same TransformedResult.", this.a == null);
            this.c = resultCallbacks;
            a();
        }
    }

    public final void b(Status status) {
        synchronized (this.e) {
            this.f = status;
            c(status);
        }
    }

    public final void c(Status status) {
        synchronized (this.e) {
            try {
                ResultTransform resultTransform = this.a;
                if (resultTransform != null) {
                    Status statusOnFailure = resultTransform.onFailure(status);
                    e03.h(statusOnFailure, "onFailure must not return null");
                    zacs zacsVar = this.b;
                    e03.g(zacsVar);
                    zacsVar.b(statusOnFailure);
                } else {
                    if ((this.c == null || ((GoogleApiClient) this.g.get()) == null) ? false : true) {
                        ResultCallbacks resultCallbacks = this.c;
                        e03.g(resultCallbacks);
                        resultCallbacks.onFailure(status);
                    }
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    @Override // com.google.android.gms.common.api.ResultCallback
    public final void onResult(Result result) {
        synchronized (this.e) {
            try {
                if (result.getStatus().isSuccess()) {
                    boolean z = false;
                    if (this.a != null) {
                        zj2.a.submit(new w23(this, result, (byte) 19, z));
                    } else {
                        GoogleApiClient googleApiClient = (GoogleApiClient) this.g.get();
                        if (this.c != null && googleApiClient != null) {
                            z = true;
                        }
                        if (z) {
                            ResultCallbacks resultCallbacks = this.c;
                            e03.g(resultCallbacks);
                            resultCallbacks.onSuccess(result);
                        }
                    }
                } else {
                    b(result.getStatus());
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    @Override // com.google.android.gms.common.api.TransformedResult
    public final <S extends Result> TransformedResult<S> then(ResultTransform<? super R, ? extends S> resultTransform) {
        zacs zacsVar;
        synchronized (this.e) {
            e03.i("Cannot call then() twice.", this.a == null);
            e03.i("Cannot call then() and andFinally() on the same TransformedResult.", this.c == null);
            this.a = resultTransform;
            zacsVar = new zacs(this.g);
            this.b = zacsVar;
            a();
        }
        return zacsVar;
    }

    public final void zaa(PendingResult pendingResult) {
        synchronized (this.e) {
            this.d = pendingResult;
            a();
        }
    }
}
