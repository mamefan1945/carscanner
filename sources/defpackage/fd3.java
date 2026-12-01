package defpackage;

import com.google.android.gms.tasks.OnCanceledListener;
import com.google.android.gms.tasks.OnCompleteListener;
import com.google.android.gms.tasks.OnFailureListener;
import com.google.android.gms.tasks.OnSuccessListener;
import com.google.android.gms.tasks.SuccessContinuation;
import com.google.android.gms.tasks.Task;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fd3 implements kj3, OnSuccessListener, OnFailureListener, OnCanceledListener {
    public final /* synthetic */ byte a;
    public final Executor b;
    public final Object c;
    public Object d;

    public fd3(Executor executor, OnCanceledListener onCanceledListener) {
        this.a = (byte) 0;
        this.c = new Object();
        this.b = executor;
        this.d = onCanceledListener;
    }

    private final void b(Task task) {
        synchronized (this.c) {
            try {
                if (((OnCompleteListener) this.d) == null) {
                    return;
                }
                this.b.execute(new w23(this, task, (byte) 22, false));
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    private final void c(Task task) {
        if (task.isSuccessful() || task.isCanceled()) {
            return;
        }
        synchronized (this.c) {
            try {
                if (((OnFailureListener) this.d) == null) {
                    return;
                }
                this.b.execute(new w23(this, task, (byte) 23, false));
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    private final void d(Task task) {
        if (task.isSuccessful()) {
            synchronized (this.c) {
                try {
                    if (((OnSuccessListener) this.d) == null) {
                        return;
                    }
                    this.b.execute(new w23(this, task, (byte) 24, false));
                } catch (Throwable th) {
                    throw th;
                }
            }
        }
    }

    private final void e() {
        synchronized (this.c) {
            this.d = null;
        }
    }

    private final void f() {
        synchronized (this.c) {
            this.d = null;
        }
    }

    private final void g() {
        synchronized (this.c) {
            this.d = null;
        }
    }

    @Override // defpackage.kj3
    public final void a(Task task) {
        switch (this.a) {
            case 0:
                if (task.isCanceled()) {
                    synchronized (this.c) {
                        try {
                            if (((OnCanceledListener) this.d) != null) {
                                this.b.execute(new h2(this, (byte) 27));
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                    }
                    return;
                }
                return;
            case 1:
                b(task);
                return;
            case 2:
                c(task);
                return;
            case 3:
                d(task);
                return;
            default:
                this.b.execute(new w23(this, task, (byte) 25, false));
                return;
        }
    }

    @Override // com.google.android.gms.tasks.OnCanceledListener
    public void onCanceled() {
        ((rm3) this.d).c();
    }

    @Override // com.google.android.gms.tasks.OnFailureListener
    public void onFailure(Exception exc) {
        ((rm3) this.d).b(exc);
    }

    @Override // com.google.android.gms.tasks.OnSuccessListener
    public void onSuccess(Object obj) {
        ((rm3) this.d).a(obj);
    }

    @Override // defpackage.kj3
    public final void zzb() {
        switch (this.a) {
            case 0:
                synchronized (this.c) {
                    this.d = null;
                    break;
                }
                return;
            case 1:
                e();
                return;
            case 2:
                f();
                return;
            case 3:
                g();
                return;
            default:
                throw new UnsupportedOperationException();
        }
    }

    public fd3(Executor executor, OnCompleteListener onCompleteListener) {
        this.a = (byte) 1;
        this.c = new Object();
        this.b = executor;
        this.d = onCompleteListener;
    }

    public fd3(Executor executor, OnFailureListener onFailureListener) {
        this.a = (byte) 2;
        this.c = new Object();
        this.b = executor;
        this.d = onFailureListener;
    }

    public fd3(Executor executor, OnSuccessListener onSuccessListener) {
        this.a = (byte) 3;
        this.c = new Object();
        this.b = executor;
        this.d = onSuccessListener;
    }

    public fd3(Executor executor, SuccessContinuation successContinuation, rm3 rm3Var) {
        this.a = (byte) 4;
        this.b = executor;
        this.c = successContinuation;
        this.d = rm3Var;
    }
}
