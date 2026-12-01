package com.google.android.gms.tasks;

import defpackage.e03;
import defpackage.lw2;
import defpackage.rm3;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class TaskCompletionSource<TResult> {
    public final rm3 a = new rm3();

    public TaskCompletionSource(CancellationToken cancellationToken) {
        cancellationToken.onCanceledRequested(new lw2(this));
    }

    public Task<TResult> getTask() {
        return this.a;
    }

    public void setException(Exception exc) {
        this.a.b(exc);
    }

    public void setResult(TResult tresult) {
        this.a.a(tresult);
    }

    public boolean trySetException(Exception exc) {
        rm3 rm3Var = this.a;
        rm3Var.getClass();
        e03.h(exc, "Exception must not be null");
        synchronized (rm3Var.a) {
            try {
                if (rm3Var.c) {
                    return false;
                }
                rm3Var.c = true;
                rm3Var.f = exc;
                rm3Var.b.b(rm3Var);
                return true;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public boolean trySetResult(TResult tresult) {
        rm3 rm3Var = this.a;
        synchronized (rm3Var.a) {
            try {
                if (rm3Var.c) {
                    return false;
                }
                rm3Var.c = true;
                rm3Var.e = tresult;
                rm3Var.b.b(rm3Var);
                return true;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public TaskCompletionSource() {
    }
}
